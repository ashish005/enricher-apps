using Microsoft.EntityFrameworkCore;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using TMS.DomainEntities;

namespace TMS.BAL.Services;

/// <summary>
/// Driver creation resolves the payout plan: explicit PlanId wins; otherwise the
/// org's IsDefault driver plan is assigned (auto-seed guarantees one per org).
/// Creation without any resolvable plan is rejected — payouts must never guess.
/// </summary>
public sealed class DriverEntityService(IAppDbContext db, ITenantContext tenant)
    : EntityService<Driver>(db, tenant)
{
    public override async Task<Driver> CreateAsync(Driver entity, CancellationToken ct = default)
    {
        if (entity.PlanId == 0)
        {
            var orgId = Tenant.OrgId ?? entity.OrgUnitId;
            var defaultPlan = await Db.Set<DriverPayoutPlan>().AsNoTracking()
                .FirstOrDefaultAsync(p => p.OrgUnitId == orgId && p.IsDefault && p.IsActive && !p.IsDeleted, ct);
            entity.PlanId = defaultPlan?.Id
                ?? throw new InvalidOperationException(
                    "No default driver payout plan exists for this org; create/seed a default plan before adding drivers.");
        }
        return await base.CreateAsync(entity, ct);
    }
}

/// <summary>
/// VehicleAssignment overlap guard (Phase 6.2): a vehicle or a driver may not hold
/// two assignments covering the same calendar date; adjacent ranges are allowed.
/// </summary>
public sealed class VehicleAssignmentEntityService(IAppDbContext db, ITenantContext tenant)
    : EntityService<VehicleAssignment>(db, tenant)
{
    public override async Task<VehicleAssignment> CreateAsync(VehicleAssignment entity, CancellationToken ct = default)
    {
        await EnsureNoOverlapAsync(entity, excludeId: null, ct);
        return await base.CreateAsync(entity, ct);
    }

    public override async Task<VehicleAssignment?> UpdateAsync(object id, VehicleAssignment payload, CancellationToken ct = default)
    {
        var probe = new VehicleAssignment
        {
            VehicleId = payload.VehicleId,
            DriverId = payload.DriverId,
            ValidFrom = payload.ValidFrom,
            ValidTill = payload.ValidTill,
        };
        await EnsureNoOverlapAsync(probe, excludeId: int.TryParse(id.ToString(), out var parsed) ? parsed : null, ct);
        return await base.UpdateAsync(id, payload, ct);
    }

    private async Task EnsureNoOverlapAsync(VehicleAssignment candidate, int? excludeId, CancellationToken ct)
    {
        if (candidate.ValidTill < candidate.ValidFrom)
            throw new InvalidOperationException("ValidTill cannot be before ValidFrom.");
        var overlap = await Db.Set<VehicleAssignment>().AsNoTracking()
            .AnyAsync(a => !a.IsDeleted
                && (excludeId == null || a.Id != excludeId.Value)
                && (a.VehicleId == candidate.VehicleId || a.DriverId == candidate.DriverId)
                && candidate.ValidFrom <= a.ValidTill && a.ValidFrom <= candidate.ValidTill, ct);
        if (overlap)
            throw new InvalidOperationException("Overlapping vehicle/driver assignment for the requested dates.");
    }
}
