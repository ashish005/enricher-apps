using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RenterActivity (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/renter-activities")]
public class RenterActivityController(IEntityService<RenterActivity> service) : CrudController<RenterActivity>(service)
{
    protected override object EntityId(RenterActivity entity) => entity.Id;
}
