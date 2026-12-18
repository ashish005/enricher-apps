using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;
using TMS.DomainEntities;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, VehicleInspectionHead>> SeedCertificateInspectionHeadsAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default)
    {
        var catalog = CountryCatalog.GetByCode(countryCode);
        var certTypeDict = (await db.Set<VehicleCertificateType>()
            .Where(x => x.OrgUnitId == orgId && x.CountryId == countryId)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Name}|{x.CountryId}", StringComparer.OrdinalIgnoreCase);

        var byKey = (await db.Set<VehicleInspectionHead>()
            .Where(x => x.OrgUnitId == orgId && x.CertificateRequired)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Name}|{x.CertificateTypeId}", StringComparer.OrdinalIgnoreCase);

        foreach (var def in catalog.Certificates)
        {
            if (!certTypeDict.TryGetValue($"{def.CertName}|{countryId}", out var certType))
            {
                logger.LogWarning("Certificate type {CertName} not found for head {HeadName}", def.CertName, def.HeadName);
                continue;
            }

            var key = $"{def.HeadName}|{certType.Id}";
            if (byKey.TryGetValue(key, out var entity))
            {
                entity.RecurringMonths = def.Months;
                entity.CertificateTypeId = certType.Id;
                continue;
            }

            entity = new VehicleInspectionHead
            {
                OrgUnitId = orgId,
                Name = def.HeadName,
                CertificateRequired = true,
                RecurringMonths = def.Months,
                CertificateTypeId = certType.Id
            };
            db.Set<VehicleInspectionHead>().Add(entity);
            byKey[key] = entity;
        }

        return byKey;
    }
}