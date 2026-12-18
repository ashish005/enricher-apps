using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TMS.BAL.Seed.UnitOfWork.SeedTenantDemo.Demo;
using TMS.DomainEntities.Rental;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;
public sealed partial class CatalogSeeder
{
    public async Task<Dictionary<string, ServiceLocation>> SeedServiceLocationsAsync(Guid orgId, Guid orgBranchId, CancellationToken ct = default)
    {
        var byKey = (await db.Set<ServiceLocation>()
            .Where(x => x.OrgUnitId == orgId && x.OrgBranchId == orgBranchId)
            .ToListAsync(ct))
            .ToDictionary(x => $"{x.Code}|{x.OrgBranchId}", StringComparer.OrdinalIgnoreCase);

        foreach (var def in DemoCatalog.ServiceLocations_IN)
        {
            var key = $"{def.Code}|{orgBranchId}";
            if (byKey.TryGetValue(key, out var entity))
            {
                entity.Code = def.Code;
                entity.Name = def.Name;
                entity.Address = def.Address;
                entity.City = def.City;
                entity.Phone = def.Phone;
                entity.Email = def.Email;
                entity.Latitude = def.Latitude;
                entity.Longitude = def.Longitude;
                entity.OperatingHours = def.OperatingHours;
                continue;
            }

            entity = new ServiceLocation
            {
                OrgUnitId = orgId,
                OrgBranchId = orgBranchId,
                Code = def.Code,
                Name = def.Name,
                Address = def.Address,
                City = def.City,
                Phone = def.Phone,
                Email = def.Email,
                Latitude = def.Latitude,
                Longitude = def.Longitude,
                OperatingHours = def.OperatingHours
            };
            db.Set<ServiceLocation>().Add(entity);
            byKey[key] = entity;
        }

        return byKey;
    }
}