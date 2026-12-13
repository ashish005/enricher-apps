using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VehiclePayoutPlan (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/vehicle-payout-plans")]
public class VehiclePayoutPlanController(IEntityService<VehiclePayoutPlan> service) : CrudController<VehiclePayoutPlan>(service)
{
    protected override object EntityId(VehiclePayoutPlan entity) => entity.Id;
}
