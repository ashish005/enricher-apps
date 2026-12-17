using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Shared.Infra.Persistence.DbContext;

namespace Shared.Infra.Persistence.Caching;

public interface IModelCacheKeyFactory : Microsoft.EntityFrameworkCore.Infrastructure.IModelCacheKeyFactory
{ }

/// <summary>
/// EF Core caches models globally by default. Tenant-scoped query filters bake
/// tenant IDs into the expression tree, so each tenant needs its own cached model.
/// This factory includes OrgId/OrgBranchId in the cache key for tenant contexts,
/// while system context and design-time share a single model.
/// </summary>
public sealed class TenantModelCacheKeyFactory : IModelCacheKeyFactory
{
    public object Create(Microsoft.EntityFrameworkCore.DbContext context, bool designTime)
    {
        if (context is CoreDbContext coreContext)
        {
            var tenantContext = coreContext.TenantContextAccessor;
            if (tenantContext.IsInitialized && !tenantContext.IsSystemContext)
            {
                return new TenantModelCacheKey(
                    context.GetType(),
                    tenantContext.OrgId,
                    tenantContext.OrgBranchId,
                    designTime);
            }

            // System-bypass and uninitialized (deny-all) models must never share a cache entry.
            return new object[] { context.GetType(), designTime, tenantContext.IsSystemContext ? "system" : "uninitialized" };
        }

        return new object[] { context.GetType(), designTime };
    }

    private sealed record TenantModelCacheKey(
        Type ContextType,
        Guid? OrgId,
        Guid? OrgBranchId,
        bool DesignTime);
}
