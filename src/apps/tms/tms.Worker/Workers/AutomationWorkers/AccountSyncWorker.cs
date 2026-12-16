using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TMS.DomainEntities;
using Tms.BAL.Services;
using Shared.Core.Entities;
namespace Tms.Worker.Workers;

/// <summary>
/// Account provisioning sync (Phase 6c): provisions staff-captured driver/contractor
/// (and subject-less rider) accounts into enricher-ai-extension, stamping ExternalSubject.
/// </summary>
public sealed class AccountSyncWorker(
    IServiceScopeFactory scopeFactory, ILogger<AccountSyncWorker> logger, IConfiguration configuration)
    : TenantBranchWorkerBase(scopeFactory, logger, configuration)
{
    protected override string WorkerName => nameof(AccountSyncWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(configuration.GetValue("Worker__AccountSyncMinutes", 1));
    protected override int BatchSize => configuration.GetValue("Worker__AccountSyncBatchSize", 50);

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
        => await services.GetRequiredService<IAccountSyncService>().SyncBranchAsync(branch, ct);
}