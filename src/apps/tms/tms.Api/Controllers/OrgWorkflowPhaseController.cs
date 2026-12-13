using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for OrgWorkflowPhase (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/org-workflow-phases")]
public class OrgWorkflowPhaseController(IEntityService<OrgWorkflowPhase> service) : CrudController<OrgWorkflowPhase>(service)
{
    protected override object EntityId(OrgWorkflowPhase entity) => entity.Id;
}
