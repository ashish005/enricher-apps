using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for TripSheetLineHead (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/trip-sheet-line-heads")]
public class TripSheetLineHeadController(IEntityService<TripSheetLineHead> service) : CrudController<TripSheetLineHead>(service)
{
    protected override object EntityId(TripSheetLineHead entity) => entity.Id;
}
