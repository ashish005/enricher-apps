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
        var byName = (await db.Set<DriverPayoutPlan>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        if (byName.TryGetValue("Default Driver Plan", out var plan))
        {
            plan.IsDefault = true;
            plan.PayoutFrequency = PayoutFrequencyEnum.Monthly;
            plan.PayoutDay = 1;
        }
        else
        {
            plan = new DriverPayoutPlan
            {
                OrgUnitId = orgId,
                Name = "Default Driver Plan",
                IsDefault = true,
                PayoutFrequency = PayoutFrequencyEnum.Monthly,
                PayoutDay = 1
            };
            db.Set<DriverPayoutPlan>().Add(plan);
            byName[plan.Name] = plan;
        }

        var headDict = (await db.Set<DriverPayoutHead>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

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

            db.Set<DriverPayoutPlanHead>().Add(new DriverPayoutPlanHead
            {
                OrgUnitId = orgId,
                PlanId = plan.Id,
                HeadId = head.Id,
                BasedOn = basis,
                Frequency = frequency
            });
        }

        byName[plan.Name] = plan;
        return byName;
    }
}