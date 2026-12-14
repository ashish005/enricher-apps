using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TMS.DomainEntities;
using Tms.BAL.Services;
using Shared.Core.Entities;
namespace Tms.Worker.Workers;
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
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(60);
    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
        => await services.GetRequiredService<IPayoutService>().CalculateForBranchAsync(branch, ct);
}