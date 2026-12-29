using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Services;

namespace HMS.BAL.Services;

/// <summary>
/// Automatic tenant onboarding seed (automation-first). Delegates to ISeedTenantService
/// which follows the catalog-based pattern from enricher-ai-extension's UnitOfWork/Seeder.
/// </summary>
public sealed partial class SeedTenantService(
    IAppDbContext db,
    //ICatalogSeeder catalogSeeder,
    ITimeZoneService clock,
    ILogger<SeedTenantService> logger,
    IConfiguration configuration) : ISeedTenantService
{
    public async Task SeedTenantAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        // Tier G: Global masters (once per org)
        // await SeedGlobalMastersAsync(request, ct);

        // // Tier C: Country-specific masters (once per org+country)
        // await SeedCountryMastersAsync(request, ct);

        // // Tier O: Demo data (env-gated)
        // await SeedDemoMastersAsync(request, ct);
    }
}