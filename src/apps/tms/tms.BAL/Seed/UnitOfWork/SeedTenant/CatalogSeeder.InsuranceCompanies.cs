using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;
using Shared.Core;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, InsuranceCompany>> SeedInsuranceCompaniesAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        Guid orgId = request.OrgId;
        //int countryId = request.CountryId;
        string countryCode = request.CountryCode;
        var catalog = CountryCatalog.GetByCode(countryCode);
        var byKey = (await db.Set<InsuranceCompany>()
            .Where(x => x.OrgUnitId == orgId && x.Code != null)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Code}", StringComparer.OrdinalIgnoreCase);

        foreach (var def in catalog.Insurers)
        {
            var key = $"{def.Code}";
            if (byKey.TryGetValue(key, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                continue;
            }

            entity = new InsuranceCompany { Name = def.Name, Code = def.Code };
            db.Set<InsuranceCompany>().Add(entity);
            byKey[key] = entity;
        }

        return byKey;
    }
}