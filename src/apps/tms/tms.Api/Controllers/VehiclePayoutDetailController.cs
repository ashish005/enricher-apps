using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehiclePayoutDetail (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-payout-details")]
public class VehiclePayoutDetailController(IEntityService<VehiclePayoutDetail> service) : CrudController<VehiclePayoutDetail>(service)
{
    protected override object EntityId(VehiclePayoutDetail entity) => entity.Id;
}
