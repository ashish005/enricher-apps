using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core.Entities;

namespace Shared.BAL.Services;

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

/// <summary>Internal ids to expose through ITenantContext (fall back to claim ids when unmapped).</summary>
public sealed record TenantMappingResult(Guid InternalUserId, Guid? InternalBranchId);

/// <summary>
/// Maps JWT/header identity (org, branch, user) to this microservice's internal
/// <see cref="OrgBranch"/>/<see cref="OrgUser"/> rows: find-or-create by external refs
/// (OrgUnitId + OrgBranchIdRef / ExternalUserRef). Callers run under system-for-tenant
/// context (tenant filters bypassed) and every query here is explicitly scoped.
/// Apps opt in by mapping the shared entities; services without them keep claim ids.
/// </summary>
public interface ITenantEntityMappingService
{
    Task<TenantMappingResult> MapAsync(DbContext db, TenantMappingInput input, CancellationToken ct = default);
}

public sealed class TenantEntityMappingService(ILogger<TenantEntityMappingService> logger) : ITenantEntityMappingService
{
    public async Task<TenantMappingResult> MapAsync(DbContext db, TenantMappingInput input, CancellationToken ct = default)
    {
        var internalBranchId = await MapBranchAsync(db, input, ct);
        var internalUserId = await MapUserAsync(db, input, ct);
        return new TenantMappingResult(internalUserId, internalBranchId);
    }

    private async Task<Guid?> MapBranchAsync(DbContext db, TenantMappingInput input, CancellationToken ct)
    {
        if (input.ExternalBranchId is not { } externalBranchId || externalBranchId == Guid.Empty) return null;
        if (db.Model.FindEntityType(typeof(OrgBranch)) is null) return input.ExternalBranchId;

        var branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(
            b => b.OrgUnitId == input.OrgId && b.OrgBranchIdRef == externalBranchId && !b.IsDeleted, ct);
        if (branch is null)
        {
            branch = new OrgBranch
            {
                Id = Guid.NewGuid(),
                OrgUnitId = input.OrgId,
                OrgBranchIdRef = externalBranchId,
                Name = input.BranchName,
                CountryId = input.CountryId ?? 0,
                TimeZoneId = input.TimeZoneId,
                IsActive = true,
            };
            db.Set<OrgBranch>().Add(branch);
            await SaveWithRaceRecoveryAsync(db, () => db.Set<OrgBranch>().FirstOrDefaultAsync(
                b => b.OrgUnitId == input.OrgId && b.OrgBranchIdRef == externalBranchId && !b.IsDeleted, ct), ct);
        }
        else
        {
            var changed = false;
            if (string.IsNullOrWhiteSpace(branch.Name) && !string.IsNullOrWhiteSpace(input.BranchName)) { branch.Name = input.BranchName; changed = true; }
            if (input.CountryId is { } countryId && branch.CountryId != countryId) { branch.CountryId = countryId; changed = true; }
            if (!string.IsNullOrWhiteSpace(input.TimeZoneId) && branch.TimeZoneId != input.TimeZoneId) { branch.TimeZoneId = input.TimeZoneId; changed = true; }
            if (changed) await db.SaveChangesAsync(ct);
        }
        return branch.Id;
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
            await SaveWithRaceRecoveryAsync(db, () => db.Set<OrgUser>().FirstOrDefaultAsync(
                u => u.ExternalUserRef == input.ExternalUserId, ct), ct);
        }
        else
        {
            var changed = false;
            if (string.IsNullOrWhiteSpace(user.Name) && !string.IsNullOrWhiteSpace(input.Name)) { user.Name = input.Name; changed = true; }
            if (string.IsNullOrWhiteSpace(user.Email) && !string.IsNullOrWhiteSpace(input.Email)) { user.Email = input.Email; changed = true; }
            if (string.IsNullOrWhiteSpace(user.MobileNo) && !string.IsNullOrWhiteSpace(input.MobileNo)) { user.MobileNo = input.MobileNo; changed = true; }
            if (changed) await db.SaveChangesAsync(ct);
        }
        return user.Id;
    }

    /// <summary>Insert; on unique-index race (concurrent first login), detach and re-read the winner.</summary>
    private static async Task<bool> SaveWithRaceRecoveryAsync<T>(DbContext db, Func<Task<T?>> requery, CancellationToken ct)
        where T : class
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();
            return await requery() is not null;
        }
    }
}
