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
/// Inspection schedule sweep (Phase 6d.1): generates missing Pending schedules for
/// active vehicles × fuel-applicable recurring heads (certificate-anchored dues) and
/// notifies managers of newly-due/overdue inspections. Completions (API) queue the
/// next recurrence; this worker only fills gaps.
/// </summary>
public sealed class InspectionSweepWorker(
    IServiceScopeFactory scopeFactory, ILogger<InspectionSweepWorker> logger, IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(InspectionSweepWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__InspectionSweepMinutes", 60));
    protected override int BatchSize => configuration.GetValue("Worker__InspectionSweepBatchSize", 50);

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
                await services.GetRequiredService<IInspectionService>().SweepAsync(branch, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "InspectionSweepWorker failed for branch {BranchId}", branch.Id);
            }
        }
    }
}