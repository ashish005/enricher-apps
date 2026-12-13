using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RentalVehicleModel (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/rental-vehicle-models")]
public class RentalVehicleModelController(IEntityService<RentalVehicleModel> service) : CrudController<RentalVehicleModel>(service)
{
    protected override object EntityId(RentalVehicleModel entity) => entity.Id;
}
