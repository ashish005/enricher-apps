using Edu.CoreEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.App;
using Shared.Infra.Persistence.DbContext;

namespace Edu.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrgSessionController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var items = await db.Set<OrgSession>().AsNoTracking()
            .OrderByDescending(x => x.StartDate)
            .Select(x => new { x.Id, x.Name, x.StartDate, x.EndDate, x.IsActive })
            .ToListAsync(ct);
        return Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Entities = items, Data = new { count = items.Count, hasNext = false, hasPrevious = false } });
    }
}
