using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RentalDamage (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/rental-damages")]
public class RentalDamageController(IEntityService<RentalDamage> service) : CrudController<RentalDamage>(service)
{
    protected override object EntityId(RentalDamage entity) => entity.Id;
}
