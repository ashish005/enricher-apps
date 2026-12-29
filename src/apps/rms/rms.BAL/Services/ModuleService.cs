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

public interface IModuleService
{
    Task<List<ProjectModule>> GetModules(Guid projectId, CancellationToken ct = default);
    Task<ProjectModule?> GetModule(Guid id, CancellationToken ct = default);
    Task<ProjectModule> CreateModule(ProjectModule module, CancellationToken ct = default);
    Task<ProjectModule> UpdateModule(Guid id, ProjectModule module, CancellationToken ct = default);
    Task<bool> DeleteModule(Guid id, CancellationToken ct = default);
    Task<List<object>> GetModuleGrid(Guid projectId, CancellationToken ct = default);
}

public sealed class ModuleService(IAppDbContext db) : IModuleService
{
    private DbSet<ProjectModule> Set => db.Set<ProjectModule>();

    public async Task<List<ProjectModule>> GetModules(Guid projectId, CancellationToken ct = default) =>
        await Set.AsNoTracking()
            .Where(m => m.ProjectId == projectId && !m.IsDeleted)
            .Include(m => m.Division)
            .Include(m => m.EmpExecutive)
            .OrderBy(m => m.Name).ToListAsync(ct);

    public async Task<ProjectModule?> GetModule(Guid id, CancellationToken ct = default) =>
        await Set.AsNoTracking()
            .Include(m => m.Process).Include(m => m.StatusTrackers).ThenInclude(s => s.OrgWorkflowPhase)
            .Include(m => m.Resources)
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);

    public async Task<ProjectModule> CreateModule(ProjectModule module, CancellationToken ct = default)
    {
        module.IsActive = true;
        module.IsDeleted = false;
        Set.Add(module);
        await db.SaveChangesAsync(ct);
        return module;
    }

    public async Task<ProjectModule> UpdateModule(Guid id, ProjectModule module, CancellationToken ct = default)
    {
        var existing = await Set.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Module {id} not found.");
        existing.Name = module.Name;
        existing.Description = module.Description;
        existing.DivisionId = module.DivisionId;
        existing.TimeZoneId = module.TimeZoneId;
        existing.EstimatedCost = module.EstimatedCost;
        existing.EstimatedStartDate = module.EstimatedStartDate;
        existing.ApprovedCost = module.ApprovedCost;
        existing.ActualStartDate = module.ActualStartDate;
        existing.StatusRemark = module.StatusRemark;
        existing.AuditedDate = module.AuditedDate;
        existing.AuditerRemark = module.AuditerRemark;
        existing.EmpExecutiveId = module.EmpExecutiveId;
        existing.AuditedById = module.AuditedById;
        await db.SaveChangesAsync(ct);
        return existing;
    }

    public async Task<bool> DeleteModule(Guid id, CancellationToken ct = default)
    {
        var existing = await Set.FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted, ct);
        if (existing is null) return false;
        existing.IsDeleted = true;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<List<object>> GetModuleGrid(Guid projectId, CancellationToken ct = default)
    {
        var modules = await GetModules(projectId, ct);
        return modules.Select(m => m.GetGridRow()).ToList();
    }
}
