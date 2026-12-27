using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BAL.Services;
using RMS.DomainEntities;
using Shared.Infra;

namespace Rms.Api.Controllers;

[ApiController]
[Route("api/rms/lookups")]
[Authorize]
public sealed class LookupsController(ILookupService lookupService) : ControllerBase
{
    [HttpGet("project-types")]
    public async Task<IActionResult> ProjectTypes(CancellationToken ct) => Ok(await lookupService.GetProjectTypes(ct));

    [HttpGet("project-categories")]
    public async Task<IActionResult> ProjectCategories(CancellationToken ct) => Ok(await lookupService.GetProjectCategories(ct));

    [HttpGet("project-divisions")]
    public async Task<IActionResult> ProjectDivisions(CancellationToken ct) => Ok(await lookupService.GetProjectDivisions(ct));

    [HttpGet("project-billing-types")]
    public async Task<IActionResult> ProjectBillingTypes(CancellationToken ct) => Ok(await lookupService.GetProjectBillingTypes(ct));

    [HttpGet("project-resource-types")]
    public async Task<IActionResult> ProjectResourceTypes(CancellationToken ct) => Ok(await lookupService.GetProjectResourceTypes(ct));

    [HttpGet("workflows")]
    public async Task<IActionResult> Workflows(CancellationToken ct) => Ok(await lookupService.GetWorkflows(ct));

    [HttpGet("workflow-phases")]
    public async Task<IActionResult> WorkflowPhases([FromQuery] int? workflowId, CancellationToken ct)
        => Ok(await lookupService.GetWorkflowPhases(workflowId, ct));
}
