using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for InsuranceType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/insurance-types")]
public class InsuranceTypeController(IEntityService<InsuranceType> service) : CrudController<InsuranceType>(service)
{
    protected override object EntityId(InsuranceType entity) => entity.Id;
}
