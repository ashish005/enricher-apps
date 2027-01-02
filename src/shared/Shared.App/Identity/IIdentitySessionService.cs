using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Shared.Infra;
using Shared.Infra.EnricherAi;

namespace Shared.App.Identity;

public interface IIdentitySessionService
{
    /// <summary>
    /// Resolves tenant context for an external subject via enricher-ai-extension
    /// (hybrid fallback). Returns null when unresolvable (claims-only mode, subject
    /// unknown, or identity service unreachable with no cached entry) — callers fail closed.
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
    public string? CountryCode { get; init; }
    public IReadOnlySet<Guid> RoleIds { get; init; } = new HashSet<Guid>();
    public IReadOnlySet<string> Permissions { get; init; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
}

/// <summary>
/// Cached (per subject, TTL Identity__SessionCacheMinutes default 5) lookup over the
/// shared <see cref="IEnricherAiClient"/>. Bounds role/deactivation revocation latency;
/// unreachable + no cache → null → middleware denies.
/// </summary>
public sealed class IdentitySessionService(AppConfiguration configuration, IMemoryCache cache, IEnricherAiClient enricherAi) : IIdentitySessionService
{
    public async Task<IdentityUserResult?> ValidateSessionAsync(string externalSubject, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(externalSubject)) return null;

        var cacheKey = $"identity:{externalSubject}";
        if (cache.TryGetValue(cacheKey, out IdentityUserResult? cached) && cached is not null)
            return cached;

        var dto = await enricherAi.GetIdentityContextAsync(externalSubject, ct);
        if (dto is null) return null;

        var result = new IdentityUserResult
        {
            ExternalSubject = externalSubject,
            Email = dto.Email ?? string.Empty,
            DisplayName = dto.DisplayName ?? string.Empty,
            IsLoggedIn = true,
            OrgId = dto.OrgId,
            OrgBranchId = dto.OrgBranchId,
            CountryCode = dto.CountryCode,
            RoleIds = dto.RoleIds,
            Permissions = dto.Permissions,
        };

        var ttlMinutes = configuration.IdentitySessionCacheMinutes;
        cache.Set(cacheKey, result, TimeSpan.FromMinutes(Math.Max(1, ttlMinutes)));
        return result;
    }
}
