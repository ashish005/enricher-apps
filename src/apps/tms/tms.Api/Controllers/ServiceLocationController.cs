using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for ServiceLocation (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/service-locations")]
public class ServiceLocationController(IEntityService<ServiceLocation> service) : CrudController<ServiceLocation>(service)
{
    protected override object EntityId(ServiceLocation entity) => entity.Id;
}
