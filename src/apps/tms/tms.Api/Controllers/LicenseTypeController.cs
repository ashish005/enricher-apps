using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for LicenseType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/license-types")]
public class LicenseTypeController(IEntityService<LicenseType> service) : CrudController<LicenseType>(service)
{
    protected override object EntityId(LicenseType entity) => entity.Id;
}
