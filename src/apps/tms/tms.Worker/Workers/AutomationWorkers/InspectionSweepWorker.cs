using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TMS.DomainEntities;
using Tms.BAL.Services;
using Shared.Core.Entities;
namespace Tms.Worker.Workers;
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
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(60);

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
        => await services.GetRequiredService<IInspectionService>().SweepAsync(branch, ct);
}