using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Shared.BAL;

public interface ITenantContextService
{
    bool IsInitialized { get; }
    bool ForbiddenAccess(string permission);
    Task InitializeForSystemTenantAsync(Guid orgId, Guid orgBranchId, CancellationToken ct = default);
    void InitializeForSystem();
    void Clear();
}

public sealed class TenantContextService(IAppDbContext db, ITenantContext context) : ITenantContextService
{
    public bool IsInitialized => context.IsInitialized;
    public bool ForbiddenAccess(string permission) => !context.HasPermission(permission) || !context.IsInitialized;

    private async Task<OrgBranch> GetOrgBranch(Guid orgIdRef, Guid branchIdRef, CancellationToken ct = default)
    {
        var branch = await db.Set<OrgBranch>().AsNoTracking().SingleOrDefaultAsync(b => b.OrgUnitIdRef == orgIdRef && b.OrgBranchIdRef == branchIdRef && !b.IsDeleted, ct);
        if (branch is null)
        {
            throw SecurityErrors.InvalidBranch();
        }
        return branch;
    }

    public async Task InitializeForSystemTenantAsync(Guid orgId, Guid orgBranchId, CancellationToken ct = default)
    {
        var branch = await GetOrgBranch(orgId, orgBranchId, ct);

        context.SetSystemForTenantContext(orgId, orgBranchId);
        context.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
    }

    public void InitializeForSystem()
    {
        context.SetSystemContext();
    }

    public void Clear()
    {
        context.Clear();
    }
}