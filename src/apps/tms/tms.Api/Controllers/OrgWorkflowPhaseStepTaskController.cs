using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services;
using TMS.DomainEntities;

namespace Tms.Api.Controllers;

/// <summary>CRUD for OrgWorkflowPhaseStepTask (tenant+country scoped in BAL via IEntityService).</summary>
[Route("api/org-workflow-phase-step-tasks")]
public class OrgWorkflowPhaseStepTaskController(IEntityService<OrgWorkflowPhaseStepTask> service) : CrudController<OrgWorkflowPhaseStepTask>(service)
{
    protected override object EntityId(OrgWorkflowPhaseStepTask entity) => entity.Id;
}
