using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.SeedRequest;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class SeedTenantService
{
    public async Task SeedCountryMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        await catalogSeeder.SeedLicenseTypesAsync(request.OrgId, request.CountryId, request.CountryCode, ct);
        await catalogSeeder.SeedDocumentTypesAsync(request.OrgId, request.CountryCode, ct);
        await catalogSeeder.SeedVehicleCertificateTypesAsync(request.OrgId, request.CountryId, request.CountryCode, ct);
        await catalogSeeder.SeedCertificateInspectionHeadsAsync(request.OrgId, request.CountryId, request.CountryCode, ct);
        await catalogSeeder.SeedInsuranceCompaniesAsync(request.OrgId, request.CountryId, request.CountryCode, ct);

        logger.LogDebug("Tier C country masters seeded for org {OrgId}, country {CountryCode}", request.OrgId, request.CountryCode);
    }
}