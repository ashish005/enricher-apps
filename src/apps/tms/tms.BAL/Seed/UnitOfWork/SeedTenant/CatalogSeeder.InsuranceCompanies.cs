using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, InsuranceCompany>> SeedInsuranceCompaniesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default)
    {
        var catalog = CountryCatalog.GetByCode(countryCode);
        var byKey = (await db.Set<InsuranceCompany>()
            .Where(x => x.OrgUnitId == orgId && x.CountryId == countryId)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Code}|{x.CountryId}", StringComparer.OrdinalIgnoreCase);

        foreach (var def in catalog.Insurers)
        {
            var key = $"{def.Code}|{countryId}";
            if (byKey.TryGetValue(key, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                continue;
            }

            entity = new InsuranceCompany { OrgUnitId = orgId, CountryId = countryId, Name = def.Name, Code = def.Code };
            db.Set<InsuranceCompany>().Add(entity);
            byKey[key] = entity;
        }

        return byKey;
    }
}