using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core.Entities;
using Shared.Core.Enums;
using Shared.Infra;
using Shared.Infra.Services;

namespace Shared.Worker;

/// <summary>
/// Base worker for branch-scoped distributed processing with FOR UPDATE SKIP LOCKED.
/// Claims branches for processing, preventing duplicate work across multiple instances.
/// Uses outbox pattern for event delegation.
/// </summary>
/// <typeparam name="TDbContext">The app's DbContext type.</typeparam>
public abstract class DistributedBranchWorkerBase<TDbContext>(
    IServiceScopeFactory scopeFactory,
    ILogger logger,
    IConfiguration configuration)
    : BackgroundService
    where TDbContext : DbContext
{
    protected readonly ILogger Logger = logger;
    protected readonly IConfiguration Configuration = configuration;

    /// <summary>Worker name for configuration (e.g., "AutoSeedWorker").</summary>
    protected abstract string WorkerName { get; }

    /// <summary>Poll interval for checking branches.</summary>
    protected virtual TimeSpan PollInterval => TimeSpan.FromMinutes(5);

    /// <summary>Max branches to process per cycle.</summary>
    protected virtual int BatchSize => 50;

    /// <summary>Lease duration for FOR UPDATE SKIP LOCKED.</summary>
    protected virtual TimeSpan LeaseDuration => TimeSpan.FromMinutes(2);

    /// <summary>Retry delay for failed branches.</summary>
    protected virtual TimeSpan RetryDelay => TimeSpan.FromMinutes(10);

    /// <summary>Target seed status to process (e.g., Pending).</summary>
    protected abstract BranchSeedStatus TargetSeedStatus { get; }

    /// <summary>Process a single branch. Implement business logic here.</summary>
    protected abstract Task ProcessBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct);

    /// <summary>Build the SQL query to fetch branches for processing.</summary>
    protected virtual string BuildBranchFetchSql(int batchSize, DateTimeOffset now)
    {
        var schema = typeof(TDbContext).Name.Contains("Tms", StringComparison.OrdinalIgnoreCase) ? "tms" : "edu";
        return $"""
            SELECT ob.*
            FROM {schema}."OrgBranches" ob
            INNER JOIN {schema}."OrgUnits" ou ON ob."OrgUnitId" = ou."Id"
            INNER JOIN {schema}."OrgUnitConfigs" ouc ON ou."ConfigId" = ouc."Id"
            WHERE ob."SeedStatusEnum" = {(int)TargetSeedStatus}
              AND (ob."SeedNextAttemptAt" IS NULL OR ob."SeedNextAttemptAt" <= '{now:O}')
              AND ob."IsDeleted" != true
              AND ouc."IsConfigured" = true
            ORDER BY ob."SeedRequestedAt", ob."Id"
            LIMIT {batchSize}
            FOR UPDATE SKIP LOCKED
            """;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!Configuration.GetValue($"Workers:{WorkerName}:Enabled", true))
        {
            Logger.LogInformation("{Worker} disabled via configuration", WorkerName);
            return;
        }

        Logger.LogInformation("{Worker} started", WorkerName);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var services = scope.ServiceProvider;
                var db = services.GetRequiredService<TDbContext>();
                var tenant = services.GetRequiredService<ITenantContext>();
                var outboxWriter = services.GetRequiredService<IOutboxMessageWriter>();
                var timeService = services.GetRequiredService<ITimeZoneService>();

                var now = timeService.UtcNow;

                await db.Database.CreateExecutionStrategy().ExecuteAsync(async ct =>
                {
                    var sql = BuildBranchFetchSql(BatchSize, now);

                    var branches = await db.Set<OrgBranch>()
                        .FromSqlRaw(sql)
                        .IgnoreQueryFilters()
                        .AsTracking()
                        .ToListAsync(ct);

                    if (branches.Count == 0)
                        return;

                    foreach (var branch in branches)
                    {
                        try
                        {
                            await ProcessBranchAsync(services, branch, ct);

                            branch.MarkSeedQueued(now);
                            await db.SaveChangesAsync(ct);

                            Logger.LogInformation("{Worker} queued branch {BranchId} (org {OrgId}) for processing",
                                WorkerName, branch.Id, branch.OrgUnitId);
                        }
                        catch (OperationCanceledException) when (ct.IsCancellationRequested)
                        {
                            throw;
                        }
                        catch (Exception ex)
                        {
                            Logger.LogError(ex, "{Worker} failed to queue branch {BranchId} (org {OrgId}); will retry",
                                WorkerName, branch.Id, branch.OrgUnitId);

                            branch.MarkSeedFailed(now, RetryDelay);
                            await db.SaveChangesAsync(ct);
                        }
                    }
                }, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "{Worker} cycle failed", WorkerName);
            }

            await Task.Delay(PollInterval, stoppingToken);
        }

        Logger.LogInformation("{Worker} stopped", WorkerName);
    }
}