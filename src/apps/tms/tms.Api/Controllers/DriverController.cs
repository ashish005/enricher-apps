using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for Driver (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/drivers")]
public class DriverController(IEntityService<Driver> service) : CrudController<Driver>(service)
{
    protected override object EntityId(Driver entity) => entity.Id;
}
