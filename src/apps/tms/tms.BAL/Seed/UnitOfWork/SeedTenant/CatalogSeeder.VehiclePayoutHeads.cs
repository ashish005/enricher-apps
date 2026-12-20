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
    public async Task<Dictionary<string, VehiclePayoutHead>> SeedVehiclePayoutHeadsAsync(Guid orgId, CancellationToken ct = default)
    {
        var byCode = (await db.Set<VehiclePayoutHead>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        foreach (var def in PayoutCatalog.VehiclePayoutHeads)
        {
            if (byCode.TryGetValue(def.Code, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                continue;
            }

            entity = new VehiclePayoutHead { Name = def.Name, Code = def.Code };
            db.Set<VehiclePayoutHead>().Add(entity);
            byCode[entity.Code] = entity;
        }

        return byCode;
    }
}