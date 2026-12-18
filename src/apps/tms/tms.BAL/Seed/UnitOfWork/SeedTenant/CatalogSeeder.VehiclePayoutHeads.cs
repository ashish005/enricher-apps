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
        var byName = (await db.Set<VehiclePayoutHead>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var def in PayoutCatalog.VehiclePayoutHeads)
        {
            if (byName.TryGetValue(def.Name, out var entity))
            {
                entity.Name = def.Name;
                continue;
            }

            entity = new VehiclePayoutHead { OrgUnitId = orgId, Name = def.Name };
            db.Set<VehiclePayoutHead>().Add(entity);
            byName[entity.Name] = entity;
        }

        return byName;
    }
}