using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for VehiclePayoutPlanHead (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-payout-plan-heads")]
public class VehiclePayoutPlanHeadController(IEntityService<VehiclePayoutPlanHead> service) : CrudController<VehiclePayoutPlanHead>(service)
{
    protected override object EntityId(VehiclePayoutPlanHead entity) => entity.Id;
}
