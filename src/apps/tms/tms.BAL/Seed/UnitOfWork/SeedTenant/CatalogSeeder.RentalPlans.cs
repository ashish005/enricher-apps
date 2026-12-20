using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, RentalPlan>> SeedRentalPlansAsync(Guid orgId, CancellationToken ct = default)
    {
        var byCode = (await db.Set<RentalPlan>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        var modelDict = (await db.Set<VehicleModel>()
            .Where(x => x.OrgUnitId == orgId && null != x.Code)
            .ToListAsync(ct))
            .GroupBy(x => x.Code!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var handledCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var def in RentalCatalog.Plans)
        {
            var matchingModels = modelDict.Values
                .Where(m => m.Code == def.VehicleModelCode)
                .ToList();

            if (!matchingModels.Any())
            {
                logger.LogDebug("No matching vehicle model found for {ModelCode}, skipping rental plan {PlanName}", def.VehicleModelCode, def.Name);
                continue;
            }

            foreach (var model in matchingModels)
            {
                if (handledCodes.Contains(def.Code)) continue;

                var rate = def.BaseRate * def.RateMultiplier;
                var deposit = def.SecurityDeposit * def.RateMultiplier;

                if (byCode.TryGetValue(def.Code, out var entity))
                {
                    entity.Code = def.Code;
                    entity.VehicleModelId = model.Id;
                    entity.PlanType = def.PlanType;
                    entity.Duration = def.Duration;
                    entity.Rate = rate;
                    entity.SecurityDeposit = deposit;
                    entity.CurrencyCode = def.CurrencyCode;
                    entity.EnergyIncluded = def.EnergyIncluded;
                    entity.IncludesMaintenance = def.IncludesMaintenance;
                    entity.IncludesInsurance = def.IncludesInsurance;
                    entity.MinLeaseMonths = def.PlanType == RentalPlanType.Lease ? 6 : null;
                    entity.MaxLeaseMonths = def.PlanType == RentalPlanType.Lease ? 24 : null;
                    entity.InstallmentGenerationMode = def.PlanType == RentalPlanType.Lease ? InstallmentGenerationMode.Rolling : InstallmentGenerationMode.Rolling;
                    entity.LateFeeRatePerDay = def.PlanType == RentalPlanType.Lease ? rate * 0.05m : 0m;
                    entity.LateFeeGraceDays = def.PlanType == RentalPlanType.Lease ? 2 : 0;
                    handledCodes.Add(def.Code);
                    continue;
                }

                entity = new RentalPlan
                {
                    Code = def.Code,
                    VehicleModelId = model.Id,
                    PlanType = def.PlanType,
                    Duration = def.Duration,
                    Rate = rate,
                    SecurityDeposit = deposit,
                    CurrencyCode = def.CurrencyCode,
                    EnergyIncluded = def.EnergyIncluded,
                    IncludesMaintenance = def.IncludesMaintenance,
                    IncludesInsurance = def.IncludesInsurance,
                    MinLeaseMonths = def.PlanType == RentalPlanType.Lease ? 6 : null,
                    MaxLeaseMonths = def.PlanType == RentalPlanType.Lease ? 24 : null,
                    InstallmentGenerationMode = def.PlanType == RentalPlanType.Lease ? InstallmentGenerationMode.Rolling : InstallmentGenerationMode.Rolling,
                    LateFeeRatePerDay = def.PlanType == RentalPlanType.Lease ? rate * 0.05m : 0m,
                    LateFeeGraceDays = def.PlanType == RentalPlanType.Lease ? 2 : 0
                };
                db.Set<RentalPlan>().Add(entity);
                byCode[entity.Code] = entity;
                handledCodes.Add(def.Code);
            }
        }

        return byCode;
    }
}