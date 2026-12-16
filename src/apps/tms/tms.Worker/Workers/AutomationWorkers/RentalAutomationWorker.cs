using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TMS.DomainEntities;
using Tms.BAL.Services;
using Shared.Core.Entities;
namespace Tms.Worker.Workers;

/// <summary>
/// Rental automation (Phase 6e): overdue flagging, daily late-fee accrual (capped),
/// rolling/upfront lease installment generation, damage settlement recomputation and
/// completion deposit refunds. All generated rows are idempotency-keyed.
/// </summary>
public sealed class RentalAutomationWorker(
    IServiceScopeFactory scopeFactory, ILogger<RentalAutomationWorker> logger, IConfiguration configuration)
    : TenantBranchWorkerBase(scopeFactory, logger, configuration)
{
    protected override string WorkerName => nameof(RentalAutomationWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__RentalAutomationMinutes", 60));
    protected override int BatchSize => configuration.GetValue("Worker__RentalAutomationBatchSize", 50);

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
        => await services.GetRequiredService<IRentalAutomationService>().RunBranchAsync(branch, ct);
}