using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, VehiclePayoutPlan>> SeedVehiclePayoutPlanAsync(Guid orgId, CancellationToken ct = default)
    {
        var byCode = (await db.Set<VehiclePayoutPlan>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        if (byCode.TryGetValue("DEFAULT_VEHICLE_PLAN", out var plan))
        {
            plan.Code = "DEFAULT_VEHICLE_PLAN";
            plan.Name = "Default Vehicle Plan";
            plan.IsDefault = true;
        }
        else
        {
            plan = new VehiclePayoutPlan
            {
                Name = "Default Vehicle Plan",
                Code = "DEFAULT_VEHICLE_PLAN",
                IsDefault = true
            };
            db.Set<VehiclePayoutPlan>().Add(plan);
            byCode[plan.Code] = plan;
        }

        var headDict = (await db.Set<VehiclePayoutHead>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        var planHeadMap = new (string HeadName, PayoutBasisEnum Basis, PayoutFrequencyEnum Frequency)[]
        {
            ("Lease Share", PayoutBasisEnum.LeaseShare, PayoutFrequencyEnum.Monthly),
            ("Revenue Share", PayoutBasisEnum.RevenueShare, PayoutFrequencyEnum.Monthly),
            ("Fixed Lease Rent", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
            ("Per Km Revenue", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
            ("Maintenance Recovery", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
            ("Insurance Recovery", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        };

        var planHeadDict = (await db.Set<VehiclePayoutPlanHead>()
            .Where(x => x.OrgUnitId == orgId && x.PlanId == plan.Id)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.HeadId}", StringComparer.OrdinalIgnoreCase);

        foreach (var (headName, basis, frequency) in planHeadMap)
        {
            if (!headDict.TryGetValue(headName, out var head)) continue;
            var key = head.Id.ToString();

            if (planHeadDict.TryGetValue(key, out var existing))
            {
                existing.BasedOn = basis;
                existing.Frequency = frequency;
                continue;
            }

            var headEntity = new VehiclePayoutPlanHead
            {
                PlanId = plan.Id,
                HeadId = head.Id,
                BasedOn = basis,
                Frequency = frequency
            };
            headEntity.Plan = plan;
            plan.PlanHeads.Add(headEntity);
            db.Set<VehiclePayoutPlanHead>().Add(headEntity);
        }

        byCode[plan.Code] = plan;
        return byCode;
    }
}