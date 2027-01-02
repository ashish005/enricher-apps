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

/// <summary>Internal org/branch ids for system/worker paths (no user, no membership check).</summary>
public sealed record InternalTenantIds(Guid? InternalBranchId, string? CountryCode, string? TimeZoneId);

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
    /// <summary>Resolves internal org/branch ids for workers and system paths (no user/membership).</summary>
    Task<InternalTenantIds> MapTenantAsync(IAppDbContext db, Guid externalOrgIdRef, Guid externalBranchIdRef, CancellationToken ct = default);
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
        AppConfiguration? configuration = null)
    {
        _logger = logger;
        _aiClient = aiClient;
        _publisher = publisher;
        _cache = cache;
        _mappingTtl = TimeSpan.FromMinutes(Math.Max(1, configuration?.MappingCacheMinutes ?? 5));
        _branchTtl = TimeSpan.FromMinutes(Math.Max(1, configuration?.BranchCacheMinutes ?? 30));
    }

    public async Task<InternalTenantIds> MapTenantAsync(IAppDbContext db, Guid externalOrgIdRef, Guid externalBranchIdRef, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(db);

        var cacheKey = TenantCachePrefix + $"{externalOrgIdRef:N}:{externalBranchIdRef:N}";
        if (_cache?.TryGetValue(cacheKey, out InternalTenantIds? cached) == true && cached is not null)
            return cached;

        var result = await MapTenantUncachedAsync(db, externalOrgIdRef, externalBranchIdRef, ct);

        if (result is not null)
        {
            _cache?.Set(cacheKey, result, _mappingTtl);
        }
        return result;
    }

    private async Task<InternalTenantIds?> MapTenantUncachedAsync(IAppDbContext db, Guid externalOrgIdRef, Guid externalBranchIdRef, CancellationToken ct)
    {
        Guid? internalBranchId = null;
        string? countryCode = null;
        string? timeZoneId = null;

        var supportsBranch = db.Model.FindEntityType(typeof(OrgBranch)) is not null;
        if (supportsBranch && externalBranchIdRef is { } branchIdRef && branchIdRef != Guid.Empty)
        {
            var branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(b => b.OrgUnitIdRef == externalOrgIdRef && b.OrgBranchIdRef == branchIdRef && !b.IsDeleted, ct);
            var fetched = await FetchBranchAsync(branchIdRef, ct);

            if (branch is null)
            {
                // Creating a branch needs ai-ext data (name/country/timezone); without it we can't proceed.
                if (fetched is null) return null;

                branch = new OrgBranch
                {
                    Id = Guid.NewGuid(),
                    OrgUnitIdRef = externalOrgIdRef,
                    OrgBranchIdRef = branchIdRef,
                    Name = fetched.Name,
                    CountryCode = fetched.CountryCode,
                    TimeZoneId = fetched.TimeZoneId,
                    IsActive = true,
                    SeedStatusEnum = SeedStatus.None
                };
                db.Set<OrgBranch>().Add(branch);
            }
            else if (fetched is not null)
            {
                // Best-effort refresh — an unreachable ai-ext must not fail tenant mapping
                // for a branch we already have.
                branch.Name = fetched.Name;
                branch.CountryCode = fetched.CountryCode;
                branch.TimeZoneId = fetched.TimeZoneId;
            }
            await db.SaveChangesAsync(ct);

            internalBranchId = branch.Id;
            countryCode = branch.CountryCode;
            timeZoneId = branch.TimeZoneId;
        }

        return new InternalTenantIds(internalBranchId, countryCode, timeZoneId);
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

        if (branch is not null)
        {
            _logger.LogDebug("Branch {ExternalBranchId} resolved: Name={Name}, CountryCode={CountryCode}, TimeZoneId={TimeZoneId}", externalBranchId, branch.Name, branch.CountryCode, branch.TimeZoneId);
        }
        else
        {
            _logger.LogDebug("Branch {ExternalBranchId} not resolved from enricher-ai-extension; using token claims only", externalBranchId);
        }

        if (branch is not null)
        {
            _cache?.Set(cacheKey, new BranchCacheEntry(branch), _branchTtl);
        }
        return branch;
    }
}
