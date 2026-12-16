using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for VehicleOperator (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-operators")]
public class VehicleOperatorController(IEntityService<VehicleOperator> service) : CrudController<VehicleOperator>(service)
{
    protected override object EntityId(VehicleOperator entity) => entity.Id;
}
