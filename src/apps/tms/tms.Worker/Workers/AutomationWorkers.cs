using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TMS.DomainEntities;
using Tms.BAL.Services;

namespace Tms.Worker.Workers;

/// <summary>
/// Account provisioning sync (Phase 6c): provisions staff-captured driver/contractor
/// (and subject-less rider) accounts into enricher-ai-extension, stamping ExternalSubject.
/// </summary>
public sealed class AccountSyncWorker(
    IServiceScopeFactory scopeFactory, ILogger<AccountSyncWorker> logger, IConfiguration configuration)
    : TenantBranchWorkerBase(scopeFactory, logger)
{
    protected override TimeSpan PollInterval =>
        TimeSpan.FromMinutes(configuration.GetValue("Worker__AccountSyncMinutes", 15));

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
        => await services.GetRequiredService<IAccountSyncService>().SyncBranchAsync(branch, ct);
}

/// <summary>
/// Inspection schedule sweep (Phase 6d.1): generates missing Pending schedules for
/// active vehicles × fuel-applicable recurring heads (certificate-anchored dues) and
/// notifies managers of newly-due/overdue inspections. Completions (API) queue the
/// next recurrence; this worker only fills gaps.
/// </summary>
public sealed class InspectionSweepWorker(
    IServiceScopeFactory scopeFactory, ILogger<InspectionSweepWorker> logger, IConfiguration configuration)
    : TenantBranchWorkerBase(scopeFactory, logger)
{
    protected override TimeSpan PollInterval =>
        TimeSpan.FromMinutes(configuration.GetValue("Worker__InspectionMinutes", 60));

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
        => await services.GetRequiredService<IInspectionService>().SweepAsync(branch, ct);
}

/// <summary>
/// Payout calculation (Phase 6d.3): on each plan's payout day (branch-zone calendar)
/// computes driver/vehicle payouts from trip sheets, bookings and settled rental
/// revenue, then dispatches execution to enricher-ai-extension. Runs hourly; the
/// payout-day guard + existence checks make it idempotent.
/// </summary>
public sealed class PayoutWorker(
    IServiceScopeFactory scopeFactory, ILogger<PayoutWorker> logger, IConfiguration configuration)
    : TenantBranchWorkerBase(scopeFactory, logger)
{
    protected override TimeSpan PollInterval =>
        TimeSpan.FromMinutes(configuration.GetValue("Worker__PayoutMinutes", 60));

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
        => await services.GetRequiredService<IPayoutService>().CalculateForBranchAsync(branch, ct);
}

/// <summary>
/// Payment confirmation + voucher sync (Phases 6c/6e): executes pending
/// Online/EnricherAiPay rental payments in enricher-ai-extension, polls confirmation,
/// applies settlement side-effects (recharge extension, damage recompute), posts a
/// voucher for every Success payment exactly once, and confirms dispatched payouts.
/// Cash payments skip execution and only receive voucher sync.
/// </summary>
public sealed class PaymentSyncWorker(
    IServiceScopeFactory scopeFactory, ILogger<PaymentSyncWorker> logger, IConfiguration configuration)
    : TenantBranchWorkerBase(scopeFactory, logger)
{
    protected override TimeSpan PollInterval =>
        TimeSpan.FromMinutes(configuration.GetValue("Worker__PaymentSyncMinutes", 5));

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
    {
        await services.GetRequiredService<IPaymentService>().SyncBranchAsync(branch, ct);
        await services.GetRequiredService<IPayoutService>().SyncBranchAsync(branch, ct);
    }
}

/// <summary>
/// Rental automation (Phase 6e): overdue flagging, daily late-fee accrual (capped),
/// rolling/upfront lease installment generation, damage settlement recomputation and
/// completion deposit refunds. All generated rows are idempotency-keyed.
/// </summary>
public sealed class RentalAutomationWorker(
    IServiceScopeFactory scopeFactory, ILogger<RentalAutomationWorker> logger, IConfiguration configuration)
    : TenantBranchWorkerBase(scopeFactory, logger)
{
    protected override TimeSpan PollInterval =>
        TimeSpan.FromMinutes(configuration.GetValue("Worker__RentalAutomationMinutes", 60));

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
        => await services.GetRequiredService<IRentalAutomationService>().RunBranchAsync(branch, ct);
}

/// <summary>
/// Notification delivery dispatch (Phase 6d): in-app rows deliver immediately;
/// external channels retry up to Notification__MaxAttempts then terminate Failed.
/// </summary>
public sealed class NotificationDeliveryWorker(
    IServiceScopeFactory scopeFactory, ILogger<NotificationDeliveryWorker> logger, IConfiguration configuration)
    : TenantBranchWorkerBase(scopeFactory, logger)
{
    protected override TimeSpan PollInterval =>
        TimeSpan.FromMinutes(configuration.GetValue("Worker__NotificationMinutes", 5));

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
        => await services.GetRequiredService<INotificationDeliveryService>().ProcessBranchAsync(branch, ct);
}
