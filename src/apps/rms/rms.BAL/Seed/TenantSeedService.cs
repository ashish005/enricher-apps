using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Services;
using RMS.DomainEntities;

namespace RMS.BAL.Services;

public sealed partial class SeedTenantService(
    IAppDbContext db,
    ITenantContext tenantContext,
    ITimeZoneService clock,
    ILogger<SeedTenantService> logger,
    IConfiguration configuration) : global::ISeedTenantService
{
    public async Task SeedTenantAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        logger.LogInformation("RMS seed started for org {OrgId} branch {BranchId}", request.OrgId, request.OrgBranchId);

        // Set tenant context so AuditInterceptor populates OrgUnitId/OrgBranchId automatically.
        if (!tenantContext.IsInitialized)
            tenantContext.SetSystemForTenantContext(request.OrgId, request.OrgBranchId, RoboUser.UserId);

        var orgId = request.OrgId;
        var branchId = request.OrgBranchId;

        // Default workflow + phases
        await SeedDefaultWorkflowAsync(orgId, branchId, ct);

        logger.LogInformation("RMS seed completed for org {OrgId} branch {BranchId}", request.OrgId, request.OrgBranchId);
    }

    private async Task SeedDefaultWorkflowAsync(Guid orgId, Guid branchId, CancellationToken ct)
    {
        var exists = await db.Set<OrgWorkflow>().AnyAsync(w => w.OrgUnitId == orgId && w.Code == "DEFAULT", ct);
        if (exists) return;

        var workflow = new OrgWorkflow
        {
            Id = 0,
            Name = "Default Project Workflow",
            Code = "DEFAULT",
            Description = "Standard project lifecycle: Initiation -> Planning -> Execution -> Monitor -> Closure",
            IsActive = true,
            IsDeleted = false,
            CreatedBy = Guid.Empty,
            CreatedDate = DateTimeOffset.UtcNow,
        };
        db.Set<OrgWorkflow>().Add(workflow);
        await db.SaveChangesAsync(ct);

        var phases = new (string Name, string Code, int Sort, string Group, bool Initial, bool Terminal)[]
        {
            ("Project Initiation", "project_initiation", 1, "lead", true, false),
            ("Project Quote", "project_quote", 2, "quote", false, false),
            ("Project Planning", "project_planning", 3, "project", false, false),
            ("Project Execution", "project_execution", 4, "project", false, false),
            ("Project Monitor", "project_monitor", 5, "project", false, false),
            ("Project Closure", "project_closure", 6, "project", false, true),
        };

        foreach (var (name, code, sort, group, initial, terminal) in phases)
        {
            db.Set<OrgWorkflowPhase>().Add(new OrgWorkflowPhase
            {
                Id = 0,
                OrgWorkflowId = workflow.Id,
                Name = name,
                Code = code,
                SortOrder = sort,
                StatusGroup = group,
                IsInitial = initial,
                IsTerminal = terminal,
                CreatedBy = Guid.Empty,
                CreatedDate = DateTimeOffset.UtcNow,
            });
        }
        await db.SaveChangesAsync(ct);
    }
}
