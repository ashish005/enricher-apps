using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for TripSheet (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/trip-sheets")]
public class TripSheetController(IEntityService<TripSheet> service) : CrudController<TripSheet>(service)
{
    protected override object EntityId(TripSheet entity) => entity.Id;
}
