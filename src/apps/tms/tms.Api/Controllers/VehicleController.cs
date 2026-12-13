using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for Vehicle (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicles")]
public class VehicleController(IEntityService<Vehicle> service) : CrudController<Vehicle>(service)
{
    protected override object EntityId(Vehicle entity) => entity.Id;
}
