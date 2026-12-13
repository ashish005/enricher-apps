using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RenterReferral (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/renter-referrals")]
public class RenterReferralController(IEntityService<RenterReferral> service) : CrudController<RenterReferral>(service)
{
    protected override object EntityId(RenterReferral entity) => entity.Id;
}
