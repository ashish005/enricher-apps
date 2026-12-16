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
/// Account provisioning sync (Phase 6c): provisions staff-captured driver/contractor
/// (and subject-less rider) accounts into enricher-ai-extension, stamping ExternalSubject.
/// </summary>
public sealed class AccountSyncWorker(
    IServiceScopeFactory scopeFactory, ILogger<AccountSyncWorker> logger, IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(AccountSyncWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__AccountSyncMinutes", 1));
    protected override int BatchSize => configuration.GetValue("Worker__AccountSyncBatchSize", 50);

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
                await services.GetRequiredService<IAccountSyncService>().SyncBranchAsync(branch, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "AccountSyncWorker failed for branch {BranchId}", branch.Id);
            }
        }
    }
}