using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Shared.Core;

namespace TMS.BAL.Services;

public sealed partial class SeedTenantService
{
    public async Task SeedCountryMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        await catalogSeeder.SeedLicenseTypesAsync(request, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedDocumentTypesAsync(request, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedVehicleCertificateTypesAsync(request, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedCertificateInspectionHeadsAsync(request, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedInsuranceCompaniesAsync(request, ct);
        await db.SaveChangesAsync(ct);

        logger.LogDebug("Tier C country masters seeded for org {OrgId}, country {CountryCode}", request.OrgId, request.CountryCode);
    }
}