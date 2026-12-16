using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Core.Enums;
using Shared.Infra;
using Shared.Infra.Services;
using Shared.Worker;
using TMS.DomainEntities;
using Tms.BAL.Services;
using Tms.Infra.Persistence;

namespace Tms.Worker.Workers;

/// <summary>
/// Payout calculation (Phase 6d.3): on each plan's payout day (branch-zone calendar)
/// computes driver/vehicle payouts from trip sheets, bookings and settled rental
/// revenue, then dispatches execution to enricher-ai-extension. Runs hourly; the
/// payout-day guard + existence checks make it idempotent.
/// </summary>
public sealed class PayoutWorker(
    IServiceScopeFactory scopeFactory, ILogger<PayoutWorker> logger, IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(PayoutWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__PayoutMinutes", 60));
    protected override int BatchSize => configuration.GetValue("Worker__PayoutBatchSize", 50);

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var tenant = services.GetRequiredService<ITenantContext>();
        var timeService = services.GetRequiredService<ITimeZoneService>();
        
        var branches = await db.OrgBranches
            .Where(b => !b.IsDeleted && b.SeedStatusEnum == BranchSeedStatus.Seeded)
            .ToListAsync<OrgBranch>(ct);
            
        foreach (var branch in branches)
        {
            tenant.Clear();
            tenant.SetSystemForTenantContext(branch.OrgUnitId, branch.Id, RoboUser.UserId);
            tenant.SetLocationContext(branch.CountryId, branch.TimeZoneId);
            
            try
            {
                await services.GetRequiredService<IPayoutService>().CalculateForBranchAsync(branch, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "PayoutWorker failed for branch {BranchId}", branch.Id);
            }
        }
    }
}