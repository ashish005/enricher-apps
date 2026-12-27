using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RMS.DomainEntities;

namespace RMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, OrgWorkflow>> SeedOrgWorkflowsAsync(Guid orgId, Guid orgBranchId, CancellationToken ct = default)
    {
        var query = db.Set<OrgWorkflow>().Where(x => x.OrgUnitId == orgId && x.Code != null);
        var rows = await query.ToListAsync(ct);
        var byCode = rows.ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        if (!byCode.TryGetValue("DEFAULT", out var workflow))
        {
            workflow = new OrgWorkflow
            {
                Name = "Default Project Workflow",
                Code = "DEFAULT",
                Description = "Standard project lifecycle: Initiation -> Planning -> Execution -> Monitor -> Closure",
                IsActive = true,
                IsDeleted = false,
                CreatedBy = Guid.Empty,
                CreatedDate = DateTimeOffset.UtcNow,
            };
            db.Set<OrgWorkflow>().Add(workflow);
            byCode[workflow.Code!] = workflow;
        }

        return byCode;
    }
}
