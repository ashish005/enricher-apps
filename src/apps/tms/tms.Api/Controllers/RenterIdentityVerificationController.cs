using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for RenterIdentityVerification (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/renter-identity-verifications")]
public class RenterIdentityVerificationController(IEntityService<RenterIdentityVerification> service) : CrudController<RenterIdentityVerification>(service)
{
    protected override object EntityId(RenterIdentityVerification entity) => entity.Id;
}
