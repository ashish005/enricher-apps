using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.App.Tenancy;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Messaging;
using Shared.Infra.Persistence.DbContext;

namespace Shared.App.Controllers;

/// <summary>
/// Tenant seeding endpoints consumed by the org-setup wizard. Org/branch rows are
/// provisioned on demand via <see cref="ITenantEntityMappingService"/> (external refs
/// in, internal surrogate ids out), the branch seed state is stamped, and a
/// <see cref="SeedReq"/> is written to the transactional outbox — the worker's outbox
/// processor hands it to TenantSeedHandler → SeedHelper → the app's
/// ISeedTenantService, so seeding itself never runs inside the request.
/// </summary>
[ApiController]
[Route("api/v1/seed")]
public sealed class SeedController(
    IAppDbContext db,
    ITenantEntityMappingService tenantMapping,
    ITenantContext tenantContext,
    IMessagePublisher publisher) : ControllerBase
{
    /// <summary>Queues master (+ optional demo) seeding for a branch.</summary>
    [HttpPost("tenant")]
    public async Task<IActionResult> QueueTenantSeed([FromBody] SeedReq req, CancellationToken ct)
    {
        if (req.OrgId == Guid.Empty || req.OrgBranchId == Guid.Empty)
            return Ok(Fail("orgId and orgBranchId are required."));
        if (!SupportsSeed())
            return Ok(Fail("Tenant seeding is not supported by this application."));

        RequestResponse? result = null;
        await tenantContext.WithSystemContextAsync(async ct =>
        {
            // Find-or-create the OrgUnit/OrgBranch mapping rows for this microservice.
            var ids = await tenantMapping.MapTenantAsync(db, req.OrgId, req.OrgBranchId, ct);
            var branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(b => b.Id == ids.BranchId && !b.IsDeleted, ct);
            if (branch is null)
            {
                result = Fail("Branch could not be provisioned for this organization.");
                return;
            }

            if (branch.SeedStatusEnum == SeedStatus.Disabled)
            {
                result = Fail("Seeding is disabled for this branch.");
                return;
            }

            branch.ApplyDemoSeed = req.ApplyDemoSeed;
            if (branch.SeedStatusEnum != SeedStatus.Seeded)
                branch.MarkSeedPending(DateTimeOffset.UtcNow);

            // The outbox row commits atomically with the branch update.
            await publisher.PublishAsync(
                new SeedReq { OrgId = ids.OrgId, OrgBranchId = branch.Id, ApplyDemoSeed = req.ApplyDemoSeed }, ct);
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
        }, ct);

        return Ok(result!);
    }

    /// <summary>Current seed state of a branch — polled by the wizard while seeding runs.</summary>
    [HttpGet("{orgBranchId}/status")]
    public async Task<IActionResult> GetSeedStatus(Guid orgBranchId, CancellationToken ct)
    {
        if (!SupportsSeed())
            return Ok(Fail("Tenant seeding is not supported by this application."));

        RequestResponse? result = null;
        await tenantContext.WithSystemContextAsync(async ct =>
        {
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
        }, ct);

        return Ok(result!);
    }

    /// <summary>
    /// Marks a branch seed as completed without running it. Used by the wizard's skip
    /// path — the seed worker only picks up branches that are not Seeded.
    /// </summary>
    [HttpPut("success")]
    public async Task<IActionResult> MarkSeedSuccess([FromBody] SeedBranchRefReq req, CancellationToken ct)
    {
        if (req.OrgBranchId == Guid.Empty)
            return Ok(Fail("orgBranchId is required."));
        if (!SupportsSeed())
            return Ok(Fail("Tenant seeding is not supported by this application."));

        RequestResponse? result = null;
        await tenantContext.WithSystemContextAsync(async ct =>
        {
            var branch = await db.Set<OrgBranch>().FirstOrDefaultAsync(b => b.OrgBranchIdRef == req.OrgBranchId && !b.IsDeleted, ct);
            if (branch is null)
            {
                result = Fail("Branch not found for this organization.");
                return;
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
        }, ct);

        return Ok(result!);
    }

    private bool SupportsSeed() =>
        db.Model.FindEntityType(typeof(OrgUnit)) is not null &&
        db.Model.FindEntityType(typeof(OrgBranch)) is not null;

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
