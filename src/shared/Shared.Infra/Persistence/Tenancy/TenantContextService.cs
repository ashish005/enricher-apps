using Shared.Core;
using Shared.Infra.Persistence.DbContext;

namespace Shared.Infra;

public interface ITenantContextService
{
    bool ForbiddenAccess(string permission);
    Task InitializeIdentityUser(Identity identity, CancellationToken ct);
    Task InitializeEnvelopeAsync(MessageEnvelopeBase envelope, CancellationToken ct);
    void InitializeForSystemTenant(Guid orgId, Guid? orgBranchId);
    void InitializeForSystem();
    void SetWorkerBranchContext(OrgBranch branch);
    void Clear();
}

public sealed class TenantContextService : ITenantContextService
{
    private readonly ITenantContext _context;
    internal TenantContextService(ITenantContext context) { _context = context; }

    public bool ForbiddenAccess(string permission) => _context.Permissions.Count > 0 && !_context.HasPermission(permission);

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

    public async Task InitializeIdentityUser(Identity identity, CancellationToken ct)
    {
        var branch = await GetOrgBranch(identity.OrgId.Value, identity.OrgBranchId, ct);

        context.SetApiTenantContext(branch.OrgUnitIdRef, branch.OrgBranchIdRef, identity.UserId, identity.ExternalSubject, identity.RoleIds, identity.Permissions);
        context.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
    }

    public async Task InitializeEnvelopeAsync(MessageEnvelopeBase envelope, CancellationToken ct)
    {
        // Already initialized (e.g. API intake inside a request): only allow the same tenant.
        if (_context.IsInitialized)
        {
            if (
                _context.OrgId != envelope.OrgUnitId ||
                (envelope.OrgBranchId != Guid.Empty && _context.OrgBranchId != envelope.OrgBranchId)
            )
                throw SecurityErrors.TenantAccessDenied();
            return;
        }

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

    public void InitializeForSystemTenant(Guid orgId, Guid orgBranchId)
    {
        var branch = await GetOrgBranch(orgId, orgBranchId, CancellationToken.None);
        SetWorkerBranchContext(branch);
    }

    public void InitializeForSystem()
    {
        context.SetSystemContext();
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
