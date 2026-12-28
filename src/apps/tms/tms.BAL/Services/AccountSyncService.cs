using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.EnricherAi;
using TMS.DomainEntities;
using TMS.Infra.Persistence;


namespace TMS.BAL.Services;

/// <summary>
/// Staff-captured account provisioning (Phase 6c): drivers, vehicle contractors and
/// (subject-less) riders captured in tms are provisioned into enricher-ai-extension
/// with a stable per-entity idempotency key; the returned subject is stamped back.
/// Riders registering with an IdP subject are already linked (link-only, no-op here).
/// Failures leave ExternalSubject null and retry next cycle — no partial state.
/// </summary>
public interface IAccountSyncService
{
    Task SyncBranchAsync(OrgBranch branch, CancellationToken ct = default);
}

public sealed class AccountSyncService(
    AppDbContext db, IEnricherAiClient aiClient, ILogger<AccountSyncService> logger) : IAccountSyncService
{
    public async Task SyncBranchAsync(OrgBranch branch, CancellationToken ct = default)
    {
        await SyncDriversAsync(branch, ct);
        await SyncContractorsAsync(branch, ct);
        await SyncRidersAsync(branch, ct);
    }

    private async Task SyncDriversAsync(OrgBranch branch, CancellationToken ct)
    {
        var drivers = await db.Drivers
            .Where(d => d.OrgUnitId == branch.OrgUnitIdRef && d.ExternalSubject == null
                && d.EmailId != null && d.IsActive && !d.IsDeleted)
            .ToListAsync(ct);
        foreach (var driver in drivers)
        {
            try
            {
                var result = await aiClient.ProvisionAccountAsync(new AccountProvisionRequestDto(
                    $"driver-{driver.Id:N}", driver.EmailId!, driver.MobileNo, driver.FullName, "Driver"), ct);
                var subject = result?.ExternalSubject ?? result?.ExternalUserId;
                if (!string.IsNullOrWhiteSpace(subject))
                {
                    driver.ExternalSubject = subject;
                    await db.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Driver account provisioning failed for driver {DriverId}", driver.Id);
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task SyncContractorsAsync(OrgBranch branch, CancellationToken ct)
    {
        var contractors = await db.VehicleContractors
            .Where(c => c.OrgUnitId == branch.OrgUnitIdRef && c.ExternalSubject == null
                && c.EmailId != null && c.IsActive && !c.IsDeleted)
            .ToListAsync(ct);
        foreach (var contractor in contractors)
        {
            try
            {
                var result = await aiClient.ProvisionAccountAsync(new AccountProvisionRequestDto(
                    $"contractor-{contractor.Id:N}", contractor.EmailId!, contractor.MobileNo,
                    contractor.Name, "VehicleContractor"), ct);
                var subject = result?.ExternalSubject ?? result?.ExternalUserId;
                if (!string.IsNullOrWhiteSpace(subject))
                {
                    contractor.ExternalSubject = subject;
                    await db.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Contractor account provisioning failed for contractor {ContractorId}", contractor.Id);
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task SyncRidersAsync(OrgBranch branch, CancellationToken ct)
    {
        var riders = await db.Riders
            .Where(r => r.OrgUnitId == branch.OrgUnitIdRef && r.ExternalSubject == null
                && r.IsActive && !r.IsDeleted)
            .ToListAsync(ct);
        foreach (var rider in riders)
        {
            try
            {
                var result = await aiClient.ProvisionAccountAsync(new AccountProvisionRequestDto(
                    $"rider-{rider.Id:N}", rider.EmailId, rider.MobileNo, rider.Name, "Rider"), ct);
                var subject = result?.ExternalSubject ?? result?.ExternalUserId;
                if (!string.IsNullOrWhiteSpace(subject))
                {
                    rider.ExternalSubject = subject;
                    if (Guid.TryParse(result?.ExternalUserId, out var userId)) rider.UserId = userId;
                    await db.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Rider account provisioning failed for rider {RiderId}", rider.Id);
                db.ChangeTracker.Clear();
            }
        }
    }
}
