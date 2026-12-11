using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
namespace Shared.Infra.Security;
/// <summary>
/// Encrypts sensitive fields (tax ids, bank account numbers) with AES-256-GCM. Ciphertext carries its key id
/// ("v1:base64(nonce|tag|cipher)") so keys can be rotated: new values use the active key, old values still decrypt.
/// <see cref="Hash"/> is a keyed HMAC for exact-match lookups (duplicates) without decrypting.
/// Configuration (environment variables in production):
///   Security:FieldEncryption:ActiveKeyId = v1
///   Security:FieldEncryption:Keys:v1     = base64 of 32 random bytes
///   Security:FieldEncryption:HashKey     = base64 of 32 random bytes
/// </summary>
public interface IFieldProtector
{
    string Protect(string plaintext);
    string Unprotect(string protectedValue);
    /// <summary>Keyed hash of an already-normalised value.</summary>
    string Hash(string normalisedValue);
}

public sealed class AesGcmFieldProtector : IFieldProtector
{
    private const string Section = "Security:FieldEncryption";
    private readonly Dictionary<string, byte[]> keys = new(StringComparer.Ordinal);
    private readonly string? activeKeyId;
    private readonly byte[]? hashKey;
    private readonly string? configurationError;

    public AesGcmFieldProtector(IConfiguration configuration)
    {
        var environment = configuration["ASPNETCORE_ENVIRONMENT"] ?? configuration["DOTNET_ENVIRONMENT"]
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");
        var section = configuration.GetSection(Section);
        foreach (var key in section.GetSection("Keys").GetChildren())
        {
            if (TryKey(key.Value, out var bytes)) keys[key.Key] = bytes;
        }
        activeKeyId = section["ActiveKeyId"];
        hashKey = TryKey(section["HashKey"], out var h) ? h : null;

        if (keys.Count == 0 || activeKeyId is null || !keys.ContainsKey(activeKeyId) || hashKey is null)
        {
            if (string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase))
            {
                // Development only: a fixed, well-known key so local data survives restarts. Never used elsewhere.
                var dev = SHA256.HashData(Encoding.UTF8.GetBytes("enricher-development-field-key"));
                keys["dev"] = dev;
                activeKeyId = "dev";
                hashKey = SHA256.HashData(Encoding.UTF8.GetBytes("enricher-development-hash-key"));
            }
            else
            {
                configurationError = $"{Section} is not configured: set ActiveKeyId, Keys:<id> and HashKey (base64, 32 bytes each).";
            }
        }
    }

    public string Protect(string plaintext)
    {
        EnsureConfigured();
        var key = keys[activeKeyId!];
        var data = Encoding.UTF8.GetBytes(plaintext);
        var nonce = RandomNumberGenerator.GetBytes(AesGcm.NonceByteSizes.MaxSize);
        var tag = new byte[AesGcm.TagByteSizes.MaxSize];
        var cipher = new byte[data.Length];
        using var aes = new AesGcm(key, tag.Length);
        aes.Encrypt(nonce, data, cipher, tag, Encoding.UTF8.GetBytes(activeKeyId!));
        return $"{activeKeyId}:{Convert.ToBase64String([.. nonce, .. tag, .. cipher])}";
    }

    public string Unprotect(string protectedValue)
    {
        EnsureConfigured();
        var split = protectedValue.IndexOf(':');
        if (split <= 0 || !keys.TryGetValue(protectedValue[..split], out var key))
        {
            throw new CryptographicException("The value was encrypted with an unknown key.");
        }
        var keyId = protectedValue[..split];
        var raw = Convert.FromBase64String(protectedValue[(split + 1)..]);
        var nonceSize = AesGcm.NonceByteSizes.MaxSize;
        var tagSize = AesGcm.TagByteSizes.MaxSize;
        var plain = new byte[raw.Length - nonceSize - tagSize];
        using var aes = new AesGcm(key, tagSize);
        aes.Decrypt(raw.AsSpan(0, nonceSize), raw.AsSpan(nonceSize + tagSize), raw.AsSpan(nonceSize, tagSize), plain, Encoding.UTF8.GetBytes(keyId));
        return Encoding.UTF8.GetString(plain);
    }

    public string Hash(string normalisedValue)
    {
        EnsureConfigured();
        return Convert.ToBase64String(HMACSHA256.HashData(hashKey!, Encoding.UTF8.GetBytes(normalisedValue)));
    }

    private void EnsureConfigured()
    {
        if (configurationError is not null) throw new InvalidOperationException(configurationError);
    }

    private static bool TryKey(string? base64, out byte[] key)
    {
        key = [];
        if (string.IsNullOrWhiteSpace(base64)) return false;
        try { key = Convert.FromBase64String(base64); }
        catch (FormatException) { return false; }
        return key.Length == 32;
    }
}
