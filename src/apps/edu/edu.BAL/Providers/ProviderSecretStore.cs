using Microsoft.Extensions.Configuration;

namespace Edu.BAL.Providers;

public interface IProviderSecretStore
{
    Task<string?> GetAsync(string secretRef, CancellationToken ct);
}

public sealed class ConfigurationProviderSecretStore(IConfiguration configuration) : IProviderSecretStore
{
    public Task<string?> GetAsync(string secretRef, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(secretRef))
        {
            return Task.FromResult<string?>(null);
        }

        var value = configuration[secretRef];
        if (!string.IsNullOrWhiteSpace(value))
        {
            return Task.FromResult<string?>(value);
        }

        var envKey = "EDU_SECRET__" + secretRef.Replace(':', '_').ToUpperInvariant();
        value = Environment.GetEnvironmentVariable(envKey);
        return Task.FromResult<string?>(string.IsNullOrWhiteSpace(value) ? null : value);
    }
}