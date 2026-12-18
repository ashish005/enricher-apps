using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using TMS.BAL.Seed.UnitOfWork.SeedTenant;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.SeedRequest;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;
using TMS.Infra.Persistence;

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
    AppDbContext db,
    IConfiguration configuration,
    ISeedTenantService seedTenantService,
    ILogger<TenantSeedService> logger) : ITenantSeedService
{
    public async Task SeedBranchAsync(SeedReq req, CancellationToken ct = default)
    {
        if (!configuration.GetValue("Seed__Enabled", true))
        {
            logger.LogDebug("Seeding disabled by configuration (Seed__Enabled=false)");
            return;
        }

        var branch = await db.OrgBranches.FirstOrDefaultAsync(b => b.Id == req.OrgBranchId, ct);
        if (branch is null)
        {
            logger.LogWarning("Seed skipped: branch {BranchId} not found", req.OrgBranchId);
            return;
        }

        try
        {
            var countryId = branch.CountryId;
            var countryCode = GetCountryCode(countryId);
            var currencyCode = GetCurrencyCode(countryId);
            var timeZoneId = GetTimeZoneId(countryId);

            var request = new SeedTenantReq
            {
                OrgId = req.OrgId,
                OrgBranchId = req.OrgBranchId,
                CountryId = countryId,
                CountryCode = countryCode,
                CurrencyCode = currencyCode,
                TimeZoneId = timeZoneId,
                EnableDemo = configuration.GetValue("Seed__DemoEnabled", false),
            };

            await seedTenantService.SeedTenantAsync(request, ct);

            branch.SeedApplied = true;
            branch.SeedAppliedAt = DateTimeOffset.UtcNow;
            branch.Status = "Seeded";
            branch.SeedStatusEnum = Shared.Core.SeedStatus.Seeded;
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Seeded branch {BranchId} (country {CountryCode})", branch.Id, countryCode);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Seed failed for branch {BranchId}; will retry next cycle", branch.Id);
            branch.Status = "SeedFailed";
            branch.SeedStatusEnum = Shared.Core.SeedStatus.SeedFailed;
            await db.SaveChangesAsync(ct);
            throw;
        }
    }

    private static string GetCountryCode(int countryId) => countryId switch
    {
        1 => "IN",
        2 => "US",
        3 => "GB",
        4 => "DE",
        5 => "FR",
        _ => "IN",
    };

    private static string GetCurrencyCode(int countryId) => countryId switch
    {
        1 => "INR",
        2 => "USD",
        3 => "GBP",
        4 => "EUR",
        5 => "EUR",
        _ => "INR",
    };

    private static string GetTimeZoneId(int countryId) => countryId switch
    {
        1 => "Asia/Kolkata",
        2 => "America/New_York",
        3 => "Europe/London",
        4 => "Europe/Berlin",
        5 => "Europe/Paris",
        _ => "Asia/Kolkata",
    };
}