using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, LicenseType>> SeedLicenseTypesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default)
    {
        var catalog = CountryCatalog.GetByCode(countryCode);
        var byKey = (await db.Set<LicenseType>()
            .Where(x => x.OrgUnitId == orgId && x.CountryId == countryId)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Name}|{x.CountryId}", StringComparer.OrdinalIgnoreCase);

        foreach (var def in catalog.LicenseTypes)
        {
            var key = $"{def.Name}|{countryId}";
            if (byKey.TryGetValue(key, out var entity))
            {
                entity.Name = def.Name;
                continue;
            }

            entity = new LicenseType { OrgUnitId = orgId, CountryId = countryId, Name = def.Name };
            db.Set<LicenseType>().Add(entity);
            byKey[key] = entity;
        }

        return byKey;
    }
}