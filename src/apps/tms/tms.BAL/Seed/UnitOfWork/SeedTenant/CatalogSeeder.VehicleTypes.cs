using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, VehicleType>> SeedVehicleTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        var byCode = (await db.Set<VehicleType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        foreach (var def in VehicleCatalog.VehicleTypes)
        {
            if (byCode.TryGetValue(def.Code, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                entity.MasterType = def.MasterType;
                entity.IsForGoods = def.IsForGoods;
                continue;
            }

            entity = new VehicleType
            {
                OrgUnitId = orgId,
                Name = def.Name,
                Code = def.Code,
                MasterType = def.MasterType,
                IsForGoods = def.IsForGoods
            };
            db.Set<VehicleType>().Add(entity);
            byCode[entity.Code] = entity;
        }

        return byCode;
    }
}