using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehicleInspection (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-inspections")]
public class VehicleInspectionController(IEntityService<VehicleInspection> service) : CrudController<VehicleInspection>(service)
{
    protected override object EntityId(VehicleInspection entity) => entity.Id;
}
