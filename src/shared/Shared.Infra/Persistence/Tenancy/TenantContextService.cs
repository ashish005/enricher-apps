using Shared.Core;
using Shared.Infra.Persistence.DbContext;

namespace Shared.Infra;

public interface ITenantContextService
{
    //ITenantContext Context { get; }
    string ExternalSubject { get; }
    string UserId { get; }
    bool ForbiddenAccess(string permission);
    Task InitializeIdentityUser(Identity identity, CancellationToken ct);
    Task InitializeEnvelopeAsync(MessageEnvelopeBase envelope, CancellationToken ct);
    void InitializeForSystemTenant(Guid orgId, Guid? orgBranchId);
    void InitializeForSystem();
    void SetWorkerBranchContext(OrgBranch branch);
    void Clear();
}

public sealed class TenantContextService(ITenantContext context) : ITenantContextService
{
    private ITenantContext Context => context;
    public string ExternalSubject => context.ExternalSubject;
    public Guid UserId => context.UserId;

    public bool ForbiddenAccess(string permission) => context.Permissions.Count > 0 && !context.HasPermission(permission);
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

        context.SetTenantContext(branch.OrgUnitIdRef, branch.OrgBranchIdRef);
        context.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
        context.SetIdentityContext(identity.UserId, identity.ExternalSubject, identity.RoleIds, identity.Permissions);
    }

    public async Task InitializeEnvelopeAsync(MessageEnvelopeBase envelope, CancellationToken ct)
    {
        if (envelope.ActorType == MessageActorType.System)
        {
            if (envelope.UserId is { } userId && userId != RoboUser.UserId)
                throw SecurityErrors.InvalidSystemUser();
        }
        else
        {
            if (envelope.UserId is not { } userId || userId == Guid.Empty)
                throw SecurityErrors.UserNotFound();
        }


        var branch = await GetOrgBranch(envelope.OrgUnitId, envelope.OrgBranchId, ct);

        if (null == branch)
            throw SecurityErrors.InvalidBranch();

        context.SetSystemForTenantContext(branch.OrgUnitIdRef, branch.OrgBranchIdRef);
        context.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
        context.SetIdentityContext(userId, userId.ToString(), new HashSet<Guid>(), new HashSet<string>(StringComparer.OrdinalIgnoreCase));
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

    /// <summary>
    /// Clears any existing tenant context and configures system context for the
    /// given branch, resolving country/timezone from the branch row.
    /// </summary>
    public void SetWorkerBranchContext(OrgBranch branch)
    {
        context.SetSystemForTenantContext(branch.OrgUnitIdRef, branch.OrgBranchIdRef);
        context.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
    }

    public void Clear()
    {
        context.Clear();
    }
}
