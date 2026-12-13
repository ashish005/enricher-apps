using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehiclePayout (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-payouts")]
public class VehiclePayoutController(IEntityService<VehiclePayout> service) : CrudController<VehiclePayout>(service)
{
    protected override object EntityId(VehiclePayout entity) => entity.Id;
}
