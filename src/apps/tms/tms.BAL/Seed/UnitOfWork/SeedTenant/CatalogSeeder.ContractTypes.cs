using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, ContractType>> SeedContractTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        var byName = (await db.Set<ContractType>()
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct))
            .ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var def in ContractCatalog.Types)
        {
            if (byName.TryGetValue(def.Name, out var entity))
            {
                entity.Name = def.Name;
                continue;
            }

            entity = new ContractType { OrgUnitId = orgId, Name = def.Name };
            db.Set<ContractType>().Add(entity);
            byName[entity.Name] = entity;
        }

        return byName;
    }
}