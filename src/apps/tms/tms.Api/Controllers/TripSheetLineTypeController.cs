using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for TripSheetLineType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/trip-sheet-line-types")]
public class TripSheetLineTypeController(IEntityService<TripSheetLineType> service) : CrudController<TripSheetLineType>(service)
{
    protected override object EntityId(TripSheetLineType entity) => entity.Id;
}
