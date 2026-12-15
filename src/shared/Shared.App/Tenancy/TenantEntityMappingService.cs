using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core.Entities;
using Shared.Infra;
using Shared.Infra.EnricherAi;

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
    int? CountryId,
    string? TimeZoneId);

/// <summary>Internal ids (with resolved branch location) to expose through ITenantContext (fall back to claim ids when unmapped).</summary>
public sealed record TenantMappingResult(Guid InternalUserId, Guid? InternalBranchId, int? CountryId, string? TimeZoneId);

/// <summary>
/// Maps JWT/header identity (org, branch, user) to this microservice's internal
/// <see cref="OrgUser"/>/<see cref="OrgMember"/>/<see cref="OrgBranch"/> rows:
/// find-or-create by external refs (ExternalUserRef / OrgUserId+OrgUnitId /
/// OrgUnitId+OrgBranchIdRef). OrgMember is the orgId verification record — an
/// inactive or deleted membership throws <see cref="AppSecurityException"/>.
/// A missing/incomplete branch row is populated from enricher-ai-extension via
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
    Task<TenantMappingResult> MapAsync(DbContext db, TenantMappingInput input, CancellationToken ct = default);
}

public sealed class TenantEntityMappingService : ITenantEntityMappingService
{
    private readonly ILogger<TenantEntityMappingService> _logger;
    private readonly IEnricherAiClient? _aiClient;
    private readonly IMemoryCache? _cache;
    private readonly TimeSpan _mappingTtl;
    private readonly TimeSpan _branchTtl;

    private static readonly TimeSpan BranchFetchTimeout = TimeSpan.FromSeconds(3);
    private const string MappingCachePrefix = "tenancy:map:";
    private const string BranchCachePrefix = "tenancy:branch:";

    /// <summary>Caches branch lookups including misses so a bad/absent branch doesn't re-hit enricher-ai per request.</summary>
    private sealed record BranchCacheEntry(BranchRef? Branch);

    public TenantEntityMappingService(
        ILogger<TenantEntityMappingService> logger,
        IEnricherAiClient? aiClient = null,
        IMemoryCache? cache = null,
        IConfiguration? configuration = null)
    {
        _logger = logger;
        _aiClient = aiClient;
        _cache = cache;
        _mappingTtl = TimeSpan.FromMinutes(Math.Max(1, configuration?.GetValue("Tenancy:MappingCacheMinutes", 5) ?? 5));
        _branchTtl = TimeSpan.FromMinutes(Math.Max(1, configuration?.GetValue("Tenancy:BranchCacheMinutes", 30) ?? 30));
    }

    public async Task<TenantMappingResult> MapAsync(DbContext db, TenantMappingInput input, CancellationToken ct = default)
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

    private static string CacheKey(TenantMappingInput input) =>
        $"{input.OrgId:N}:{input.ExternalBranchId?.ToString("N") ?? "-"}:{input.ExternalUserId:N}";

    private async Task<TenantMappingResult> MapUncachedAsync(DbContext db, TenantMappingInput input, CancellationToken ct)
    {
        var supportsUser = db.Model.FindEntityType(typeof(OrgUser)) is not null;
        var supportsBranch = db.Model.FindEntityType(typeof(OrgBranch)) is not null;
        var supportsMember = supportsUser && db.Model.FindEntityType(typeof(OrgMember)) is not null;

        // OrgUser is global (keyed by ExternalUserRef); membership is per user+org.
        var internalUserId = supportsUser ? await MapUserAsync(db, input, ct) : input.ExternalUserId;
        if (supportsMember)
            await VerifyMembershipAsync(db, input, internalUserId, ct);

        Guid? internalBranchId;
        int? countryId;
        string? timeZoneId;
        if (supportsBranch)
        {
            (internalBranchId, countryId, timeZoneId) = await MapBranchAsync(db, input, ct);
        }
        else
        {
            // App opted out of branch mapping — keep claim ids (filters still org-scope).
            internalBranchId = input.ExternalBranchId;
            countryId = input.CountryId;
            timeZoneId = input.TimeZoneId;
        }

        return new TenantMappingResult(internalUserId, internalBranchId, countryId, timeZoneId);
    }

    /// <summary>
    /// OrgId verification: find-or-create the (user, org) membership row. An existing
    /// inactive or soft-deleted membership denies access — local revocation point.
    /// </summary>
    private async Task VerifyMembershipAsync(DbContext db, TenantMappingInput input, Guid internalUserId, CancellationToken ct)
    {
        var member = await db.Set<OrgMember>().FirstOrDefaultAsync(
            m => m.OrgUserId == internalUserId && m.OrgUnitId == input.OrgId, ct);

        if (member is null)
        {
            member = new OrgMember
            {
                Id = Guid.NewGuid(),
                OrgUserId = internalUserId,
                OrgUnitId = input.OrgId,
                OrgBranchIdRef = input.ExternalBranchId ?? Guid.Empty,
                IsActive = true,
            };
            db.Set<OrgMember>().Add(member);
            if (!await SaveWithRaceRecoveryAsync(db, ct))
            {
                member = await db.Set<OrgMember>().FirstOrDefaultAsync(
                    m => m.OrgUserId == internalUserId && m.OrgUnitId == input.OrgId, ct)
                    ?? throw new InvalidOperationException("OrgMember mapping race lost and winner not found.");
            }
        }

        if (member.IsDeleted || !member.IsActive)
            throw SecurityErrors.TenantAccessDenied();

        // Keep the last-seen branch ref fresh (org-level requests store Guid.Empty).
        var branchRef = input.ExternalBranchId ?? Guid.Empty;
        if (member.OrgBranchIdRef != branchRef)
        {
            member.OrgBranchIdRef = branchRef;
            await db.SaveChangesAsync(ct);
        }
    }

    private async Task<(Guid? InternalBranchId, int? CountryId, string? TimeZoneId)> MapBranchAsync(
        DbContext db, TenantMappingInput input, CancellationToken ct)
    {
        if (input.ExternalBranchId is not { } externalBranchId || externalBranchId == Guid.Empty)
            return (null, input.CountryId, input.TimeZoneId);

        var branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(
            b => b.OrgUnitId == input.OrgId && b.OrgBranchIdRef == externalBranchId && !b.IsDeleted, ct);
        if (branch is null)
        {
            var fetched = await FetchBranchAsync(externalBranchId, ct);
            branch = new OrgBranch
            {
                Id = Guid.NewGuid(),
                OrgUnitId = input.OrgId,
                OrgBranchIdRef = externalBranchId,
                Name = fetched?.Name ?? input.BranchName,
                CountryId = fetched?.CountryId ?? input.CountryId ?? 0,
                TimeZoneId = fetched?.TimeZoneId ?? input.TimeZoneId,
                IsActive = true,
            };
            db.Set<OrgBranch>().Add(branch);
            var saved = await SaveWithRaceRecoveryAsync(db, ct);
            if (!saved)
            {
                branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(
                    b => b.OrgUnitId == input.OrgId && b.OrgBranchIdRef == externalBranchId && !b.IsDeleted, ct)
                    ?? throw new InvalidOperationException("OrgBranch mapping race lost and winner not found.");
            }
        }
        else
        {
            var changed = false;
            if (string.IsNullOrWhiteSpace(branch.Name) && !string.IsNullOrWhiteSpace(input.BranchName)) { branch.Name = input.BranchName; changed = true; }
            if (input.CountryId is { } countryId && branch.CountryId != countryId) { branch.CountryId = countryId; changed = true; }
            if (!string.IsNullOrWhiteSpace(input.TimeZoneId) && branch.TimeZoneId != input.TimeZoneId) { branch.TimeZoneId = input.TimeZoneId; changed = true; }

            if (string.IsNullOrWhiteSpace(branch.Name) || branch.CountryId == 0 || string.IsNullOrWhiteSpace(branch.TimeZoneId))
            {
                var fetched = await FetchBranchAsync(externalBranchId, ct);
                if (fetched is not null)
                {
                    if (string.IsNullOrWhiteSpace(branch.Name) && !string.IsNullOrWhiteSpace(fetched.Name)) { branch.Name = fetched.Name; changed = true; }
                    if (branch.CountryId == 0 && fetched.CountryId is { } fetchedCountryId) { branch.CountryId = fetchedCountryId; changed = true; }
                    if (string.IsNullOrWhiteSpace(branch.TimeZoneId) && !string.IsNullOrWhiteSpace(fetched.TimeZoneId)) { branch.TimeZoneId = fetched.TimeZoneId; changed = true; }
                }
            }
            if (changed) await db.SaveChangesAsync(ct);
        }
        return (branch.Id, branch.CountryId == 0 ? null : branch.CountryId, branch.TimeZoneId);
    }

    private async Task<Guid> MapUserAsync(DbContext db, TenantMappingInput input, CancellationToken ct)
    {
        var user = await db.Set<OrgUser>().FirstOrDefaultAsync(
            u => u.ExternalUserRef == input.ExternalUserId, ct);
        if (user is null)
        {
            user = new OrgUser
            {
                Id = Guid.NewGuid(),
                ExternalUserRef = input.ExternalUserId,
                Name = input.Name,
                Email = input.Email,
                MobileNo = input.MobileNo,
            };
            db.Set<OrgUser>().Add(user);
            var saved = await SaveWithRaceRecoveryAsync(db, ct);
            if (!saved)
            {
                user = await db.Set<OrgUser>().FirstOrDefaultAsync(
                    u => u.ExternalUserRef == input.ExternalUserId, ct)
                    ?? throw new InvalidOperationException("OrgUser mapping race lost and winner not found.");
            }
        }
        else
        {
            var changed = false;
            if (!string.IsNullOrWhiteSpace(input.Name) && user.Name != input.Name) { user.Name = input.Name; changed = true; }
            if (!string.IsNullOrWhiteSpace(input.Email) && user.Email != input.Email) { user.Email = input.Email; changed = true; }
            if (!string.IsNullOrWhiteSpace(input.MobileNo) && user.MobileNo != input.MobileNo) { user.MobileNo = input.MobileNo; changed = true; }
            if (changed) await db.SaveChangesAsync(ct);
        }
        return user.Id;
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

        _cache?.Set(cacheKey, new BranchCacheEntry(branch), _branchTtl);
        return branch;
    }

    /// <summary>Insert; on unique-index race (concurrent first login), detach the loser. Returns false when the race was lost.</summary>
    private static async Task<bool> SaveWithRaceRecoveryAsync(DbContext db, CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();
            return false;
        }
    }
}
