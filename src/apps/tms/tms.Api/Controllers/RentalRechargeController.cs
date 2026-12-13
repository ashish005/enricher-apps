using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RentalRecharge (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/rental-recharges")]
public class RentalRechargeController(IEntityService<RentalRecharge> service) : CrudController<RentalRecharge>(service)
{
    protected override object EntityId(RentalRecharge entity) => entity.Id;
}
