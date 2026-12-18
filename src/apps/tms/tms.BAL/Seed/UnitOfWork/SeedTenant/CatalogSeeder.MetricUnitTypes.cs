using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, MetricUnitType>> SeedMetricUnitTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        var byName = (await db.Set<MetricUnitType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var def in MetricUnitCatalog.Units)
        {
            if (byName.TryGetValue(def.Name, out var entity))
            {
                entity.SortName = def.SortName;
                continue;
            }

            entity = new MetricUnitType { OrgUnitId = orgId, Name = def.Name, SortName = def.SortName };
            db.Set<MetricUnitType>().Add(entity);
            byName[entity.Name] = entity;
        }

        return byName;
    }
}