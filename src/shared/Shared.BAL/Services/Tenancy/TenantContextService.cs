using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Shared.BAL;

public interface ITenantContextService
{
    bool IsInitialized { get; }
    bool ForbiddenAccess(string permission);
    Task InitializeIdentityUser(TenantIdentity identity, CancellationToken ct);
    Task InitializeEnvelopeAsync(MessageEnvelopeBase envelope, CancellationToken ct);
    Task InitializeForSystemTenantAsync(Guid orgId, Guid orgBranchId, CancellationToken ct = default);
    void InitializeForSystem();
    void SetWorkerBranchContext(OrgBranch branch);
    void Clear();
}

public sealed class TenantContextService(IAppDbContext db, ITenantContext context) : ITenantContextService
{
    public bool IsInitialized => context.IsInitialized;
    public bool ForbiddenAccess(string permission) => !_context.HasPermission(permission) || !context.IsInitialized;

    private async Task<OrgBranch> GetOrgBranch(Guid orgIdRef, Guid branchIdRef, CancellationToken ct = default)
    {
        var branch = await db.Set<OrgBranch>().AsNoTracking().SingleOrDefaultAsync(b => b.OrgUnitIdRef == orgIdRef && b.OrgBranchIdRef == branchIdRef && !b.IsDeleted, ct);
        if (branch is null)
        {
            _logger.LogWarning("OrgBranch not found in system for OrgRef={orgIdRef}, BranchRef={branchIdRef}", orgIdRef, branchIdRef);
            throw SecurityErrors.InvalidBranch();
        }
        return branch;
    }

    public async Task InitializeIdentityUser(TenantIdentity identity, CancellationToken ct)
    {
        var branch = await GetOrgBranch(identity.OrgId.Value, identity.OrgBranchId, ct);

        context.SetApiTenantContext(branch.OrgUnitIdRef, branch.OrgBranchIdRef, identity.UserId, identity.ExternalSubject, identity.RoleIds, identity.Permissions);
        context.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
    }

    public async Task InitializeEnvelopeAsync(MessageEnvelopeBase envelope, CancellationToken ct)
    {
        if (envelope.ActorType == MessageActorType.System)
        {
            if (envelope.UserId is { } userId && userId != RoboUser.UserId)
                throw SecurityErrors.InvalidSystemUser();

            tenantContextService.InitializeForSystemTenant(envelope.OrgUnitId, envelope.OrgBranchId);
        }
        else
        {
            if (envelope.UserId is not { } userId || userId == Guid.Empty)
                throw SecurityErrors.UserNotFound();

            context.SetApiTenantContext(envelope.OrgUnitId, envelope.OrgBranchId, userId, userId.ToString(), new HashSet<Guid>(), new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        }


        var branch = await GetOrgBranch(envelope.OrgUnitId, envelope.OrgBranchId, ct);

        if (null == branch)
            throw SecurityErrors.InvalidBranch();

        context.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
    }

    public async Task InitializeForSystemTenantAsync(Guid orgId, Guid orgBranchId, CancellationToken ct = default)
    {
        var branch = await GetOrgBranch(orgId, orgBranchId, ct);

        _context.SetSystemForTenantContext(orgId, orgBranchId);
        _context.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
    }

    public void InitializeForSystem()
    {
        _context.SetSystemContext();
    }

    public void SetWorkerBranchContext(OrgBranch branch)
    {
        _context.SetSystemForTenantContext(branch.OrgUnitIdRef, branch.OrgBranchIdRef);
        _context.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
    }

    public void Clear()
    {
        _context.Clear();
    }
}