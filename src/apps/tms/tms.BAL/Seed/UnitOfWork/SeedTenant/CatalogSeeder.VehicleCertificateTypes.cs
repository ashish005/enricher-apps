using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, VehicleCertificateType>> SeedVehicleCertificateTypesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default)
    {
        var catalog = CountryCatalog.GetByCode(countryCode);
        var byKey = (await db.Set<VehicleCertificateType>()
            .Where(x => x.OrgUnitId == orgId && x.CountryId == countryId)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Code}|{x.CountryId}", StringComparer.OrdinalIgnoreCase);

        foreach (var def in catalog.Certificates)
        {
            var key = $"{def.Code}|{countryId}";
            if (byKey.TryGetValue(key, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.CertName;
                entity.AuthorityName = def.Authority;
                entity.IsDocumentRequired = def.IsDocumentRequired;
                continue;
            }

            entity = new VehicleCertificateType
            {
                OrgUnitId = orgId,
                CountryId = countryId,
                Name = def.CertName,
                Code = def.Code,
                AuthorityName = def.Authority,
                IsDocumentRequired = def.IsDocumentRequired
            };
            db.Set<VehicleCertificateType>().Add(entity);
            byKey[key] = entity;
        }

        return byKey;
    }
}