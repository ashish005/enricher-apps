using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RMS.BAL.Services;
using RMS.DomainEntities;
using Shared.Infra;
using Shared.App.Authorization;

namespace Rms.Api.Controllers;

/// <summary>
/// Project management (real-estate / construction projects).
/// Accounting (vouchers/invoices/payments) lives in enricher-ai-extension; RMS stores only external refs.
/// </summary>
[ApiController]
[Route("api/rms/projects")]
[TenantAuthorize("RMS.projects.read")]
public sealed class ProjectsController(IProjectService projectService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, CancellationToken ct)
    {
        var items = await projectService.GetProjects(search, ct);
        return Ok(items.Select(p => p.GetGridRow()));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var item = await projectService.GetProject(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [TenantAuthorize("RMS.projects.write")]
    public async Task<IActionResult> Create([FromBody] Project project, CancellationToken ct)
    {
        var created = await projectService.CreateProject(project, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [TenantAuthorize("RMS.projects.write")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Project project, CancellationToken ct)
    {
        try
        {
            var updated = await projectService.UpdateProject(id, project, ct);
            return Ok(updated);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:guid}")]
    [TenantAuthorize("RMS.projects.write")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await projectService.DeleteProject(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
