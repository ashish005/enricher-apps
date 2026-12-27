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

public interface IDashboardService
{
    Task<object> GetSummary(CancellationToken ct = default);
    Task<List<object>> GetRecentProjects(int take, CancellationToken ct = default);
}

public sealed class DashboardService(IAppDbContext db, ITenantContext tenant) : IDashboardService
{
    public async Task<object> GetSummary(CancellationToken ct = default)
    {
        var orgId = tenant.OrgId!.Value;
        var projects = await db.Set<Project>().AsNoTracking()
            .Where(p => p.OrgUnitId == orgId && !p.IsDeleted)
            .Include(p => p.Modules).ThenInclude(m => m.StatusTrackers).ThenInclude(s => s.OrgWorkflowPhase)
            .ToListAsync(ct);

        var total = projects.Count;
        var active = projects.Count(p => !p.EndDate.HasValue || p.EndDate > DateTimeOffset.UtcNow);
        var closed = projects.Count(p => p.EndDate.HasValue && p.EndDate <= DateTimeOffset.UtcNow);
        var expectedCost = projects.Sum(p => p.ExpectedCost);
        var approvedAmount = projects.Sum(p => p.ApprovedAmount);

        var phases = projects
            .SelectMany(p => p.Modules.SelectMany(m => m.StatusTrackers))
            .GroupBy(s => s.OrgWorkflowPhase?.Name ?? "Unknown")
            .Select(g => new { Phase = g.Key, Count = g.Count() })
            .ToList();

        return new
        {
            TotalProjects = total,
            ActiveProjects = active,
            ClosedProjects = closed,
            ExpectedCost = expectedCost,
            ApprovedAmount = approvedAmount,
            Phases = phases,
            GeneratedAt = DateTimeOffset.UtcNow
        };
    }

    public async Task<List<object>> GetRecentProjects(int take, CancellationToken ct = default)
    {
        var orgId = tenant.OrgId!.Value;
        var projects = await db.Set<Project>().AsNoTracking()
            .Where(p => p.OrgUnitId == orgId && !p.IsDeleted)
            .Include(p => p.Customer)
            .Include(p => p.ProjectType)
            .Include(p => p.Division)
            .OrderByDescending(p => p.CreatedDate)
            .Take(take)
            .ToListAsync(ct);
        return projects.Select(p => new
        {
            p.Id,
            p.Name,
            p.Code,
            p.ExpectedCost,
            p.ApprovedAmount,
            p.CurrencyCode,
            p.StartDate,
            p.EndDate,
            Customer = p.Customer?.Name,
            ProjectType = p.ProjectType?.Name,
            Division = p.Division?.Name
        }).ToList<object>();
    }
}
