using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using Shared.Core;
using Shared.Infra;
using Shared.Infra.EnricherAi;
using Shared.Infra.Messaging;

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

/// <summary>
/// Internal surrogate ids exposed through ITenantContext: OrgUnit.Id / OrgBranch.Id /
/// OrgUser.Id — matched from the external JWT refs. CountryId/TimeZoneId are resolved
/// branch attributes, not ids.
/// </summary>
public sealed record TenantMappingResult(
    Guid InternalOrgId,
    Guid InternalUserId,
    Guid? InternalBranchId,
    int? CountryId,
    string? TimeZoneId);

/// <summary>Internal org/branch ids for system/worker paths (no user, no membership check).</summary>
public sealed record InternalTenantIds(Guid OrgId, Guid? BranchId, int? CountryId, string? TimeZoneId);

/// <summary>
/// Maps JWT/header identity (org, branch, user) to this microservice's internal
/// surrogate rows — external refs in, internal ids out:
///   OrgId (claim)        → OrgUnit.Id        (OrgUnit.OrgIdRef)
///   OrgBranchId (claim)  → OrgBranch.Id      (OrgBranch.OrgBranchIdRef, scoped by internal OrgUnitId)
///   UserId (claim/sub)   → OrgUser.Id        (OrgUser.ExternalUserRef)
///   (user, org)          → OrgMember         (orgId verification; inactive/deleted denies)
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

    /// <summary>Resolves internal org/branch ids for workers and system paths (no user/membership).</summary>
    Task<InternalTenantIds> MapTenantAsync(DbContext db, Guid orgIdRef, Guid? externalBranchIdRef, CancellationToken ct = default);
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

    public async Task<InternalTenantIds> MapTenantAsync(DbContext db, Guid orgIdRef, Guid? externalBranchIdRef, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(db);

        var cacheKey = TenantCachePrefix + $"{orgIdRef:N}:{externalBranchIdRef?.ToString("N") ?? "-"}";
        if (_cache?.TryGetValue(cacheKey, out InternalTenantIds? cached) == true && cached is not null)
            return cached;

        var result = await MapTenantUncachedAsync(db, orgIdRef, externalBranchIdRef, ct);

        _cache?.Set(cacheKey, result, _mappingTtl);
        return result;
    }

    private static string CacheKey(TenantMappingInput input) =>
        $"{input.OrgId:N}:{input.ExternalBranchId?.ToString("N") ?? "-"}:{input.ExternalUserId:N}";

    private async Task<TenantMappingResult> MapUncachedAsync(DbContext db, TenantMappingInput input, CancellationToken ct)
    {
        var supportsOrgUnit = db.Model.FindEntityType(typeof(OrgUnit)) is not null;
        var supportsUser = db.Model.FindEntityType(typeof(OrgUser)) is not null;
        var supportsBranch = db.Model.FindEntityType(typeof(OrgBranch)) is not null;
        var supportsMember = supportsUser && db.Model.FindEntityType(typeof(OrgMember)) is not null;

        var internalOrgId = supportsOrgUnit ? await MapOrgUnitAsync(db, input.OrgId, ct) : input.OrgId;

        Guid? internalBranchId;
        int? countryId;
        string? timeZoneId;
        if (supportsBranch)
        {
            (internalBranchId, countryId, timeZoneId) = await MapBranchAsync(
                db, internalOrgId, input, ct);
        }
        else
        {
            // App opted out of branch mapping — keep claim ids (filters still org-scope).
            internalBranchId = input.ExternalBranchId;
            countryId = input.CountryId;
            timeZoneId = input.TimeZoneId;
        }

        var internalUserId = supportsUser ? await MapUserAsync(db, input, ct) : input.ExternalUserId;
        if (supportsMember)
            await VerifyMembershipAsync(db, input, internalOrgId, internalBranchId, internalUserId, ct);

        return new TenantMappingResult(internalOrgId, internalUserId, internalBranchId, countryId, timeZoneId);
    }

    private async Task<InternalTenantIds> MapTenantUncachedAsync(DbContext db, Guid orgIdRef, Guid? externalBranchIdRef, CancellationToken ct)
    {
        var supportsOrgUnit = db.Model.FindEntityType(typeof(OrgUnit)) is not null;
        var supportsBranch = db.Model.FindEntityType(typeof(OrgBranch)) is not null;
        var internalOrgId = supportsOrgUnit ? await MapOrgUnitAsync(db, orgIdRef, ct) : orgIdRef;

        Guid? internalBranchId = externalBranchIdRef;
        int? countryId = null;
        string? timeZoneId = null;
        if (supportsBranch && externalBranchIdRef is { } branchRef && branchRef != Guid.Empty)
        {
            var input = new TenantMappingInput(orgIdRef, branchRef, Guid.Empty, null, null, null, null, null, null);
            (internalBranchId, countryId, timeZoneId) = await MapBranchAsync(db, internalOrgId, input, ct);
        }

        return new InternalTenantIds(internalOrgId, internalBranchId, countryId, timeZoneId);
    }

    /// <summary>external org claim → internal OrgUnit.Id (find-or-create by OrgIdRef).</summary>
    private async Task<Guid> MapOrgUnitAsync(DbContext db, Guid orgIdRef, CancellationToken ct)
    {
        var unit = await db.Set<OrgUnit>().FirstOrDefaultAsync(u => u.OrgIdRef == orgIdRef, ct);
        if (unit is not null) return unit.Id;

        unit = new OrgUnit { Id = Guid.NewGuid(), OrgIdRef = orgIdRef };
        db.Set<OrgUnit>().Add(unit);
        if (await SaveWithRaceRecoveryAsync(db, ct))
        {
            _logger.LogInformation("Created OrgUnit mapping: external org {OrgIdRef} → internal {OrgUnitId}", orgIdRef, unit.Id);
            return unit.Id;
        }

        _logger.LogDebug("OrgUnit insert raced for external org {OrgIdRef}; re-reading winner", orgIdRef);
        unit = await db.Set<OrgUnit>().FirstOrDefaultAsync(u => u.OrgIdRef == orgIdRef, ct)
            ?? throw new InvalidOperationException("OrgUnit mapping race lost and winner not found.");
        return unit.Id;
    }

    /// <summary>
    /// OrgId verification: find-or-create the (user, org) membership row keyed by the
    /// INTERNAL org id. An existing inactive or soft-deleted membership denies access —
    /// local revocation point.
    /// </summary>
    private async Task VerifyMembershipAsync(DbContext db, TenantMappingInput input, Guid internalOrgId, Guid? internalBranchId, Guid internalUserId, CancellationToken ct)
    {
        var member = await db.Set<OrgMember>().FirstOrDefaultAsync(
            m => m.OrgUserId == internalUserId && m.OrgUnitId == internalOrgId, ct);

        if (member is null)
        {
            member = new OrgMember
            {
                Id = Guid.NewGuid(),
                OrgUserId = internalUserId,
                OrgUnitId = internalOrgId,
                OrgBranchId = internalBranchId ?? Guid.Empty,
                IsActive = true,
            };
            db.Set<OrgMember>().Add(member);
            if (!await SaveWithRaceRecoveryAsync(db, ct))
            {
                _logger.LogDebug("OrgMember insert raced for user {OrgUserId} org {OrgUnitId}; re-reading winner", internalUserId, internalOrgId);
                member = await db.Set<OrgMember>().FirstOrDefaultAsync(
                    m => m.OrgUserId == internalUserId && m.OrgUnitId == internalOrgId, ct)
                    ?? throw new InvalidOperationException("OrgMember mapping race lost and winner not found.");
            }
            else
            {
                _logger.LogInformation("Created OrgMember: user {OrgUserId} verified for org {OrgUnitId} (branch {OrgBranchId})",
                    internalUserId, internalOrgId, internalBranchId ?? Guid.Empty);
            }
        }

        if (member.IsDeleted || !member.IsActive)
        {
            _logger.LogWarning("OrgMember access denied: user {OrgUserId} org {OrgUnitId} (IsActive={IsActive}, IsDeleted={IsDeleted})",
                internalUserId, internalOrgId, member.IsActive, member.IsDeleted);
            throw SecurityErrors.TenantAccessDenied();
        }

        // Keep the last-seen internal branch fresh (org-level requests store Guid.Empty).
        var branchId = internalBranchId ?? Guid.Empty;
        if (member.OrgBranchId != branchId)
        {
            member.OrgBranchId = branchId;
            await db.SaveChangesAsync(ct);
        }
    }

    /// <summary>external branch ref → internal OrgBranch.Id, scoped by internal OrgUnitId.</summary>
    private async Task<(Guid? InternalBranchId, int? CountryId, string? TimeZoneId)> MapBranchAsync(
        DbContext db, Guid internalOrgId, TenantMappingInput input, CancellationToken ct)
    {
        if (input.ExternalBranchId is not { } externalBranchId || externalBranchId == Guid.Empty)
            return (null, input.CountryId, input.TimeZoneId);

        var branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(
            b => b.OrgUnitId == internalOrgId && b.OrgBranchIdRef == externalBranchId && !b.IsDeleted, ct);
        if (branch is null)
        {
            var fetched = await FetchBranchAsync(externalBranchId, ct);
            branch = new OrgBranch
            {
                Id = Guid.NewGuid(),
                OrgUnitId = internalOrgId,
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
                _logger.LogDebug("OrgBranch insert raced for external branch {ExternalBranchId} org {OrgUnitId}; re-reading winner", externalBranchId, internalOrgId);
                branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(
                    b => b.OrgUnitId == internalOrgId && b.OrgBranchIdRef == externalBranchId && !b.IsDeleted, ct)
                    ?? throw new InvalidOperationException("OrgBranch mapping race lost and winner not found.");
            }
            else
            {
                _logger.LogInformation("Created OrgBranch mapping: external branch {ExternalBranchId} → internal {OrgBranchId} (org {OrgUnitId})",
                    externalBranchId, branch.Id, internalOrgId);

                // Publish seed request to outbox so the worker seeds master data for the new branch
                await PublishSeedReqAsync(db, internalOrgId, branch.Id, ct);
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
                _logger.LogDebug("OrgUser insert raced for external user {ExternalUserRef}; re-reading winner", input.ExternalUserId);
                user = await db.Set<OrgUser>().FirstOrDefaultAsync(
                    u => u.ExternalUserRef == input.ExternalUserId, ct)
                    ?? throw new InvalidOperationException("OrgUser mapping race lost and winner not found.");
            }
            else
            {
                _logger.LogInformation("Created OrgUser mapping: external user {ExternalUserRef} → internal {OrgUserId}",
                    input.ExternalUserId, user.Id);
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

        if (branch is null)
            _logger.LogDebug("Branch {ExternalBranchId} not resolved from enricher-ai-extension; using token claims only", externalBranchId);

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

    /// <summary>
    /// Publishes a <see cref="SeedReq"/> to the transactional outbox for a newly created branch.
    /// The worker's outbox processor drains it and <see cref="TMS.Worker.Handlers.TenantSeedHandler"/>
    /// runs the seed (Tier G → Tier C → Tier O) inside one transaction.
    /// </summary>
    private async Task PublishSeedReqAsync(DbContext db, Guid orgId, Guid branchId, CancellationToken ct)
    {
        if (_publisher is null)
        {
            _logger.LogDebug("Seed request not published for branch {BranchId}: IMessagePublisher not configured", branchId);
            return;
        }

        try
        {
            var envelope = new MessageEnvelope<SeedReq>(
                MessageId: Guid.NewGuid(),
                MessageType: nameof(SeedReq),
                OrgId: orgId,
                OrgBranchId: branchId,
                Priority: MessagePriority.Normal,
                Payload: new SeedReq
                {
                    OrgId = orgId,
                    OrgBranchId = branchId,
                    ApplyDemoSeed = false
                },
                ActorType: MessageActorType.System,
                UserId: null,
                CorrelationId: null,
                CausationId: null);

            await _publisher.PublishAsync(envelope, ct);
            await db.SaveChangesAsync(ct);
            _logger.LogInformation("Published seed request for branch {BranchId} (org {OrgId})", branchId, orgId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to publish seed request for branch {BranchId} (org {OrgId}); seed can be triggered later via API", branchId, orgId);
        }
    }
}
