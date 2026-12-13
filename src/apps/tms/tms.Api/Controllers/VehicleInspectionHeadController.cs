using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehicleInspectionHead (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-inspection-heads")]
public class VehicleInspectionHeadController(IEntityService<VehicleInspectionHead> service) : CrudController<VehicleInspectionHead>(service)
{
    protected override object EntityId(VehicleInspectionHead entity) => entity.Id;
}
