using Edu.BAL.Services;
using Edu.Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Shared.Infra;
using Shared.Worker;

/// <summary>
/// Push-only consistency sync to enricher-ai-extension: enumerates orgs that have
/// students/employees/challans under system context, then runs the sync per org under
/// system-for-tenant context. edu has no OrgBranch reference table, so orgs are
/// discovered from operational data. A failing org is logged and skipped.
/// </summary>
public sealed class EduSyncWorker(
    IServiceScopeFactory scopeFactory, ILogger<EduSyncWorker> logger, IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
{
    protected override TimeSpan PollInterval =>
        TimeSpan.FromMinutes(configuration.GetValue("Worker__EduSyncMinutes", 15));

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var tenant = services.GetRequiredService<ITenantContext>();
        var sync = services.GetRequiredService<IEduExternalSyncService>();

        tenant.Clear();
        tenant.SetSystemContext();
        var orgIds = new HashSet<Guid>();
        orgIds.UnionWith(await db.Students.AsNoTracking().Where(s => !s.IsDeleted).Select(s => s.OrgUnitId).Distinct().ToListAsync(ct));
        orgIds.UnionWith(await db.Employees.AsNoTracking().Where(e => !e.IsDeleted).Select(e => e.OrgUnitId).Distinct().ToListAsync(ct));
        orgIds.UnionWith(await db.FeeChallans.AsNoTracking().Where(c => !c.IsDeleted).Select(c => c.OrgUnitId).Distinct().ToListAsync(ct));
        tenant.Clear();

        foreach (var orgId in orgIds)
        {
            try
            {
                tenant.Clear();
                tenant.SetSystemForTenantContext(orgId, Guid.Empty, RoboUser.UserId);
                await sync.SyncOrgAsync(orgId, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "EduSyncWorker failed for org {OrgId}; continuing", orgId);
            }
            finally
            {
                db.ChangeTracker.Clear();
                tenant.Clear();
            }
        }
    }
}
