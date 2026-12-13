using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RentalAgreement (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/rental-agreements")]
public class RentalAgreementController(IEntityService<RentalAgreement> service) : CrudController<RentalAgreement>(service)
{
    protected override object EntityId(RentalAgreement entity) => entity.Id;
}
