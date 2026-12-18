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
        var byName = (await db.Set<RideServiceProvider>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var def in DemoCatalog.RideServiceProviders)
        {
            if (byName.TryGetValue(def.Name, out var entity))
            {
                entity.Name = def.Name;
                continue;
            }

            entity = new RideServiceProvider { OrgUnitId = orgId, Name = def.Name };
            db.Set<RideServiceProvider>().Add(entity);
            byName[entity.Name] = entity;
        }

        return byName;
    }
}