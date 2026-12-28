using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using Shared.Core;
using Shared.Infra;
using Shared.Infra.EnricherAi;
using Shared.Infra.Messaging;
using Shared.Infra.Persistence.DbContext;

namespace Shared.App.Tenancy;

/// <summary>Identity/tenant data carried by the JWT (enricher-ai-extension is the system of record).</summary>
public sealed record TenantMappingInput(
    Guid OrgId,
    Guid? ExternalBranchId,
    Guid ExternalUserId,
    string? BranchName,
    string? Name,
    string? Email,
    string? MobileNo,
    string? CountryCode,
    string? TimeZoneId);

/// <summary>
/// Internal surrogate ids exposed through ITenantContext: OrgBranch.Id —
/// matched from the external JWT refs. CountryId/TimeZoneId are resolved
/// branch attributes, not ids.
/// </summary>
public sealed record TenantMappingResult(
    Guid InternalOrgId,
    Guid InternalUserId,
    Guid? InternalBranchId,
    string? CountryCode,
    string? TimeZoneId);

/// <summary>Internal org/branch ids for system/worker paths (no user, no membership check).</summary>
public sealed record InternalTenantIds(Guid OrgId, Guid? BranchId, string? CountryCode, string? TimeZoneId);

/// <summary>
/// Maps JWT/header identity (org, branch) to this microservice's internal
/// OrgBranch rows — external refs in, internal ids out:
///   OrgId (claim)        → used directly as OrgUnitIdRef
///   OrgBranchId (claim)  → used directly as OrgBranchIdRef
/// A missing OrgBranch row is populated from enricher-ai-extension via
/// <see cref="IEnricherAiClient"/> (name/country/timezone are not in the token).
/// Results are cached in <see cref="IMemoryCache"/> (Tenancy:MappingCacheMinutes,
/// default 5) so the hot path costs zero DB round-trips; branch fetches are cached
/// separately (Tenancy:BranchCacheMinutes, default 30).
/// Callers run under system-for-tenant context (tenant filters bypassed) and every
/// query here is explicitly scoped. Apps opt in by mapping the shared entities;
/// services without them keep claim ids.
/// </summary>
public interface ITenantEntityMappingService
{
    Task<TenantMappingResult> MapAsync(IAppDbContext db, TenantMappingInput input, CancellationToken ct = default);

    /// <summary>Resolves internal org/branch ids for workers and system paths (no user/membership).</summary>
    Task<InternalTenantIds> MapTenantAsync(IAppDbContext db, Guid orgIdRef, Guid? externalBranchIdRef, CancellationToken ct = default);
}

public sealed class TenantEntityMappingService : ITenantEntityMappingService
{
    private readonly ILogger<TenantEntityMappingService> _logger;
    private readonly IEnricherAiClient? _aiClient;
    private readonly IMessagePublisher? _publisher;
    private readonly IMemoryCache? _cache;
    private readonly TimeSpan _mappingTtl;
    private readonly TimeSpan _branchTtl;

    private static readonly TimeSpan BranchFetchTimeout = TimeSpan.FromSeconds(3);
    private const string MappingCachePrefix = "tenancy:map:";
    private const string TenantCachePrefix = "tenancy:tenant:";
    private const string BranchCachePrefix = "tenancy:branch:";

    /// <summary>Caches branch lookups including misses so a bad/absent branch doesn't re-hit enricher-ai per request.</summary>
    private sealed record BranchCacheEntry(BranchRef? Branch);

    public TenantEntityMappingService(
        ILogger<TenantEntityMappingService> logger,
        IEnricherAiClient? aiClient = null,
        IMessagePublisher? publisher = null,
        IMemoryCache? cache = null,
        IConfiguration? configuration = null)
    {
        _logger = logger;
        _aiClient = aiClient;
        _publisher = publisher;
        _cache = cache;
        _mappingTtl = TimeSpan.FromMinutes(Math.Max(1, configuration?.GetValue("Tenancy:MappingCacheMinutes", 5) ?? 5));
        _branchTtl = TimeSpan.FromMinutes(Math.Max(1, configuration?.GetValue("Tenancy:BranchCacheMinutes", 30) ?? 30));
    }

    public async Task<TenantMappingResult> MapAsync(IAppDbContext db, TenantMappingInput input, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(input);

        var cacheKey = MappingCachePrefix + CacheKey(input);
        if (_cache?.TryGetValue(cacheKey, out TenantMappingResult? cached) == true && cached is not null)
            return cached;

        var result = await MapUncachedAsync(db, input, ct);

        _cache?.Set(cacheKey, result, _mappingTtl);
        return result;
    }

    public async Task<InternalTenantIds> MapTenantAsync(IAppDbContext db, Guid orgIdRef, Guid? externalBranchIdRef, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(db);

        var cacheKey = TenantCachePrefix + $"{orgIdRef:N}:{externalBranchIdRef?.ToString("N") ?? "-"}";
        if (_cache?.TryGetValue(cacheKey, out InternalTenantIds? cached) == true && cached is not null)
            return cached;

        var result = await MapTenantUncachedAsync(db, orgIdRef, externalBranchIdRef, ct);

        _cache?.Set(cacheKey, result, _mappingTtl);
        return result;
    }

    private static string CacheKey(TenantMappingInput input) => $"{input.OrgId:N}:{input.ExternalBranchId?.ToString("N") ?? "-"}:{input.ExternalUserId:N}";

    private async Task<TenantMappingResult> MapUncachedAsync(IAppDbContext db, TenantMappingInput input, CancellationToken ct)
    {
        // OrgId used directly (no OrgUnit surrogate).
        var internalOrgId = input.OrgId;

        Guid? internalBranchId;
        string? countryCode;
        string? timeZoneId;
        var supportsBranch = db.Model.FindEntityType(typeof(OrgBranch)) is not null;
        if (supportsBranch)
        {
            (internalBranchId, countryCode, timeZoneId) = await MapBranchAsync(db, internalOrgId, input, ct);
        }
        else
        {
            // App opted out of branch mapping — keep claim ids (filters still org-scope).
            internalBranchId = input.ExternalBranchId;
            countryCode = input.CountryCode;
            timeZoneId = input.TimeZoneId;
        }

        var internalUserId = input.ExternalUserId;
        // User/Member mapping is handled by IUserEntityMappingService separately
        // (but that service has been removed — org/user mapping is not needed).

        return new TenantMappingResult(internalOrgId, internalUserId, internalBranchId, countryCode, timeZoneId);
    }

    private async Task<InternalTenantIds> MapTenantUncachedAsync(IAppDbContext db, Guid orgIdRef, Guid? externalBranchIdRef, CancellationToken ct)
    {
        var supportsBranch = db.Model.FindEntityType(typeof(OrgBranch)) is not null;

        // OrgId used directly (no OrgUnit surrogate).
        var internalOrgId = orgIdRef;

        Guid? internalBranchId = externalBranchIdRef;
        string? countryCode = null;
        string? timeZoneId = null;
        if (supportsBranch && externalBranchIdRef is { } branchRef && branchRef != Guid.Empty)
        {
            var input = new TenantMappingInput(orgIdRef, branchRef, Guid.Empty, null, null, null, null, null, null);
            (internalBranchId, countryCode, timeZoneId) = await MapBranchAsync(db, internalOrgId, input, ct);
        }

        return new InternalTenantIds(internalOrgId, internalBranchId, countryCode, timeZoneId);
    }

    /// <summary>external branch ref → internal OrgBranch.Id, validated by OrgUnitIdRef + OrgBranchIdRef.</summary>
    private async Task<(Guid? InternalBranchId, string? CountryCode, string? TimeZoneId)> MapBranchAsync(IAppDbContext db, Guid internalOrgId, TenantMappingInput input, CancellationToken ct)
    {
        if (input.ExternalBranchId is not { } externalBranchId || externalBranchId == Guid.Empty)
            return (null, input.CountryCode, input.TimeZoneId);

        var branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(b =>
            b.OrgUnitIdRef == internalOrgId &&
            b.OrgBranchIdRef == externalBranchId &&
            !b.IsDeleted, ct);
        if (branch is null)
        {
            var fetched = await FetchBranchAsync(externalBranchId, ct);
            branch = new OrgBranch
            {
                Id = Guid.NewGuid(),
                OrgUnitIdRef = internalOrgId,
                OrgBranchIdRef = externalBranchId,
                Name = fetched?.Name ?? input.BranchName,
                CountryCode = fetched?.CountryCode ?? input.CountryCode ?? string.Empty,
                TimeZoneId = fetched?.TimeZoneId ?? input.TimeZoneId,
                IsActive = true,
                SeedStatusEnum = SeedStatus.None
            };
            db.Set<OrgBranch>().Add(branch);
            var saved = await SaveWithRaceRecoveryAsync(db, ct);
            if (!saved)
            {
                _logger.LogDebug("OrgBranch insert raced for external branch {ExternalBranchId} org {OrgUnitId}; re-reading winner", externalBranchId, internalOrgId);
                // Retry re-read a few times with small delays — the winner may still be committing.
                OrgBranch? winner = null;
                for (var attempt = 0; attempt < 5 && winner is null; attempt++)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(50 * (attempt + 1)), ct);
                    winner = await db.Set<OrgBranch>().FirstOrDefaultAsync(b =>
                        b.OrgUnitIdRef == internalOrgId && b.OrgBranchIdRef == externalBranchId && !b.IsDeleted, ct);
                }
                if (winner is null)
                    throw new InvalidOperationException("OrgBranch mapping race lost and winner not found.");
                branch = winner!;
            }
            else
            {
                _logger.LogInformation("Created OrgBranch mapping: external branch {ExternalBranchId} → internal {OrgBranchId} (org {OrgUnitId})",
                    externalBranchId, branch.Id, internalOrgId);
            }
        }
        else
        {
            var changed = false;
            if (string.IsNullOrWhiteSpace(branch.Name) && !string.IsNullOrWhiteSpace(input.BranchName)) { branch.Name = input.BranchName; changed = true; }
            if (!string.IsNullOrWhiteSpace(input.CountryCode) && branch.CountryCode != input.CountryCode) { branch.CountryCode = input.CountryCode; changed = true; }
            if (!string.IsNullOrWhiteSpace(input.TimeZoneId) && branch.TimeZoneId != input.TimeZoneId) { branch.TimeZoneId = input.TimeZoneId; changed = true; }

            if (string.IsNullOrWhiteSpace(branch.Name) || string.IsNullOrWhiteSpace(branch.CountryCode) || string.IsNullOrWhiteSpace(branch.TimeZoneId))
            {
                var fetched = await FetchBranchAsync(externalBranchId, ct);
                if (fetched is not null)
                {
                    if (string.IsNullOrWhiteSpace(branch.Name) && !string.IsNullOrWhiteSpace(fetched.Name)) { branch.Name = fetched.Name; changed = true; }
                    if (string.IsNullOrWhiteSpace(branch.CountryCode) && !string.IsNullOrWhiteSpace(fetched.CountryCode)) { branch.CountryCode = fetched.CountryCode; changed = true; }
                    if (string.IsNullOrWhiteSpace(branch.TimeZoneId) && !string.IsNullOrWhiteSpace(fetched.TimeZoneId)) { branch.TimeZoneId = fetched.TimeZoneId; changed = true; }
                }
            }
            if (changed) await db.SaveChangesAsync(ct);
        }
        return (branch.Id, branch.CountryCode, branch.TimeZoneId);
    }

    /// <summary>Best-effort branch enrichment from enricher-ai-extension, cached (hits and misses); null on any failure.</summary>
    private async Task<BranchRef?> FetchBranchAsync(Guid externalBranchId, CancellationToken ct)
    {
        if (_aiClient is null) return null;

        var cacheKey = BranchCachePrefix + externalBranchId.ToString("N");
        if (_cache?.TryGetValue(cacheKey, out BranchCacheEntry? entry) == true && entry is not null)
            return entry.Branch;

        BranchRef? branch;
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(BranchFetchTimeout);
            branch = await _aiClient.GetBranchAsync(externalBranchId, timeout.Token);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || ct.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "Failed to fetch branch {ExternalBranchId} from enricher-ai-extension; continuing with token claims", externalBranchId);
            branch = null;
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("Branch fetch for {ExternalBranchId} timed out; continuing with token claims", externalBranchId);
            branch = null;
        }

        if (branch is null)
            _logger.LogDebug("Branch {ExternalBranchId} not resolved from enricher-ai-extension; using token claims only", externalBranchId);

        _cache?.Set(cacheKey, new BranchCacheEntry(branch), _branchTtl);
        return branch;
    }

    /// <summary>Insert; on unique-index race (concurrent first login), detach the loser. Returns false when the race was lost.</summary>
    private static async Task<bool> SaveWithRaceRecoveryAsync(IAppDbContext db, CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            db.ClearTracked();
            return false;
        }
    }
}
