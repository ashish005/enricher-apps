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
/// Notification delivery dispatch (Phase 6d): in-app rows deliver immediately;
/// external channels retry up to Notification__MaxAttempts then terminate Failed.
/// </summary>
public sealed class NotificationDeliveryWorker(
    IServiceScopeFactory scopeFactory, ILogger<NotificationDeliveryWorker> logger, IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(NotificationDeliveryWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__NotificationDeliveryMinutes", 5));
    protected override int BatchSize => configuration.GetValue("Worker__NotificationDeliveryBatchSize", 50);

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
                await services.GetRequiredService<INotificationDeliveryService>().ProcessBranchAsync(branch, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "NotificationDeliveryWorker failed for branch {BranchId}", branch.Id);
            }
        }
    }
}