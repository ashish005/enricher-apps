using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for DriverPayoutDetail (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/driver-payout-details")]
public class DriverPayoutDetailController(IEntityService<DriverPayoutDetail> service) : CrudController<DriverPayoutDetail>(service)
{
    protected override object EntityId(DriverPayoutDetail entity) => entity.Id;
}
