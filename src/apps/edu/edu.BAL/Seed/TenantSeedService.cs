using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Services;

namespace Edu.BAL.Services;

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
    ILogger<SeedTenantService> logger) : ISeedTenantService
{
    public async Task SeedTenantAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        var orgId = request.OrgId;
        var orgBranchId = request.OrgBranchId;

        int countryId = await ResolveBranchCountryIdAsync(orgBranchId, ct);

        await SeedGlobalMastersAsync(request, ct);
        await SeedCountryMastersAsync(request, countryId, ct);

        if (request.EnableDemo)
        {
            await SeedDemoAsync(request, countryId, ct);
        }

        logger.LogInformation(
            "Edu tenant seed completed for org {OrgId} branch {OrgBranchId} (country {CountryId})",
            orgId, orgBranchId, countryId);
    }

    private async Task<int> ResolveBranchCountryIdAsync(Guid orgBranchId, CancellationToken ct)
    {
        var branch = await db.Set<OrgBranch>()
            .FirstOrDefaultAsync(b => b.Id == orgBranchId, ct);

        if (branch is null)
        {
            return 1; // launch country fallback
        }

        return branch.CountryId;
    }
}
