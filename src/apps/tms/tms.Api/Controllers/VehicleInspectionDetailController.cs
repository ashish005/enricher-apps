using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehicleInspectionDetail (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-inspection-details")]
public class VehicleInspectionDetailController(IEntityService<VehicleInspectionDetail> service) : CrudController<VehicleInspectionDetail>(service)
{
    protected override object EntityId(VehicleInspectionDetail entity) => entity.Id;
}
