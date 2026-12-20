using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;

namespace Shared.Infra.Services.Abstraction;

/// <summary>
/// Shared, atomic branch-seeding orchestrator consumed by any app.
///
/// The branch-processing lifecycle (pending &rarr; seeded/failed) lives here in Shared.
/// The app supplies its own data-seeding logic through the <see cref="onSeed"/>
/// delegate and receives the callback for further seeding.
///
/// Everything runs inside a retrying execution strategy + user transaction via
/// <see cref="CoreDbContext.ExecuteStrategyAsync"/>, so the unit is atomic: if the
/// app delegate or the stamping fails, the whole transaction rolls back and no
/// partial seed is visible.
///
/// The <paramref name="onSeed"/> delegate must be idempotent (the execution strategy
/// may retry the whole unit) and must not open its own transaction/execution strategy
/// — it runs inside the helper's ambient transaction.
/// </summary>
public sealed class SeedHelper(
    IAppDbContext db, ITenantContext tenantContext, ITimeZoneService clock,
    ILogger<SeedHelper> logger)
{
    /// <summary>
    /// Seeds a branch atomically.
    /// </summary>
    /// <param name="req">Org + branch to seed.</param>
    /// <param name="onSeed">App-supplied delegate that performs the actual data seeding.
    /// Runs inside the same transaction as the pending/seeded stamping.</param>
    /// <param name="ct">Cancellation token.</param>
    public async Task SeedBranchAsync(
        SeedReq req,
        Func<SeedTenantReq, CancellationToken, Task> onSeed,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(onSeed);
        if (req.OrgId == Guid.Empty)
            throw new ArgumentException("OrgId is required.", nameof(req));
        if (req.OrgBranchId == Guid.Empty)
            throw new ArgumentException("OrgBranchId is required.", nameof(req));

        // Operate as system-for-tenant so tenant query filters do not hide the branch
        // and the app delegate's org-scoped queries resolve correctly.
        var wasInitialized = tenantContext.IsInitialized;
        tenantContext.Clear();
        tenantContext.SetSystemForTenantContext(req.OrgId, req.OrgBranchId, RoboUser.UserId);

        try
        {
            await db.ExecuteStrategyAsync(async ct =>
            {
                var branch = await db.Set<OrgBranch>()
                    .FirstOrDefaultAsync(b => b.Id == req.OrgBranchId, ct)
                    ?? throw new InvalidOperationException(
                        $"Branch {req.OrgBranchId} not found in org {req.OrgId}.");

                branch.MarkSeedPending(clock.UtcNow);
                await db.SaveChangesAsync(ct);

                // App-supplied seeding — idempotent, inside the ambient transaction.
                await onSeed(new SeedTenantReq
                {
                    OrgId = req.OrgId,
                    OrgBranchId = req.OrgBranchId,
                    EnableDemo = req.ApplyDemoSeed,
                    CountryCode = "IN",
                    CurrencyCode = "INR",
                    TimeZoneId = "Asia/Kolkata"
                }, ct);

                branch.MarkSeeded(clock.UtcNow);
                await db.SaveChangesAsync(ct);

                logger.LogInformation(
                    "Branch {BranchId} seeded atomically (org {OrgId})",
                    req.OrgBranchId, req.OrgId);
            }, ct);
        }
        catch (Exception ex)
        {
            // Best-effort failure stamp so the worker retries on the next cycle.
            try
            {
                tenantContext.Clear();
                tenantContext.SetSystemForTenantContext(req.OrgId, req.OrgBranchId, RoboUser.UserId);
                var branch = await db.Set<OrgBranch>()
                    .FirstOrDefaultAsync(b => b.Id == req.OrgBranchId, ct);
                if (branch is not null)
                {
                    branch.MarkSeedFailed(clock.UtcNow, TimeSpan.FromMinutes(2));
                    await db.SaveChangesAsync(ct);
                }
            }
            catch
            {
                // Swallow stamp failures; the original exception is what matters.
            }

            logger.LogError(
                ex, "Seed failed for branch {BranchId} (org {OrgId})",
                req.OrgBranchId, req.OrgId);
            throw;
        }
        finally
        {
            if (!wasInitialized)
                tenantContext.Clear();
        }
    }
}
