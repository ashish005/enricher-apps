using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RentalPayment (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/rental-payments")]
public class RentalPaymentController(IEntityService<RentalPayment> service) : CrudController<RentalPayment>(service)
{
    protected override object EntityId(RentalPayment entity) => entity.Id;
}
