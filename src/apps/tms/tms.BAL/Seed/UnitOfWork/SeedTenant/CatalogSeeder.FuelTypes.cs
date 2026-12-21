using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, FuelType>> SeedFuelTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        var query = db.Set<FuelType>().Where(x => x.OrgUnitId == orgId && x.Code != null);

        var rows = await query.ToListAsync(ct);
        var byCode = rows.ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        foreach (var def in FuelCatalog.Fuels)
        {
            if (byCode.TryGetValue(def.Code, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                continue;
            }

            entity = new FuelType { Name = def.Name, Code = def.Code };
            db.Set<FuelType>().Add(entity);
            byCode[entity.Code] = entity;
        }

        return byCode;
    }
}