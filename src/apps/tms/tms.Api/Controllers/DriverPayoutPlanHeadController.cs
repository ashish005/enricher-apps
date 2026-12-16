using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for DriverPayoutPlanHead (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/driver-payout-plan-heads")]
public class DriverPayoutPlanHeadController(IEntityService<DriverPayoutPlanHead> service) : CrudController<DriverPayoutPlanHead>(service)
{
    protected override object EntityId(DriverPayoutPlanHead entity) => entity.Id;
}
