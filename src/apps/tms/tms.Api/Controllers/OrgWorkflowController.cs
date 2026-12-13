using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for OrgWorkflow (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/org-workflows")]
public class OrgWorkflowController(IEntityService<OrgWorkflow> service) : CrudController<OrgWorkflow>(service)
{
    protected override object EntityId(OrgWorkflow entity) => entity.Id;
}
