using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RMS.DomainEntities;

namespace RMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, ProjectResourceType>> SeedProjectResourceTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        var query = db.Set<ProjectResourceType>().Where(x => x.OrgUnitId == orgId && x.Code != null);
        var rows = await query.ToListAsync(ct);
        var byCode = rows.ToDictionary(x => x.Code!, StringComparer.OrdinalIgnoreCase);

        var defs = new (string Code, string Name)[]
        {
            ("LABOR", "Labor"),
            ("MATERIAL", "Material"),
            ("EQUIPMENT", "Equipment"),
            ("SUBCONTRACTOR", "Subcontractor"),
            ("OVERHEAD", "Overhead"),
        };

        foreach (var (code, name) in defs)
        {
            if (byCode.TryGetValue(code, out var entity))
            {
                entity.Code = code;
                entity.Name = name;
                continue;
            }

            entity = new ProjectResourceType { Code = code, Name = name, IsActive = true, IsDeleted = false, CreatedBy = Guid.Empty, CreatedDate = DateTimeOffset.UtcNow };
            db.Set<ProjectResourceType>().Add(entity);
            byCode[entity.Code!] = entity;
        }

        return byCode;
    }
}
