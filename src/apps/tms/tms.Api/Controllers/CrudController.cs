using Microsoft.AspNetCore.Mvc;
using Shared.Core.Domains;
using Tms.BAL.Services;

namespace Tms.Api.Controllers;

/// <summary>
/// Shared CRUD endpoints over <see cref="IEntityService{T}"/> (DRY): list/get/create/
/// update/soft-delete with tenant+country scoping enforced in BAL. Lifecycle-sensitive
/// entities override or add actions in their derived controllers (Phase 6.2).
/// </summary>
[ApiController]
public abstract class CrudController<T>(IEntityService<T> service) : ControllerBase where T : OrgEntityAudit
{
    protected IEntityService<T> Service { get; } = service;

    [HttpGet]
    public virtual async Task<ActionResult<List<T>>> GetAll(CancellationToken ct)
        => Ok(await Service.ListAsync(ct));

    [HttpGet("{id}")]
    public virtual async Task<ActionResult<T>> GetById(string id, CancellationToken ct)
    {
        var entity = await Service.GetAsync(ParseId(id), ct);
        return entity is null ? NotFound() : Ok(entity);
    }

    [HttpPost]
    public virtual async Task<ActionResult<T>> Create([FromBody] T entity, CancellationToken ct)
    {
        try
        {
            return CreatedAtAction(nameof(GetById), new { id = EntityId(entity) }, await Service.CreateAsync(entity, ct));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public virtual async Task<ActionResult<T>> Update(string id, [FromBody] T payload, CancellationToken ct)
    {
        try
        {
            var updated = await Service.UpdateAsync(ParseId(id), payload, ct);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> Delete(string id, CancellationToken ct)
        => await Service.SoftDeleteAsync(ParseId(id), ct) ? NoContent() : NotFound();

    protected static object ParseId(string id)
        => Guid.TryParse(id, out var g) ? g : int.Parse(id);

    /// <summary>Boxed primary key for CreatedAtAction routing.</summary>
    protected abstract object EntityId(T entity);
}
