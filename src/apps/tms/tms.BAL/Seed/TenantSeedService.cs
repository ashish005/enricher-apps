using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using TMS.BAL.Seed.UnitOfWork.SeedTenant;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;
using Shared.Infra.Services;

namespace TMS.BAL.Services;

public interface ISeedTenantService
{
    /// <summary>
    /// Idempotent per-branch seed: EV global masters + the branch country's Tier C set
    /// (+ demo data when Seed__DemoEnabled). Stamps OrgBranch.SeedAppliedAt/SeedStatus.
    /// Runs under system-for-tenant context; every query is explicitly org-scoped.
    /// </summary>
    Task SeedTenantAsync(SeedTenantReq request, CancellationToken cancellationToken = default);
}

/// <summary>
/// Automatic tenant onboarding seed (automation-first). Delegates to ISeedTenantService
/// which follows the catalog-based pattern from enricher-ai-extension's UnitOfWork/Seeder.
/// </summary>
public sealed partial class SeedTenantService(
    IAppDbContext db,
    ICatalogSeeder catalogSeeder,
    ITimeZoneService clock,
    ILogger<SeedTenantService> logger,
    IConfiguration configuration) : ISeedTenantService
{
    public async Task SeedTenantAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        // Tier G: Global masters (once per org)
        await SeedGlobalMastersAsync(request, ct);

        // Tier C: Country-specific masters (once per org+country)
        await SeedCountryMastersAsync(request, ct);

        // Tier O: Demo data (env-gated)
        await SeedDemoMastersAsync(request, ct);

        // Tier O-Demo: Realistic demo rows for the Employee / Customer / Rider portals.
        await SeedDemoDataAsync(request, ct);
    }
}