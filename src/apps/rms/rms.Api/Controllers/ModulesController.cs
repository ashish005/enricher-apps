using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BAL.Services;
using RMS.DomainEntities;
using Shared.Infra;
using Shared.App.Authorization;

namespace Rms.Api.Controllers;

[ApiController]
[Route("api/rms/modules")]
[TenantAuthorize("RMS.projects.read")]
public sealed class ModulesController(IModuleService moduleService) : ControllerBase
{
    [HttpGet("project/{projectId:guid}")]
    public async Task<IActionResult> GetByProject(Guid projectId, CancellationToken ct)
    {
        var items = await moduleService.GetModules(projectId, ct);
        return Ok(items.Select(m => m.GetGridRow()));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var item = await moduleService.GetModule(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [TenantAuthorize("RMS.projects.write")]
    public async Task<IActionResult> Create([FromBody] ProjectModule module, CancellationToken ct)
    {
        var created = await moduleService.CreateModule(module, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [TenantAuthorize("RMS.projects.write")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ProjectModule module, CancellationToken ct)
    {
        try
        {
            var updated = await moduleService.UpdateModule(id, module, ct);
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
        var deleted = await moduleService.DeleteModule(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
