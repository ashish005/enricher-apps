using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RentalPlan (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/rental-plans")]
public class RentalPlanController(IEntityService<RentalPlan> service) : CrudController<RentalPlan>(service)
{
    protected override object EntityId(RentalPlan entity) => entity.Id;
}
