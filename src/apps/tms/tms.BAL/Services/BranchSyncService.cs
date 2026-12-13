using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Infra.EnricherAi;
using TMS.DomainEntities;
using Tms.Infra.Persistence;

namespace Tms.BAL.Services;

public interface IBranchSyncService
{
    /// <summary>
    /// Upserts OrgBranch reference rows from enricher-ai-extension branches
    /// (system context — runs across tenants). Never overwrites a manually
    /// corrected TimeZoneId (TimeZoneOverridden). Branches without an org id in
    /// the payload are skipped with a warning (cannot be tenant-scoped safely).
    /// </summary>
    Task SyncBranchesAsync(CancellationToken ct = default);
}

public sealed class BranchSyncService(
    AppDbContext db,
    IEnricherAiClient client,
    ILogger<BranchSyncService> logger) : IBranchSyncService
{
    public async Task SyncBranchesAsync(CancellationToken ct = default)
    {
        var remoteBranches = await client.GetBranchesAsync(ct);
        if (remoteBranches.Count == 0)
        {
            logger.LogDebug("Branch sync: no branches returned (integration disabled or unreachable)");
            return;
        }

        var countryDefaults = await db.Countries.AsNoTracking()
            .ToDictionaryAsync(c => c.Id, c => c.DefaultTimeZoneId, ct);

        foreach (var remote in remoteBranches)
        {
            if (remote.OrgId is null)
            {
                logger.LogWarning("Branch sync skipped branch {BranchId}: payload has no org id", remote.Id);
                continue;
            }

            var countryId = remote.CountryId ?? 0;
            var timeZoneId = remote.TimeZoneId
                ?? (countryDefaults.TryGetValue(countryId, out var def) ? def : null);

            var local = await db.OrgBranches.FirstOrDefaultAsync(b => b.Id == remote.Id, ct);
            if (local is null)
            {
                db.OrgBranches.Add(new OrgBranch
                {
                    Id = remote.Id,
                    OrgUnitId = remote.OrgId.Value,
                    Name = remote.Name ?? remote.Id.ToString(),
                    CountryId = countryId,
                    TimeZoneId = timeZoneId,
                });
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(remote.Name)) local.Name = remote.Name;
                if (countryId != 0) local.CountryId = countryId;
                if (!local.TimeZoneOverridden && timeZoneId is not null) local.TimeZoneId = timeZoneId;
            }
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Branch sync complete ({Count} remote branches)", remoteBranches.Count);
    }
}
