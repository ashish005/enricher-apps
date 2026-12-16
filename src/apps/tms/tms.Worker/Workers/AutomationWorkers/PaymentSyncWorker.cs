using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TMS.DomainEntities;
using Tms.BAL.Services;
using Shared.Core.Entities;
namespace Tms.Worker.Workers;

/// <summary>
/// Payment confirmation + voucher sync (Phases 6c/6e): executes pending
/// Online/EnricherAiPay rental payments in enricher-ai-extension, polls confirmation,
/// applies settlement side-effects (recharge extension, damage recompute), posts a
/// voucher for every Success payment exactly once, and confirms dispatched payouts.
/// Cash payments skip execution and only receive voucher sync.
/// </summary>
public sealed class PaymentSyncWorker(
    IServiceScopeFactory scopeFactory, ILogger<PaymentSyncWorker> logger, IConfiguration configuration)
    : TenantBranchWorkerBase(scopeFactory, logger, configuration)
{
    protected override string WorkerName => nameof(PaymentSyncWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__PaymentSyncMinutes", 5));
    protected override int BatchSize => configuration.GetValue("Worker__PaymentSyncBatchSize", 50);

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
    {
        await services.GetRequiredService<IPaymentService>().SyncBranchAsync(new SeedReq { OrgId = branch.OrgUnitId, OrgBranchId = branch.Id }, ct);
        await services.GetRequiredService<IPayoutService>().SyncBranchAsync(branch, ct);
    }
}