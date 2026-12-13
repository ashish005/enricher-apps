using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehicleType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-types")]
public class VehicleTypeController(IEntityService<VehicleType> service) : CrudController<VehicleType>(service)
{
    protected override object EntityId(VehicleType entity) => entity.Id;
}
