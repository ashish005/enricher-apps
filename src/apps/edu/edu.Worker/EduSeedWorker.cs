using Edu.BAL.Seed;
using Edu.Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infra;
using Shared.Infra.EnricherAi;
using Shared.Worker;

/// <summary>
/// Automatic per-org master seeding (catalog way): discovers orgs from
/// enricher-ai-extension tenants (onboarding source) unioned with orgs already present
/// in edu operational data, then seeds catalog masters per org under
/// system-for-tenant context. Idempotent; failures retry next cycle. Disabled when
/// Seed__Enabled=false.
/// </summary>
public sealed class EduSeedWorker(
    IServiceScopeFactory scopeFactory, ILogger<EduSeedWorker> logger, IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
{
    protected override TimeSpan PollInterval =>
        TimeSpan.FromMinutes(configuration.GetValue("Worker__SeedMinutes", 5));

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        if (!configuration.GetValue("Seed__Enabled", true)) return;

        var db = services.GetRequiredService<AppDbContext>();
        var tenant = services.GetRequiredService<ITenantContext>();
        var aiClient = services.GetRequiredService<IEnricherAiClient>();
        var seeder = services.GetRequiredService<IEduMasterSeeder>();

        var orgIds = new HashSet<Guid>();
        try
        {
            foreach (var t in await aiClient.GetTenantsAsync(ct)) orgIds.Add(t.Id);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Tenant discovery from enricher-ai-extension failed; falling back to data orgs");
        }

        tenant.Clear();
        tenant.SetSystemContext();
        orgIds.UnionWith(await db.Students.AsNoTracking().Where(s => !s.IsDeleted).Select(s => s.OrgUnitId).Distinct().ToListAsync(ct));
        orgIds.UnionWith(await db.Employees.AsNoTracking().Where(e => !e.IsDeleted).Select(e => e.OrgUnitId).Distinct().ToListAsync(ct));
        orgIds.UnionWith(await db.FeePlans.AsNoTracking().Where(f => !f.IsDeleted).Select(f => f.OrgUnitId).Distinct().ToListAsync(ct));
        tenant.Clear();

        foreach (var orgId in orgIds)
        {
            try
            {
                tenant.Clear();
                tenant.SetSystemForTenantContext(orgId, Guid.Empty, RoboUser.UserId);
                await seeder.SeedOrgAsync(orgId, ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "EduSeedWorker failed for org {OrgId}; continuing", orgId);
            }
            finally
            {
                db.ChangeTracker.Clear();
                tenant.Clear();
            }
        }
    }
}
