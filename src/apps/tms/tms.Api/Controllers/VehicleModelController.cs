using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehicleModel (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-models")]
public class VehicleModelController(IEntityService<VehicleModel> service) : CrudController<VehicleModel>(service)
{
    protected override object EntityId(VehicleModel entity) => entity.Id;
}
