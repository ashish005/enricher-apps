using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, RideBookingType>> SeedRideBookingTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        var byCode = (await db.Set<RideBookingType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        foreach (var def in RideBookingCatalog.Types)
        {
            if (byCode.TryGetValue(def.Code, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                continue;
            }

            entity = new RideBookingType { OrgUnitId = orgId, Name = def.Name, Code = def.Code };
            db.Set<RideBookingType>().Add(entity);
            byCode[entity.Code] = entity;
        }

        return byCode;
    }
}