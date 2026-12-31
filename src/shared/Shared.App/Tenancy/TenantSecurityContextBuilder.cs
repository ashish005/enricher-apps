using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.BAL;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra;

namespace Shared.App.Tenancy;

public interface ITenantSecurityContextBuilder
{
    bool IsInitialized { get; }
    bool ForbiddenAccess(string permission);
    Task InitializeIdentityUser(TenantIdentity identity, CancellationToken ct);
}

public sealed class TenantSecurityContextBuilder(IAppDbContext db, ITenantContext context) : ITenantSecurityContextBuilder
{
    public bool IsInitialized => context.IsInitialized;
    public bool ForbiddenAccess(string permission) => !context.HasPermission(permission) || !context.IsInitialized;
    public async Task InitializeIdentityUser(TenantIdentity identity, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(identity);

        if (!identity.IsValid) throw SecurityErrors.InvalidTenant();

        var branch = await db.Set<OrgBranch>().AsNoTracking().SingleOrDefaultAsync(b => b.OrgUnitIdRef == identity.OrgId && b.OrgBranchIdRef == identity.OrgBranchId && !b.IsDeleted, ct);
        if (branch is null)
        {
            throw SecurityErrors.InvalidBranch();
        }

        context.SetApiTenantContext(identity.OrgId.Value, identity.OrgBranchId.Value, identity.UserId, identity.ExternalSubject, identity.RoleIds, identity.Permissions);
        context.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
    }
}