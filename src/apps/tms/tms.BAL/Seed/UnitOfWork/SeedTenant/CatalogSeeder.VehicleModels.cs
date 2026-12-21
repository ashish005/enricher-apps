using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, VehicleModel>> SeedVehicleModelsAsync(Guid orgId, CancellationToken ct = default)
    {
        var byCode = (await db.Set<VehicleModel>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        var manufacturerDict = (await db.Set<VehicleManufacturer>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        var vehicleTypeDict = (await db.Set<VehicleType>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        var fuelTypeDict = (await db.Set<FuelType>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        foreach (var def in VehicleCatalog.Models)
        {
            if (!manufacturerDict.TryGetValue(def.ManufacturerCode, out var mfr))
            {
                logger.LogWarning("Manufacturer {ManufacturerCode} not found for model {Model}", def.ManufacturerCode, def.Name);
                continue;
            }
            if (!vehicleTypeDict.TryGetValue(def.VehicleTypeCode, out var vt))
            {
                logger.LogWarning("Vehicle type {VehicleTypeCode} not found for model {Model}", def.VehicleTypeCode, def.Name);
                continue;
            }
            if (!fuelTypeDict.TryGetValue(def.FuelTypeCode, out var ft))
            {
                logger.LogWarning("Fuel type {FuelTypeCode} not found for model {Model}", def.FuelTypeCode, def.Name);
                continue;
            }

            if (byCode.TryGetValue(def.Code, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                entity.VehicleTypeId = vt.Id;
                entity.FuelTypeId = ft.Id;
                entity.Mileage = def.Mileage;
                continue;
            }

            entity = new VehicleModel
            {
                Name = def.Name,
                Code = def.Code,
                ManufactureId = mfr.Id,
                VehicleTypeId = vt.Id,
                FuelTypeId = ft.Id,
                Mileage = def.Mileage
            };
            db.Set<VehicleModel>().Add(entity);
            byCode[entity.Code] = entity;
        }

        return byCode;
    }
}