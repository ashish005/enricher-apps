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
    public async Task<Dictionary<string, VehicleType>> SeedVehicleTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        var byName = (await db.Set<VehicleType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Name}|{x.MasterType}", StringComparer.OrdinalIgnoreCase);

        foreach (var def in VehicleCatalog.VehicleTypes)
        {
            var key = $"{def.Name}|{def.MasterType}";
            if (byName.TryGetValue(key, out var entity))
            {
                entity.MasterType = def.MasterType;
                entity.IsForGoods = def.IsForGoods;
                continue;
            }

            entity = new VehicleType
            {
                OrgUnitId = orgId,
                Name = def.Name,
                MasterType = def.MasterType,
                IsForGoods = def.IsForGoods
            };
            db.Set<VehicleType>().Add(entity);
            byName[key] = entity;
        }

        return byName;
    }
}