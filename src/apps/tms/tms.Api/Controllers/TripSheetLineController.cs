using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for TripSheetLine (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/trip-sheet-lines")]
public class TripSheetLineController(IEntityService<TripSheetLine> service) : CrudController<TripSheetLine>(service)
{
    protected override object EntityId(TripSheetLine entity) => entity.Id;
}
