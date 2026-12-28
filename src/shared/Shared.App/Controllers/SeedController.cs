using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.App.Tenancy;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Messaging;
using Shared.Infra.Persistence.DbContext;

namespace Shared.App.Controllers;

/// <summary>
/// Tenant seeding endpoints consumed by the org-setup wizard. Upserts OrgBranch
/// (external OrgId / OrgBranchId from the request), stamps the branch seed state,
/// and writes a <see cref="SeedReq"/> to the transactional outbox — the worker's
/// outbox processor hands it to TenantSeedHandler → SeedHelper → the app's
/// ISeedTenantService, so seeding itself never runs inside the request.
/// </summary>
[ApiController]
[Route("api/v1/seed")]
public sealed class SeedController(IAppDbContext db, ITenantEntityMappingService mappingService, IMessagePublisher publisher) : ControllerBase
{
    /// <summary>Queues master (+ optional demo) seeding for a branch.</summary>
    [HttpPost("tenant")]
    public async Task<IActionResult> QueueTenantSeed([FromBody] SeedReq req, CancellationToken ct)
    {
        if (!req.IsValid)
            return Ok(Fail("orgId and orgBranchId are required."));
        if (!SupportsSeed())
            return Ok(Fail("Tenant seeding is not supported by this application."));

        RequestResponse? result = null;

        // Ensure OrgBranch exists via ITenantEntityMappingService (creates from enricher-ai-extension if missing).
        var mapping = await mappingService.MapAsync(db, new TenantMappingInput(
            req.OrgId,
            req.OrgBranchId,
            Guid.Empty,
            null, null, null, null, null, null), ct);

        if (mapping.InternalBranchId is null)
        {
            result = Fail("OrgBranch could not be resolved.");
            return Ok(result);
        }

        // Fetch the OrgBranch entity to set seed-related fields.
        var branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(b => b.Id == mapping.InternalBranchId && !b.IsDeleted, ct);

        if (branch is null)
        {
            result = Fail("OrgBranch could not be resolved.");
            return Ok(result);
        }

        branch.ApplyDemoSeed = req.ApplyDemoSeed;

        if (branch.SeedStatusEnum == SeedStatus.Disabled)
        {
            result = Fail("Seeding is disabled for this branch.");
            return Ok(result);
        }

        if (branch.SeedStatusEnum != SeedStatus.Seeded)
            branch.MarkSeedPending(DateTimeOffset.UtcNow);

        // The outbox row commits atomically with the branch update.
        await publisher.PublishAsync(branch.GetSeedReq(), ct);
        await db.SaveChangesAsync(ct);

        result = new RequestResponse
        {
            IsSuccess = true,
            Message = "Seed request queued.",
            Data = new
            {
                orgBranchId = req.OrgBranchId,
                status = StatusName(branch.SeedStatusEnum),
                queuedAt = branch.SeedRequestedAt ?? DateTimeOffset.UtcNow
            }
        };

        return Ok(result!);
    }

    /// <summary>Current seed state of a branch — polled by the wizard while seeding runs.</summary>
    [HttpGet("{orgBranchId}/status")]
    public async Task<IActionResult> GetSeedStatus(Guid orgBranchId, CancellationToken ct)
    {
        if (!SupportsSeed())
            return Ok(Fail("Tenant seeding is not supported by this application."));

        RequestResponse? result = null;
        var branch = await db.Set<OrgBranch>().AsNoTracking()
                .FirstOrDefaultAsync(b => b.OrgBranchIdRef == orgBranchId && !b.IsDeleted, ct);
        result = new RequestResponse
        {
            IsSuccess = true,
            Message = branch is null ? "Branch not provisioned yet." : "Loaded",
            Data = branch is null
                ? PendingStatus(orgBranchId)
                : SeedStatusData(orgBranchId, branch)
        };

        return Ok(result!);
    }

    /// <summary>
    /// Marks a branch seed as completed without running it. Used by the wizard's skip
    /// path — the seed worker only picks up branches that are not Seeded.
    /// </summary>
    [HttpPut("success")]
    public async Task<IActionResult> MarkSeedSuccess([FromBody] SeedReq req, CancellationToken ct)
    {
        if (req.OrgBranchId == Guid.Empty)
            return Ok(Fail("orgBranchId is required."));
        if (!SupportsSeed())
            return Ok(Fail("Tenant seeding is not supported by this application."));

        RequestResponse? result = null;
        var branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(b => b.OrgUnitIdRef == req.OrgId && b.OrgBranchIdRef == req.OrgBranchId && !b.IsDeleted, ct);
        if (branch is null)
        {
            result = Fail("Branch not found for this organization.");
            return Ok(result);
        }

        if (branch.SeedStatusEnum != SeedStatus.Seeded)
        {
            branch.MarkSeeded(DateTimeOffset.UtcNow);
            await db.SaveChangesAsync(ct);
        }

        result = new RequestResponse
        {
            IsSuccess = true,
            Message = "Seed marked as completed.",
            Data = new
            {
                orgBranchId = req.OrgBranchId,
                status = "Completed",
                completedAt = branch.SeedAppliedAt ?? DateTimeOffset.UtcNow
            }
        };

        return Ok(result!);
    }

    private bool SupportsSeed() => db.Model.FindEntityType(typeof(OrgBranch)) is not null;

    private static RequestResponse Fail(string message) => new() { IsSuccess = false, Message = message };

    private static object PendingStatus(Guid orgBranchId) => new
    {
        orgBranchId,
        status = "Pending",
        attemptCount = 0,
        requestedAt = (DateTimeOffset?)null,
        completedAt = (DateTimeOffset?)null,
        nextAttemptAt = (DateTimeOffset?)null,
        lastError = (string?)null
    };

    private static object SeedStatusData(Guid orgBranchId, OrgBranch branch) => new
    {
        orgBranchId,
        status = StatusName(branch.SeedStatusEnum),
        attemptCount = 0,
        requestedAt = branch.SeedRequestedAt,
        completedAt = branch.SeedAppliedAt,
        nextAttemptAt = branch.SeedNextAttemptAt,
        lastError = (string?)null
    };

    /// <summary>Maps the internal enum onto the wizard's status vocabulary.</summary>
    private static string StatusName(SeedStatus status) => status switch
    {
        SeedStatus.Seeded => "Completed",
        SeedStatus.SeedFailed => "Failed",
        SeedStatus.Queued => "Queued",
        // Disabled means seeding was intentionally switched off — terminal for the UI.
        SeedStatus.Disabled => "Completed",
        _ => "Pending"
    };
}
