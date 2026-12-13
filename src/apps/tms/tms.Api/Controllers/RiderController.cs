using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for Rider (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/riders")]
public class RiderController(IEntityService<Rider> service) : CrudController<Rider>(service)
{
    protected override object EntityId(Rider entity) => entity.Id;
}
