using Edu.CoreEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.App;
using Shared.Infra.Persistence.DbContext;

namespace Edu.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FeeController(IAppDbContext db) : ControllerBase
{
    [HttpGet("student")]
    public async Task<IActionResult> GetStudentFeeView([FromQuery] Guid? studentId, CancellationToken ct)
    {
        var query = db.Set<StudentBatch>().AsNoTracking()
            .Include(sb => sb.Student)
            .Include(sb => sb.OrgClass)
            .Include(sb => sb.ClassSection)
            .Include(sb => sb.Course)
            .Include(sb => sb.OrgBatch)
            .Include(sb => sb.FeePlan)
            .AsQueryable();

        if (studentId.HasValue) query = query.Where(sb => sb.StudentId == studentId.Value);

        var items = await query.Select(sb => new {
            sb.Id, sb.StudentId, StudentName = sb.Student.Name, sb.Student.RegistrationNo,
            sb.RollNo, ClassName = sb.OrgClass.Name, SectionName = sb.ClassSection.Name,
            CourseName = sb.Course.Name, BatchName = sb.OrgBatch.Name,
            sb.FeePlanId, sb.IsActive
        }).ToListAsync(ct);

        return Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Entities = items, Data = new { count = items.Count, hasNext = false, hasPrevious = false } });
    }
}
