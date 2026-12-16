using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for DriverPayoutHead (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/driver-payout-heads")]
public class DriverPayoutHeadController(IEntityService<DriverPayoutHead> service) : CrudController<DriverPayoutHead>(service)
{
    protected override object EntityId(DriverPayoutHead entity) => entity.Id;
}
