using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehicleManufacturer (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-manufacturers")]
public class VehicleManufacturerController(IEntityService<VehicleManufacturer> service) : CrudController<VehicleManufacturer>(service)
{
    protected override object EntityId(VehicleManufacturer entity) => entity.Id;
}
