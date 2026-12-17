using Microsoft.Extensions.Diagnostics.HealthChecks;
using Shared.Infra.Persistence.DbContext;

namespace Shared.Worker;

/// <summary>
/// Liveness check: verifies the worker replica can reach its database. Used by the
/// orchestrator (K8s liveness/readiness probes) to decide whether to route work to
/// this replica.
/// </summary>
public sealed class WorkerHealthCheck(IAppDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken ct = default)
    {
        try
        {
            await db.ExecuteSqlAsync($"SELECT 1", ct);
            return HealthCheckResult.Healthy("Worker database reachable");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Worker health check failed", ex);
        }
    }
}
