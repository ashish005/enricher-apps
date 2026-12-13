using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RentalVehicle (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/rental-vehicles")]
public class RentalVehicleController(IEntityService<RentalVehicle> service) : CrudController<RentalVehicle>(service)
{
    protected override object EntityId(RentalVehicle entity) => entity.Id;
}
