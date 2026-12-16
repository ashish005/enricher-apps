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
/// Payment confirmation + voucher sync (Phases 6c/6e): executes pending
/// Online/EnricherAiPay rental payments in enricher-ai-extension, polls confirmation,
/// applies settlement side-effects (recharge extension, damage recompute), posts a
/// voucher for every Success payment exactly once, and confirms dispatched payouts.
/// Cash payments skip execution and only receive voucher sync.
/// </summary>
public sealed class PaymentSyncWorker(
    IServiceScopeFactory scopeFactory, ILogger<PaymentSyncWorker> logger, IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(PaymentSyncWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__PaymentSyncMinutes", 5));
    protected override int BatchSize => configuration.GetValue("Worker__PaymentSyncBatchSize", 50);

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
                await services.GetRequiredService<IPaymentService>().SyncBranchAsync(new SeedReq { OrgId = branch.OrgUnitId, OrgBranchId = branch.Id }, ct);
                await services.GetRequiredService<IPayoutService>().SyncBranchAsync(branch, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "PaymentSyncWorker failed for branch {BranchId}", branch.Id);
            }
        }
    }
}