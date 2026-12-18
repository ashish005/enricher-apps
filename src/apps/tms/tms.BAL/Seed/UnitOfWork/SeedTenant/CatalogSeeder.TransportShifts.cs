using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, TransportShift>> SeedTransportShiftsAsync(Guid orgId, CancellationToken ct = default)
    {
        var byName = (await db.Set<TransportShift>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var def in TransportShiftCatalog.Shifts)
        {
            if (byName.TryGetValue(def.Name, out var entity))
            {
                entity.StartFrom = def.StartFrom;
                entity.EndTime = def.EndTime;
                continue;
            }

            entity = new TransportShift
            {
                OrgUnitId = orgId,
                Name = def.Name,
                StartFrom = def.StartFrom,
                EndTime = def.EndTime
            };
            db.Set<TransportShift>().Add(entity);
            byName[entity.Name] = entity;
        }

        return byName;
    }
}