using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for Driver (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/drivers")]
public class DriverController(IEntityService<Driver> service) : CrudController<Driver>(service)
{
    protected override object EntityId(Driver entity) => entity.Id;
}
