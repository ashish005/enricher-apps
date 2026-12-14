using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core.Entities;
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
/// <see cref="OrgBranch"/>/<see cref="OrgUser"/> rows: find-or-create by external refs
/// (OrgUnitId + OrgBranchIdRef / ExternalUserRef). A missing branch row is populated from
/// enricher-ai-extension via <see cref="IEnricherAiClient"/> (name/country/timezone are not
/// in the token); an existing user row is refreshed from the latest token claims.
/// Callers run under system-for-tenant context (tenant filters bypassed) and every query
/// here is explicitly scoped. Apps opt in by mapping the shared entities; services without
/// them keep claim ids.
/// </summary>
public interface ITenantEntityMappingService
{
    Task<TenantMappingResult> MapAsync(DbContext db, TenantMappingInput input, CancellationToken ct = default);
}

public sealed class TenantEntityMappingService(
    ILogger<TenantEntityMappingService> logger,
    IEnricherAiClient? aiClient = null) : ITenantEntityMappingService
{
    private static readonly TimeSpan BranchFetchTimeout = TimeSpan.FromSeconds(3);

    public async Task<TenantMappingResult> MapAsync(DbContext db, TenantMappingInput input, CancellationToken ct = default)
    {
        var (internalBranchId, countryId, timeZoneId) = await MapBranchAsync(db, input, ct);
        var internalUserId = await MapUserAsync(db, input, ct);
        return new TenantMappingResult(internalUserId, internalBranchId, countryId, timeZoneId);
    }

    private async Task<(Guid? InternalBranchId, int? CountryId, string? TimeZoneId)> MapBranchAsync(
        DbContext db, TenantMappingInput input, CancellationToken ct)
    {
        if (input.ExternalBranchId is not { } externalBranchId || externalBranchId == Guid.Empty)
            return (null, input.CountryId, input.TimeZoneId);
        if (db.Model.FindEntityType(typeof(OrgBranch)) is null)
            return (input.ExternalBranchId, input.CountryId, input.TimeZoneId);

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
        if (db.Model.FindEntityType(typeof(OrgUser)) is null) return input.ExternalUserId;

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

    /// <summary>Best-effort branch enrichment from enricher-ai-extension; null on any failure (claims-only row still created/reused).</summary>
    private async Task<BranchRef?> FetchBranchAsync(Guid externalBranchId, CancellationToken ct)
    {
        if (aiClient is null) return null;
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(BranchFetchTimeout);
            return await aiClient.GetBranchAsync(externalBranchId, timeout.Token);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "Failed to fetch branch {ExternalBranchId} from enricher-ai-extension; continuing with token claims", externalBranchId);
            return null;
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Branch fetch for {ExternalBranchId} timed out; continuing with token claims", externalBranchId);
            return null;
        }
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
