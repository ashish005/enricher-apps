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

public interface IProcessService
{
    Task<List<ProjectProcess>> GetProcesses(Guid moduleId, CancellationToken ct = default);
    Task<ProjectProcess?> GetProcess(int id, CancellationToken ct = default);
    Task<ProjectProcess> CreateProcess(ProjectProcess process, CancellationToken ct = default);
    Task<ProjectProcess> UpdateProcess(int id, ProjectProcess process, CancellationToken ct = default);
    Task<bool> DeleteProcess(int id, CancellationToken ct = default);
    Task<bool> StartProcess(int id, CancellationToken ct = default);
    Task<bool> CompleteProcess(int id, CancellationToken ct = default);
}

public sealed class ProcessService(IAppDbContext db, ITenantContext tenant) : IProcessService
{
    private DbSet<ProjectProcess> Set => db.Set<ProjectProcess>();

    public async Task<List<ProjectProcess>> GetProcesses(Guid moduleId, CancellationToken ct = default) =>
        await Set.AsNoTracking()
            .Where(p => p.ModuleId == moduleId && p.OrgUnitId == tenant.OrgId!.Value && !p.IsDeleted)
            .OrderBy(p => p.SortOrder ?? 0).ToListAsync(ct);

    public async Task<ProjectProcess?> GetProcess(int id, CancellationToken ct = default) =>
        await Set.AsNoTracking()
            .Include(p => p.Tasks).Include(p => p.Children).Include(p => p.EmployeeUser)
            .FirstOrDefaultAsync(p => p.Id == id && p.OrgUnitId == tenant.OrgId!.Value && !p.IsDeleted, ct);

    public async Task<ProjectProcess> CreateProcess(ProjectProcess process, CancellationToken ct = default)
    {
        process.CreatedBy = tenant.UserId;
        process.CreatedDate = DateTimeOffset.UtcNow;
        process.IsActive = true;
        process.IsDeleted = false;
        Set.Add(process);
        await db.SaveChangesAsync(ct);
        return process;
    }

    public async Task<ProjectProcess> UpdateProcess(int id, ProjectProcess process, CancellationToken ct = default)
    {
        var existing = await Set.FirstOrDefaultAsync(p => p.Id == id && p.OrgUnitId == tenant.OrgId!.Value && !p.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Process {id} not found.");
        existing.Name = process.Name;
        existing.Description = process.Description;
        existing.ProcessStartDate = process.ProcessStartDate;
        existing.ProcessEndDate = process.ProcessEndDate;
        existing.ParentId = process.ParentId;
        existing.SortOrder = process.SortOrder;
        existing.EmployeeUserId = process.EmployeeUserId;
        existing.OrgWorkflowPhaseId = process.OrgWorkflowPhaseId;
        existing.ModifiedBy = tenant.UserId;
        existing.ModifiedDate = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return existing;
    }

    public async Task<bool> DeleteProcess(int id, CancellationToken ct = default)
    {
        var existing = await Set.FirstOrDefaultAsync(p => p.Id == id && p.OrgUnitId == tenant.OrgId!.Value && !p.IsDeleted, ct);
        if (existing is null) return false;
        existing.IsDeleted = true;
        existing.ModifiedBy = tenant.UserId;
        existing.ModifiedDate = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> StartProcess(int id, CancellationToken ct = default)
    {
        var existing = await Set.FirstOrDefaultAsync(p => p.Id == id && p.OrgUnitId == tenant.OrgId!.Value && !p.IsDeleted, ct);
        if (existing is null) return false;
        existing.ProcessStartDate ??= DateTime.UtcNow;
        existing.ModifiedBy = tenant.UserId;
        existing.ModifiedDate = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> CompleteProcess(int id, CancellationToken ct = default)
    {
        var existing = await Set.FirstOrDefaultAsync(p => p.Id == id && p.OrgUnitId == tenant.OrgId!.Value && !p.IsDeleted, ct);
        if (existing is null) return false;
        existing.ProcessEndDate ??= DateTime.UtcNow;
        existing.ModifiedBy = tenant.UserId;
        existing.ModifiedDate = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return true;
    }
}
