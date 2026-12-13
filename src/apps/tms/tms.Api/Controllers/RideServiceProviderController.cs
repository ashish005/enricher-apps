using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RideServiceProvider (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/ride-service-providers")]
public class RideServiceProviderController(IEntityService<RideServiceProvider> service) : CrudController<RideServiceProvider>(service)
{
    protected override object EntityId(RideServiceProvider entity) => entity.Id;
}
