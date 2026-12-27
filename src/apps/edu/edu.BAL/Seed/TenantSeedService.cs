using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Services;

namespace Edu.BAL.Services;

/// <summary>
/// Automatic tenant onboarding seed (automation-first). Delegates to ISeedTenantService
/// which follows the catalog-based pattern from enricher-ai-extension's UnitOfWork/Seeder.
/// </summary>
public sealed partial class SeedTenantService(IAppDbContext db, ILogger<SeedTenantService> logger) : ISeedTenantService
{
    public async Task SeedTenantAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        // Country-scoped catalogs key off a real ISO code; branches may carry a
        // blank CountryCode, so normalize once here for all seed stages.
        Edu.BAL.Seed.Catalogs.EduMasterCatalog.ValidateCatalog();

        await SeedGlobalMastersAsync(request, ct);
        await SeedCountryMastersAsync(request, ct);

        if (request.EnableDemo)
        {
            await SeedDemoAsync(request, ct);
        }

        logger.LogInformation("Edu tenant seed completed for org {OrgId} branch {OrgBranchId} (country {CountryCode})", request.OrgId, request.OrgBranchId, request.CountryCode);
    }
}
