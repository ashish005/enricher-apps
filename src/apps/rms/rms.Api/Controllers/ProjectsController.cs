using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RMS.BAL.Services;
using RMS.DomainEntities;
using Shared.Infra;

namespace Rms.Api.Controllers;

/// <summary>
/// Project management (real-estate / construction projects).
/// Accounting (vouchers/invoices/payments) lives in enricher-ai-extension; RMS stores only external refs.
/// </summary>
[ApiController]
[Route("api/rms/projects")]
[Authorize]
public sealed class ProjectsController(
    IProjectService projectService,
    ITenantContext tenant) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, CancellationToken ct)
    {
        if (tenant.Permissions.Count > 0 && !tenant.HasPermission("RMS.projects.read"))
            return Forbid();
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
    public async Task<IActionResult> Create([FromBody] Project project, CancellationToken ct)
    {
        if (tenant.Permissions.Count > 0 && !tenant.HasPermission("RMS.projects.write"))
            return Forbid();
        var created = await projectService.CreateProject(project, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Project project, CancellationToken ct)
    {
        if (tenant.Permissions.Count > 0 && !tenant.HasPermission("RMS.projects.write"))
            return Forbid();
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
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        if (tenant.Permissions.Count > 0 && !tenant.HasPermission("RMS.projects.write"))
            return Forbid();
        var deleted = await projectService.DeleteProject(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
