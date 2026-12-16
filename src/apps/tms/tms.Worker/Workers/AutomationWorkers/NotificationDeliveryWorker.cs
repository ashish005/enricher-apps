using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TMS.DomainEntities;
using Tms.BAL.Services;
using Shared.Core.Entities;
namespace Tms.Worker.Workers;

/// <summary>
/// Notification delivery dispatch (Phase 6d): in-app rows deliver immediately;
/// external channels retry up to Notification__MaxAttempts then terminate Failed.
/// </summary>
public sealed class NotificationDeliveryWorker(
    IServiceScopeFactory scopeFactory, ILogger<NotificationDeliveryWorker> logger, IConfiguration configuration)
    : TenantBranchWorkerBase(scopeFactory, logger, configuration)
{
    protected override string WorkerName => nameof(NotificationDeliveryWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__NotificationDeliveryMinutes", 5));
    protected override int BatchSize => configuration.GetValue("Worker__NotificationDeliveryBatchSize", 50);

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
        => await services.GetRequiredService<INotificationDeliveryService>().ProcessBranchAsync(branch, ct);
}