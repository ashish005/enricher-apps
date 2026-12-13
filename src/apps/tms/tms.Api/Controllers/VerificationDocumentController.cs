using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities.Rental;

namespace Tms.Api.Controllers;

/// <summary>CRUD for VerificationDocument (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/verification-documents")]
public class VerificationDocumentController(IEntityService<VerificationDocument> service) : CrudController<VerificationDocument>(service)
{
    protected override object EntityId(VerificationDocument entity) => entity.Id;
}
