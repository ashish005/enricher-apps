using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for RideBookingType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/ride-booking-types")]
public class RideBookingTypeController(IEntityService<RideBookingType> service) : CrudController<RideBookingType>(service)
{
    protected override object EntityId(RideBookingType entity) => entity.Id;
}
