using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for TransportShift (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/transport-shifts")]
public class TransportShiftController(IEntityService<TransportShift> service) : CrudController<TransportShift>(service)
{
    protected override object EntityId(TransportShift entity) => entity.Id;
}
