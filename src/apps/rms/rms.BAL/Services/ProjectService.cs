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

public interface IProjectService
{
    Task<List<Project>> GetProjects(string? search, CancellationToken ct = default);
    Task<Project?> GetProject(Guid id, CancellationToken ct = default);
    Task<Project> CreateProject(Project project, CancellationToken ct = default);
    Task<Project> UpdateProject(Guid id, Project project, CancellationToken ct = default);
    Task<bool> DeleteProject(Guid id, CancellationToken ct = default);
    Task<List<object>> GetProjectGrid(string? search, CancellationToken ct = default);
}

public sealed class ProjectService(IAppDbContext db, ITenantContext tenant) : IProjectService
{
    private DbSet<Project> Set => db.Set<Project>();

    public async Task<List<Project>> GetProjects(string? search, CancellationToken ct = default)
    {
        IQueryable<Project> query = Set.AsNoTracking()
            .Where(p => p.OrgUnitId == tenant.OrgId!.Value && !p.IsDeleted)
            .Include(p => p.Modules)
            .Include(p => p.Customer)
            .Include(p => p.Manager)
            .Include(p => p.ProjectType)
            .Include(p => p.Division)
            .Include(p => p.BillingType);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.Code.Contains(search) || (p.Description != null && p.Description.Contains(search)));

        return await query.OrderByDescending(p => p.CreatedDate).ToListAsync(ct);
    }

    public async Task<Project?> GetProject(Guid id, CancellationToken ct = default) =>
        await Set.AsNoTracking()
            .Include(p => p.Modules).ThenInclude(m => m.Process)
            .Include(p => p.Modules).ThenInclude(m => m.StatusTrackers).ThenInclude(s => s.OrgWorkflowPhase)
            .Include(p => p.Customer)
            .Include(p => p.Manager)
            .Include(p => p.ProjectType)
            .Include(p => p.Division)
            .Include(p => p.BillingType)
            .FirstOrDefaultAsync(p => p.Id == id && p.OrgUnitId == tenant.OrgId!.Value && !p.IsDeleted, ct);

    public async Task<Project> CreateProject(Project project, CancellationToken ct = default)
    {
        project.CreatedBy = tenant.UserId;
        project.CreatedDate = DateTimeOffset.UtcNow;
        project.IsActive = true;
        project.IsDeleted = false;

        Set.Add(project);
        await db.SaveChangesAsync(ct);
        return project;
    }

    public async Task<Project> UpdateProject(Guid id, Project project, CancellationToken ct = default)
    {
        var existing = await Set.FirstOrDefaultAsync(p => p.Id == id && p.OrgUnitId == tenant.OrgId!.Value && !p.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Project {id} not found.");

        existing.Name = project.Name;
        existing.ShortName = project.ShortName;
        existing.Code = project.Code;
        existing.Description = project.Description;
        existing.CustomerId = project.CustomerId;
        existing.ManagerId = project.ManagerId;
        existing.BillingTypeId = project.BillingTypeId;
        existing.ProjectTypeId = project.ProjectTypeId;
        existing.DivisionId = project.DivisionId;
        existing.TimeZoneId = project.TimeZoneId;
        existing.CurrencyCode = project.CurrencyCode;
        existing.ExpectedCost = project.ExpectedCost;
        existing.ApprovedAmount = project.ApprovedAmount;
        existing.AdvanceAmount = project.AdvanceAmount;
        existing.ExpectedStartDate = project.ExpectedStartDate;
        existing.ExpectedDurationDays = project.ExpectedDurationDays;
        existing.StartDate = project.StartDate;
        existing.EndDate = project.EndDate;
        existing.HasMultiModule = project.HasMultiModule;
        existing.HasWorkFlow = project.HasWorkFlow;
        existing.OrgWorkflowId = project.OrgWorkflowId;
        existing.ExternalVoucherRef = project.ExternalVoucherRef;
        existing.ExternalInvoiceId = project.ExternalInvoiceId;
        existing.ExternalPaymentRef = project.ExternalPaymentRef;
        existing.ModifiedBy = tenant.UserId;
        existing.ModifiedDate = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(ct);
        return existing;
    }

    public async Task<bool> DeleteProject(Guid id, CancellationToken ct = default)
    {
        var existing = await Set.FirstOrDefaultAsync(p => p.Id == id && p.OrgUnitId == tenant.OrgId!.Value && !p.IsDeleted, ct);
        if (existing is null) return false;
        existing.IsDeleted = true;
        existing.ModifiedBy = tenant.UserId;
        existing.ModifiedDate = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<List<object>> GetProjectGrid(string? search, CancellationToken ct = default)
    {
        var projects = await GetProjects(search, ct);
        return projects.Select(p => p.GetGridRow()).ToList();
    }
}
