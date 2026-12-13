using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehiclePayoutHead (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-payout-heads")]
public class VehiclePayoutHeadController(IEntityService<VehiclePayoutHead> service) : CrudController<VehiclePayoutHead>(service)
{
    protected override object EntityId(VehiclePayoutHead entity) => entity.Id;
}
