using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehicleModelCountryAvailability (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-model-country-availabilities")]
public class VehicleModelCountryAvailabilityController(IEntityService<VehicleModelCountryAvailability> service) : CrudController<VehicleModelCountryAvailability>(service)
{
    protected override object EntityId(VehicleModelCountryAvailability entity) => entity.Id;
}
