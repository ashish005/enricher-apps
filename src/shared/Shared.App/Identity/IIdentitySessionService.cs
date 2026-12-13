using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Shared.App.Identity;

public interface IIdentitySessionService
{
    /// <summary>
    /// Verifies the user session. Returns null when the user is not found or not logged in.
    /// </summary>
    Task<IdentityUserResult?> ValidateSessionAsync(string externalSubject, CancellationToken ct = default);
}

public sealed class IdentityUserResult
{
    public string ExternalSubject { get; init; } = null!;
    public string Email { get; init; } = null!;
    public string DisplayName { get; init; } = null!;
    public bool IsLoggedIn { get; init; }
    public Guid? OrgId { get; init; }
    public Guid? OrgBranchId { get; init; }
    public int? CountryId { get; init; }
    public IReadOnlySet<Guid> RoleIds { get; init; } = new HashSet<Guid>();
    public IReadOnlySet<string> Permissions { get; init; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
}

/// <summary>
/// Hybrid fallback identity resolution (Phase 1): looks up tenant context by external
/// subject from enricher-ai-extension (account system of record), cached per subject.
/// Endpoint convention GET {EnricherAi__BaseUrl}/api/v1/identity/by-subject/{subject}
/// (external dependency — verified in Phase 0.3); any failure returns null so callers
/// fail closed. Empty BaseUrl = claims-only mode.
/// </summary>
public sealed class IdentitySessionService(
    IConfiguration configuration,
    IMemoryCache cache,
    ILogger<IdentitySessionService> logger) : IIdentitySessionService
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(5) };

    public async Task<IdentityUserResult?> ValidateSessionAsync(string externalSubject, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(externalSubject)) return null;

        var cacheKey = $"identity:{externalSubject}";
        if (cache.TryGetValue(cacheKey, out IdentityUserResult? cached) && cached is not null)
            return cached;

        var baseUrl = configuration["EnricherAi__BaseUrl"]?.TrimEnd('/');
        if (string.IsNullOrWhiteSpace(baseUrl)) return null;

        IdentityUserResult? result;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get,
                $"{baseUrl}/api/v1/identity/by-subject/{Uri.EscapeDataString(externalSubject)}");
            var serviceToken = configuration["EnricherAi__ServiceToken"];
            if (!string.IsNullOrWhiteSpace(serviceToken))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", serviceToken);

            using var response = await Http.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync(ct);
            result = Parse(json, externalSubject);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Identity lookup failed for subject {Subject}", externalSubject);
            return null;
        }

        if (result?.OrgId is null) return null;

        var ttlMinutes = configuration.GetValue("Identity__SessionCacheMinutes", 5);
        cache.Set(cacheKey, result, TimeSpan.FromMinutes(Math.Max(1, ttlMinutes)));
        return result;
    }

    private static IdentityUserResult? Parse(string json, string externalSubject)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var data)
                && data.ValueKind == JsonValueKind.Object)
                root = data;
            if (root.ValueKind != JsonValueKind.Object) return null;

            var orgId = GetGuid(root, "orgId", "tenantId", "OrgId", "TenantId");
            if (orgId is null) return null;

            return new IdentityUserResult
            {
                ExternalSubject = externalSubject,
                Email = GetString(root, "email", "Email") ?? string.Empty,
                DisplayName = GetString(root, "displayName", "name", "DisplayName", "Name") ?? string.Empty,
                IsLoggedIn = true,
                OrgId = orgId,
                OrgBranchId = GetGuid(root, "orgBranchId", "branchId", "OrgBranchId", "BranchId") ?? Guid.Empty,
                CountryId = GetInt(root, "countryId", "CountryId"),
                RoleIds = GetGuidSet(root, "roleIds", "RoleIds"),
                Permissions = GetStringSet(root, "permissions", "roles", "Permissions", "Roles"),
            };
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string? GetString(JsonElement el, params string[] names)
    {
        foreach (var name in names)
            if (el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String)
                return v.GetString();
        return null;
    }

    private static Guid? GetGuid(JsonElement el, params string[] names)
    {
        var s = GetString(el, names);
        return Guid.TryParse(s, out var g) ? g : null;
    }

    private static int? GetInt(JsonElement el, params string[] names)
    {
        foreach (var name in names)
        {
            if (!el.TryGetProperty(name, out var v)) continue;
            if (v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var i)) return i;
            if (v.ValueKind == JsonValueKind.String && int.TryParse(v.GetString(), out var s)) return s;
        }
        return null;
    }

    private static HashSet<Guid> GetGuidSet(JsonElement el, params string[] names)
    {
        var set = new HashSet<Guid>();
        foreach (var name in names)
        {
            if (el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array)
                foreach (var item in v.EnumerateArray())
                    if (item.ValueKind == JsonValueKind.String && Guid.TryParse(item.GetString(), out var g))
                        set.Add(g);
        }
        return set;
    }

    private static HashSet<string> GetStringSet(JsonElement el, params string[] names)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names)
        {
            if (el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array)
                foreach (var item in v.EnumerateArray())
                    if (item.ValueKind == JsonValueKind.String && item.GetString() is { } s && !string.IsNullOrWhiteSpace(s))
                        set.Add(s);
        }
        return set;
    }
}
