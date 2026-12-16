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
/// Rental automation (Phase 6e): overdue flagging, daily late-fee accrual (capped),
/// rolling/upfront lease installment generation, damage settlement recomputation and
/// completion deposit refunds. All generated rows are idempotency-keyed.
/// </summary>
public sealed class RentalAutomationWorker(
    IServiceScopeFactory scopeFactory, ILogger<RentalAutomationWorker> logger, IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(RentalAutomationWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__RentalAutomationMinutes", 60));
    protected override int BatchSize => configuration.GetValue("Worker__RentalAutomationBatchSize", 50);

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
                await services.GetRequiredService<IRentalAutomationService>().RunBranchAsync(branch, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "RentalAutomationWorker failed for branch {BranchId}", branch.Id);
            }
        }
    }
}