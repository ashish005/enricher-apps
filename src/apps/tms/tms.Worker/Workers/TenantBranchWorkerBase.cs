using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Infra;
using Shared.Worker;
using TMS.DomainEntities;
using Tms.Infra.Persistence;
using Shared.Core.Entities;

namespace Tms.Worker.Workers;

/// <summary>
/// Base for branch-scoped polling jobs (DRY): enumerates active OrgBranch refs under
/// system context, then runs the job per branch under system-for-tenant context with
/// country/timezone resolved from the branch reference row. A failing branch is logged
/// (with branch id) and skipped — it never fails other branches or the whole cycle.
/// Job services must scope queries explicitly (system context bypasses EF filters).
/// </summary>
public abstract class TenantBranchWorkerBase(IServiceScopeFactory scopeFactory, ILogger logger)
    : ResilientWorker(scopeFactory, logger)
{
    protected ILogger Logger { get; } = logger;

    /// <summary>Optional cycle-start hook (e.g. country-reference seed under system context).</summary>
    protected virtual Task OnCycleStartAsync(IServiceProvider services, CancellationToken ct) => Task.CompletedTask;

    protected abstract Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct);

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var tenant = services.GetRequiredService<ITenantContext>();

        await OnCycleStartAsync(services, ct);

        tenant.Clear();
        tenant.SetSystemContext();
        var branches = await db.OrgBranches.AsNoTracking()
            .Where(b => b.IsActive && !b.IsDeleted)
            .ToListAsync(ct);
        tenant.Clear();

        foreach (var branch in branches)
        {
            try
            {
                tenant.Clear();
                tenant.SetSystemForTenantContext(branch.OrgUnitId, branch.Id, RoboUser.UserId);
                tenant.SetLocationContext(branch.CountryId, branch.TimeZoneId);
                await ExecuteForBranchAsync(services, branch, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "{Worker} failed for branch {BranchId} (org {OrgId}); continuing",
                    GetType().Name, branch.Id, branch.OrgUnitId);
            }
            finally
            {
                db.ChangeTracker.Clear();
                tenant.Clear();
            }
        }
    }
}
