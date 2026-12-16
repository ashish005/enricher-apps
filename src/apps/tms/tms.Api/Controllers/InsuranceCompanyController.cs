using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Api.Controllers;

/// <summary>CRUD for InsuranceCompany (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/insurance-companies")]
public class InsuranceCompanyController(IEntityService<InsuranceCompany> service) : CrudController<InsuranceCompany>(service)
{
    protected override object EntityId(InsuranceCompany entity) => entity.Id;
}
