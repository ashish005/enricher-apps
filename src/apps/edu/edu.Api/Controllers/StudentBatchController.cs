using Edu.CoreEntities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.App;
using Shared.Infra.Persistence.DbContext;

namespace Edu.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentBatchController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var items = await db.Set<StudentBatch>().AsNoTracking()
            .Include(sb => sb.Student)
            .Include(sb => sb.OrgClass)
            .Include(sb => sb.ClassSection)
            .Include(sb => sb.Course)
            .Include(sb => sb.OrgBatch)
            .Include(sb => sb.FeePlan)
            .Select(sb => new {
                sb.Id, sb.StudentId, StudentName = sb.Student.Name, RegistrationNo = sb.Student.RegistrationNo,
                sb.RollNo, sb.ApplicationFormNo, sb.EnrollmentDate,
                ClassName = sb.OrgClass.Name, SectionName = sb.ClassSection.Name,
                CourseName = sb.Course.Name, BatchName = sb.OrgBatch.Name,
                sb.FeePlanId, sb.IsActive
            })
            .ToListAsync(ct);
        return Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Entities = items, Data = new { count = items.Count, hasNext = false, hasPrevious = false } });
    }
}
