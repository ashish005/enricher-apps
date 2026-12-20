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
    public async Task<Dictionary<string, DriverPayoutPlan>> SeedDriverPayoutPlanAsync(Guid orgId, CancellationToken ct = default)
    {
        var byCode = (await db.Set<DriverPayoutPlan>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        if (byCode.TryGetValue("DEFAULT_DRIVER_PLAN", out var plan))
        {
            plan.Code = "DEFAULT_DRIVER_PLAN";
            plan.Name = "Default Driver Plan";
            plan.IsDefault = true;
            plan.PayoutFrequency = PayoutFrequencyEnum.Monthly;
            plan.PayoutDay = 1;
        }
        else
        {
            plan = new DriverPayoutPlan
            {
                Name = "Default Driver Plan",
                Code = "DEFAULT_DRIVER_PLAN",
                IsDefault = true,
                PayoutFrequency = PayoutFrequencyEnum.Monthly,
                PayoutDay = 1
            };
            db.Set<DriverPayoutPlan>().Add(plan);
            byCode[plan.Code] = plan;
        }

        var headDict = (await db.Set<DriverPayoutHead>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        var planHeadMap = new (string HeadName, PayoutBasisEnum Basis, PayoutFrequencyEnum Frequency)[]
        {
            ("Fixed Salary", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
            ("Per Km Incentive", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
            ("Booking Incentive", PayoutBasisEnum.PerBooking, PayoutFrequencyEnum.Monthly),
            ("Attendance Bonus", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
            ("Night Shift Allowance", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        };

        var planHeadDict = (await db.Set<DriverPayoutPlanHead>()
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

            var headEntity = new DriverPayoutPlanHead
            {
                PlanId = plan.Id,
                HeadId = head.Id,
                BasedOn = basis,
                Frequency = frequency
            };
            headEntity.Plan = plan;
            plan.PlanHeads.Add(headEntity);
            db.Set<DriverPayoutPlanHead>().Add(headEntity);
        }

        byCode[plan.Code] = plan;
        return byCode;
    }
}