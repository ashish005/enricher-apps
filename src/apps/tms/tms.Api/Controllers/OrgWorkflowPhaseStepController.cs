using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for OrgWorkflowPhaseStep (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/org-workflow-phase-steps")]
public class OrgWorkflowPhaseStepController(IEntityService<OrgWorkflowPhaseStep> service) : CrudController<OrgWorkflowPhaseStep>(service)
{
    protected override object EntityId(OrgWorkflowPhaseStep entity) => entity.Id;
}
