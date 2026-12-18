using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, VehicleInspectionHead>> SeedInspectionHeadsAsync(Guid orgId, CancellationToken ct = default)
    {
        var byKey = (await db.Set<VehicleInspectionHead>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Name}|{x.CertificateRequired}", StringComparer.OrdinalIgnoreCase);

        foreach (var def in InspectionCatalog.Heads.Where(h => !h.CertificateRequired))
        {
            var key = $"{def.Name}|False";
            if (byKey.TryGetValue(key, out var entity))
            {
                entity.RecurringMonths = def.RecurringMonths;
                continue;
            }

            entity = new VehicleInspectionHead
            {
                OrgUnitId = orgId,
                Name = def.Name,
                CertificateRequired = false,
                RecurringMonths = def.RecurringMonths
            };
            db.Set<VehicleInspectionHead>().Add(entity);
            byKey[key] = entity;
        }

        return byKey;
    }
}