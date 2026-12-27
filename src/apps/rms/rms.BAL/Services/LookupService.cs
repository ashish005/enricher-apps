using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RMS.DomainEntities;
using Shared.BAL.Services;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;

namespace RMS.BAL.Services;

public interface ILookupService
{
    Task<List<ProjectType>> GetProjectTypes(CancellationToken ct = default);
    Task<List<ProjectCategory>> GetProjectCategories(CancellationToken ct = default);
    Task<List<ProjectDivision>> GetProjectDivisions(CancellationToken ct = default);
    Task<List<ProjectBillingType>> GetProjectBillingTypes(CancellationToken ct = default);
    Task<List<ProjectResourceType>> GetProjectResourceTypes(CancellationToken ct = default);
    Task<List<OrgWorkflow>> GetWorkflows(CancellationToken ct = default);
    Task<List<OrgWorkflowPhase>> GetWorkflowPhases(int? workflowId = null, CancellationToken ct = default);
    void ClearCache();
}

public partial class LookupService : CachedLookupService, ILookupService
{
    public LookupService(IAppDbContext db, IDistributedCache cache, ITenantContext tenantContext,
        IConfiguration configuration, ILogger<LookupService> logger)
        : base(db, cache, tenantContext, configuration, logger, "rms:lookup", 30)
    {
    }

    public Task<List<ProjectType>> GetProjectTypes(CancellationToken ct = default) =>
        GetCachedListAsync("project-types", async c =>
            await Db.Set<ProjectType>().Where(x => x.OrgUnitId == TenantContext.OrgId!.Value && x.IsActive && !x.IsDeleted)
                .OrderBy(x => x.Name).ToListAsync(c), ct);

    public Task<List<ProjectCategory>> GetProjectCategories(CancellationToken ct = default) =>
        GetCachedListAsync("project-categories", async c =>
            await Db.Set<ProjectCategory>().Where(x => x.OrgUnitId == TenantContext.OrgId!.Value && x.IsActive && !x.IsDeleted)
                .OrderBy(x => x.Name).ToListAsync(c), ct);

    public Task<List<ProjectDivision>> GetProjectDivisions(CancellationToken ct = default) =>
        GetCachedListAsync("project-divisions", async c =>
            await Db.Set<ProjectDivision>().Where(x => x.OrgUnitId == TenantContext.OrgId!.Value && x.IsActive && !x.IsDeleted)
                .OrderBy(x => x.Name).ToListAsync(c), ct);

    public Task<List<ProjectBillingType>> GetProjectBillingTypes(CancellationToken ct = default) =>
        GetCachedListAsync("project-billing-types", async c =>
            await Db.Set<ProjectBillingType>().Where(x => x.OrgUnitId == TenantContext.OrgId!.Value && x.IsActive && !x.IsDeleted)
                .OrderBy(x => x.Name).ToListAsync(c), ct);

    public Task<List<ProjectResourceType>> GetProjectResourceTypes(CancellationToken ct = default) =>
        GetCachedListAsync("project-resource-types", async c =>
            await Db.Set<ProjectResourceType>().Where(x => x.OrgUnitId == TenantContext.OrgId!.Value && x.IsActive && !x.IsDeleted)
                .OrderBy(x => x.Name).ToListAsync(c), ct);

    public Task<List<OrgWorkflow>> GetWorkflows(CancellationToken ct = default) =>
        GetCachedListAsync("workflows", async c =>
            await Db.Set<OrgWorkflow>().Where(x => x.OrgUnitId == TenantContext.OrgId!.Value && x.IsActive && !x.IsDeleted)
                .OrderBy(x => x.Name).ToListAsync(c), ct);

    public Task<List<OrgWorkflowPhase>> GetWorkflowPhases(int? workflowId = null, CancellationToken ct = default)
    {
        var key = $"workflow-phases:{workflowId ?? 0}";
        return GetCachedListAsync(key, async c =>
        {
            var query = Db.Set<OrgWorkflowPhase>().Where(x => x.OrgUnitId == TenantContext.OrgId!.Value && x.IsActive && !x.IsDeleted);
            if (workflowId.HasValue) query = query.Where(x => x.OrgWorkflowId == workflowId.Value);
            return await query.OrderBy(x => x.SortOrder).ToListAsync(c);
        }, ct);
    }

    public new void ClearCache()
    {
        base.ClearCache("project-types", "project-categories", "project-divisions", "project-billing-types",
            "project-resource-types", "workflows", "workflow-phases");
    }
}
