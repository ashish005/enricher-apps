using Edu.CoreEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.App;
using Shared.Infra.Persistence.DbContext;

namespace Edu.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var items = await db.Set<Student>().AsNoTracking()
            .Select(s => new {
                s.Id, s.RegistrationNo, s.Name, s.FName, s.LName, s.DOB, s.Phone, s.Email,
                s.RegistrationDate, s.ExternalSubject, s.IsActive
            })
            .ToListAsync(ct);
        return Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Entities = items, Data = new { count = items.Count, hasNext = false, hasPrevious = false } });
    }

    [HttpGet("{studentId:guid}")]
    public async Task<IActionResult> GetById(Guid studentId, CancellationToken ct)
    {
        var s = await db.Set<Student>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == studentId, ct);
        if (s is null) return Ok(new RequestResponse { IsSuccess = false, Message = "Not found" });
        return Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = new {
            s.Id, s.RegistrationNo, s.Name, s.FName, s.LName, s.DOB, s.Phone, s.Email,
            s.RegistrationDate, s.ExternalSubject, s.IsActive
        }});
    }
}
