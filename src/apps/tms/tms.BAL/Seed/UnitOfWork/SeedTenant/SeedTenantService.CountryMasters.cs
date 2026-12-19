using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class SeedTenantService
{
    public async Task SeedCountryMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        await catalogSeeder.SeedLicenseTypesAsync(request, ct);
        await catalogSeeder.SeedDocumentTypesAsync(request, ct);
        await catalogSeeder.SeedVehicleCertificateTypesAsync(request, ct);
        await catalogSeeder.SeedCertificateInspectionHeadsAsync(request, ct);
        await catalogSeeder.SeedInsuranceCompaniesAsync(request, ct);

        logger.LogDebug("Tier C country masters seeded for org {OrgId}, country {CountryCode}", request.OrgId, request.CountryCode);
    }
}