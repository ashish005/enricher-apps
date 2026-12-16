using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for DriverPayoutPlan (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/driver-payout-plans")]
public class DriverPayoutPlanController(IEntityService<DriverPayoutPlan> service) : CrudController<DriverPayoutPlan>(service)
{
    protected override object EntityId(DriverPayoutPlan entity) => entity.Id;
}
