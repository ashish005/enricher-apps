using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RMS.DomainEntities;

namespace RMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, ProjectBillingType>> SeedProjectBillingTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        var query = db.Set<ProjectBillingType>().Where(x => x.OrgUnitId == orgId && x.Code != null);
        var rows = await query.ToListAsync(ct);
        var byCode = rows.ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        var defs = new (string Code, string Name)[]
        {
            ("FIXED_PRICE", "Fixed Price"),
            ("TIME_MATERIALS", "Time & Materials"),
            ("COST_PLUS", "Cost Plus"),
            ("UNIT_PRICE", "Unit Price"),
        };

        foreach (var (code, name) in defs)
        {
            if (byCode.TryGetValue(code, out var entity))
            {
                entity.Code = code;
                entity.Name = name;
                continue;
            }

            entity = new ProjectBillingType { Code = code, Name = name, IsActive = true, IsDeleted = false, CreatedBy = Guid.Empty, CreatedDate = DateTimeOffset.UtcNow };
            db.Set<ProjectBillingType>().Add(entity);
            byCode[entity.Code!] = entity;
        }

        return byCode;
    }
}
