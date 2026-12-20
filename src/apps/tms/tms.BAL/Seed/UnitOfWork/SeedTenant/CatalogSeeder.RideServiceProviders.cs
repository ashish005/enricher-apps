using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenantDemo.Demo;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, RideServiceProvider>> SeedRideServiceProvidersAsync(Guid orgId, CancellationToken ct = default)
    {
        var byCode = (await db.Set<RideServiceProvider>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        foreach (var def in DemoCatalog.RideServiceProviders)
        {
            if (byCode.TryGetValue(def.Code, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                continue;
            }

            entity = new RideServiceProvider { Name = def.Name, Code = def.Code };
            db.Set<RideServiceProvider>().Add(entity);
            byCode[entity.Code] = entity;
        }

        return byCode;
    }
}