using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for VehicleAssignment (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-assignments")]
public class VehicleAssignmentController(IEntityService<VehicleAssignment> service) : CrudController<VehicleAssignment>(service)
{
    protected override object EntityId(VehicleAssignment entity) => entity.Id;
}
