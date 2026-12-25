using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Services;
using Shared.Worker;
using TMS.DomainEntities;
using TMS.BAL.Services;
using TMS.Infra.Persistence;

namespace TMS.Worker.Workers;

/// <summary>
/// Cross-domain reconciliation worker. Per branch, under a distributed lock, it runs
/// the idempotent sync passes so every domain converges to the same state: accounts,
/// payments/vouchers, payout dispatch/confirmation, inspection schedules + vehicle
/// status, rental automation, and notification delivery.
///
/// This complements the dedicated workers (calculation, seeding, heavy jobs) rather
/// than replacing them; every step is idempotent and keyed, so concurrent runs are safe.
/// </summary>
public sealed class SyncWorker(IServiceScopeFactory scopeFactory, ILogger<SyncWorker> logger, IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(SyncWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__SyncMinutes", 5));
    protected override int BatchSize => configuration.GetValue("Worker__SyncBatchSize", 50);

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var tenant = services.GetRequiredService<ITenantContext>();
        var lockService = services.GetRequiredService<IDistributedLockService>();

        var branches = await db.OrgBranches
            .Where(b => !b.IsDeleted && b.SeedStatusEnum == SeedStatus.Seeded)
            .Take(BatchSize)
            .ToListAsync<OrgBranch>(ct);

        foreach (var branch in branches)
        {
            var resource = $"sync:{branch.Id}";
            var holder = WorkerName;

            if (!await lockService.TryAcquireAsync(resource, holder, TimeSpan.FromMinutes(4), ct))
            {
                logger.LogInformation("SyncWorker skipping branch {BranchId} — sync lock held by another replica", branch.Id);
                continue;
            }

            try
            {
                tenant.SetSystemBranchContext(branch.OrgUnitId, branch.Id, branch.CountryId, branch.TimeZoneId);
                await SyncBranchAsync(db, services, branch, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "SyncWorker failed for branch {BranchId}", branch.Id);
                db.ChangeTracker.Clear();
            }
            finally
            {
                await lockService.ReleaseAsync(resource, holder, ct);
            }
        }
    }

    private async Task SyncBranchAsync(AppDbContext db, IServiceProvider services, OrgBranch branch, CancellationToken ct)
    {
        var req = new SeedReq { OrgId = branch.OrgUnitId, OrgBranchId = branch.Id, ApplyDemoSeed = branch.ApplyDemoSeed };
        var steps = new (string Name, Func<Task> Run)[]
        {
            ("accounts", () => services.GetRequiredService<IAccountSyncService>().SyncBranchAsync(branch, ct)),
            ("payments", () => services.GetRequiredService<IPaymentService>().SyncBranchAsync(req, ct)),
            ("payouts", () => services.GetRequiredService<IPayoutService>().SyncBranchAsync(branch, ct)),
            ("inspections", () => services.GetRequiredService<IInspectionService>().SweepAsync(branch, ct)),
            ("rentals", () => services.GetRequiredService<IRentalAutomationService>().RunBranchAsync(branch, ct)),
            ("notifications", () => services.GetRequiredService<INotificationDeliveryService>().ProcessBranchAsync(branch, ct)),
        };

        foreach (var (name, run) in steps)
        {
            try
            {
                await run();
                logger.LogDebug("SyncWorker {Step} OK for branch {BranchId}", name, branch.Id);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "SyncWorker {Step} failed for branch {BranchId}", name, branch.Id);
                db.ChangeTracker.Clear();
            }
        }
    }
}