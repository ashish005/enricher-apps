using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RideBooking (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/ride-bookings")]
public class RideBookingController(IEntityService<RideBooking> service) : CrudController<RideBooking>(service)
{
    protected override object EntityId(RideBooking entity) => entity.Id;
}
