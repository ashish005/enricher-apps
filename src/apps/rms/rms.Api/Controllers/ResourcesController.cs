using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BAL.Services;
using RMS.DomainEntities;
using Shared.Infra;

namespace Rms.Api.Controllers;

[ApiController]
[Route("api/rms/resources")]
[Authorize]
public sealed class ResourcesController(
    IResourceService resourceService,
    ITenantContext tenant) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] Guid? moduleId, CancellationToken ct)
    {
        if (tenant.Permissions.Count > 0 && !tenant.HasPermission("RMS.projects.read"))
            return Forbid();
        var items = await resourceService.GetResources(moduleId, ct);
        return Ok(items.Select(r => r.GetGridRow()));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var item = await resourceService.GetResource(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProjectResource resource, CancellationToken ct)
    {
        if (tenant.Permissions.Count > 0 && !tenant.HasPermission("RMS.projects.write"))
            return Forbid();
        var created = await resourceService.CreateResource(resource, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ProjectResource resource, CancellationToken ct)
    {
        if (tenant.Permissions.Count > 0 && !tenant.HasPermission("RMS.projects.write"))
            return Forbid();
        try
        {
            var updated = await resourceService.UpdateResource(id, resource, ct);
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
        var deleted = await resourceService.DeleteResource(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
