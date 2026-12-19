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

public interface ITenantSeedService
{
    /// <summary>
    /// Idempotent per-branch seed: EV global masters + the branch country's Tier C set
    /// (+ demo data when Seed__DemoEnabled). Stamps OrgBranch.SeedAppliedAt/SeedStatus.
    /// Runs under system-for-tenant context; every query is explicitly org-scoped.
    /// </summary>
    Task SeedBranchAsync(SeedReq req, CancellationToken ct = default);
}

/// <summary>
/// Automatic tenant onboarding seed (automation-first). Delegates to ISeedTenantService
/// which follows the catalog-based pattern from enricher-ai-extension's UnitOfWork/Seeder.
/// </summary>
public sealed class TenantSeedService(
    IAppDbContext db,
    IConfiguration configuration,
    ISeedTenantService seedTenantService,
    ITimeZoneService clock,
    ILogger<TenantSeedService> logger) : ITenantSeedService
{
    public async Task SeedBranchAsync(SeedReq req, CancellationToken ct = default)
    {
        if (!configuration.GetValue("Seed__Enabled", true))
        {
            logger.LogDebug("Seeding disabled by configuration (Seed__Enabled=false)");
            return;
        }

        var branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(b => b.Id == req.OrgBranchId, ct);
        if (branch is null)
        {
            logger.LogWarning("Seed skipped: branch {BranchId} not found", req.OrgBranchId);
            return;
        }

        try
        {
            branch.MarkSeedPending(clock.UtcNow);
            await db.SaveChangesAsync(ct);

            var request = new SeedTenantReq
            {
                OrgId = req.OrgId,
                OrgBranchId = req.OrgBranchId,
                //CountryId = countryId,
                CountryCode = "IN",
                CurrencyCode = "INR",
                TimeZoneId = "Asia/Kolkata",
                EnableDemo = req.ApplyDemoSeed,
            };

            await seedTenantService.SeedTenantAsync(request, ct);

            branch.MarkSeeded(clock.UtcNow);
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Seeded branch {BranchId} (country {CountryCode})", branch.Id, request.CountryCode);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Seed failed for branch {BranchId}; will retry next cycle", branch.Id);
            branch.MarkSeedFailed(clock.UtcNow, TimeSpan.FromMinutes(2));
            await db.SaveChangesAsync(ct);
            throw;
        }
    }
}