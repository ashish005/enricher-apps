using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RMS.DomainEntities;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;

namespace RMS.BAL.Services;

public interface IResourceService
{
    Task<List<ProjectResource>> GetResources(Guid? moduleId = null, CancellationToken ct = default);
    Task<ProjectResource?> GetResource(Guid id, CancellationToken ct = default);
    Task<ProjectResource> CreateResource(ProjectResource resource, CancellationToken ct = default);
    Task<ProjectResource> UpdateResource(Guid id, ProjectResource resource, CancellationToken ct = default);
    Task<bool> DeleteResource(Guid id, CancellationToken ct = default);
    Task<List<object>> GetResourceGrid(CancellationToken ct = default);
}

public sealed class ResourceService(IAppDbContext db, ITenantContext tenant) : IResourceService
{
    private DbSet<ProjectResource> Set => db.Set<ProjectResource>();

    public async Task<List<ProjectResource>> GetResources(Guid? moduleId = null, CancellationToken ct = default)
    {
        IQueryable<ProjectResource> query = Set.AsNoTracking()
            .Where(r => r.OrgUnitId == tenant.OrgId!.Value && !r.IsDeleted)
            .Include(r => r.Module)
            .Include(r => r.ResourceType)
            .Include(r => r.BillingType)
            .Include(r => r.EmpExecutive);

        if (moduleId.HasValue) query = query.Where(r => r.ModuleId == moduleId.Value);
        return await query.OrderBy(r => r.Name).ToListAsync(ct);
    }

    public async Task<ProjectResource?> GetResource(Guid id, CancellationToken ct = default) =>
        await Set.AsNoTracking()
            .Include(r => r.Module).ThenInclude(m => m.Project)
            .Include(r => r.ResourceType)
            .Include(r => r.BillingType)
            .Include(r => r.EmpExecutive)
            .FirstOrDefaultAsync(r => r.Id == id && r.OrgUnitId == tenant.OrgId!.Value && !r.IsDeleted, ct);

    public async Task<ProjectResource> CreateResource(ProjectResource resource, CancellationToken ct = default)
    {
        resource.CreatedBy = tenant.UserId;
        resource.CreatedDate = DateTimeOffset.UtcNow;
        resource.IsActive = true;
        resource.IsDeleted = false;
        Set.Add(resource);
        await db.SaveChangesAsync(ct);
        return resource;
    }

    public async Task<ProjectResource> UpdateResource(Guid id, ProjectResource resource, CancellationToken ct = default)
    {
        var existing = await Set.FirstOrDefaultAsync(r => r.Id == id && r.OrgUnitId == tenant.OrgId!.Value && !r.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Resource {id} not found.");
        existing.Name = resource.Name;
        existing.Description = resource.Description;
        existing.ModuleId = resource.ModuleId;
        existing.VendorExecutiveId = resource.VendorExecutiveId;
        existing.EmpExecutiveId = resource.EmpExecutiveId;
        existing.ResourceTypeId = resource.ResourceTypeId;
        existing.BillingTypeId = resource.BillingTypeId;
        existing.PurchaseOrderId = resource.PurchaseOrderId;
        existing.EstimatedCost = resource.EstimatedCost;
        existing.EstimatedStartDate = resource.EstimatedStartDate;
        existing.ApprovedCost = resource.ApprovedCost;
        existing.ActualStartDate = resource.ActualStartDate;
        existing.StatusRemark = resource.StatusRemark;
        existing.AuditedById = resource.AuditedById;
        existing.AuditedDate = resource.AuditedDate;
        existing.AuditerRemark = resource.AuditerRemark;
        existing.ModifiedBy = tenant.UserId;
        existing.ModifiedDate = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return existing;
    }

    public async Task<bool> DeleteResource(Guid id, CancellationToken ct = default)
    {
        var existing = await Set.FirstOrDefaultAsync(r => r.Id == id && r.OrgUnitId == tenant.OrgId!.Value && !r.IsDeleted, ct);
        if (existing is null) return false;
        existing.IsDeleted = true;
        existing.ModifiedBy = tenant.UserId;
        existing.ModifiedDate = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<List<object>> GetResourceGrid(CancellationToken ct = default)
    {
        var resources = await GetResources(null, ct);
        return resources.Select(r => r.GetGridRow()).ToList();
    }
}
