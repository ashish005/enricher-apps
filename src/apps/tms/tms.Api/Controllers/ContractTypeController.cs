using Microsoft.AspNetCore.Mvc;
using Shared.Core;
using TMS.Api.Controllers;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for ContractType (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/contract-types")]
public class ContractTypeController(IEntityService<ContractType> service) : CrudController<ContractType>(service)
{
    protected override object EntityId(ContractType entity) => entity.Id;
}
