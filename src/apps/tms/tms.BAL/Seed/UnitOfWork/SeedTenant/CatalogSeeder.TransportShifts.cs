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
        var byCode = (await db.Set<TransportShift>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        foreach (var def in TransportShiftCatalog.Shifts)
        {
            if (byCode.TryGetValue(def.Code, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                entity.StartFrom = def.StartFrom;
                entity.EndTime = def.EndTime;
                continue;
            }

            entity = new TransportShift
            {
                OrgUnitId = orgId,
                Name = def.Name,
                Code = def.Code,
                StartFrom = def.StartFrom,
                EndTime = def.EndTime
            };
            db.Set<TransportShift>().Add(entity);
            byCode[entity.Code] = entity;
        }

        return byCode;
    }
}