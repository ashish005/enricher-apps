using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.BAL;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra;

namespace Shared.Worker;

public interface IWorkerSecurityContextBuilder
{
    void InitializeWorkerBranchContext(OrgBranch branch);
}

public sealed class WorkerSecurityContextBuilder(ITenantContext tenantContext) : IWorkerSecurityContextBuilder
{
    public void InitializeWorkerBranchContext(OrgBranch branch)
    {
        ArgumentNullException.ThrowIfNull(branch);

        tenantContext.SetSystemForTenantContext(branch.OrgUnitIdRef, branch.OrgBranchIdRef);
        tenantContext.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
    }
}