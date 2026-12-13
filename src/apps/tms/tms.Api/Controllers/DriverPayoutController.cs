using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for DriverPayout (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/driver-payouts")]
public class DriverPayoutController(IEntityService<DriverPayout> service) : CrudController<DriverPayout>(service)
{
    protected override object EntityId(DriverPayout entity) => entity.Id;
}
