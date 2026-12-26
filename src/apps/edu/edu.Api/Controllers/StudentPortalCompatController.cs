using Edu.BAL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Edu.Api.Controllers;

[ApiController]
public class StudentPortalCompatController(IEduStudentPortalService service) : ControllerBase
{
    [HttpGet("api/student/batch")]
    public async Task<IActionResult> GetStudentBatch(CancellationToken ct)
        => Ok(await service.GetMeAsync(ct));

    [HttpGet("api/student/transaction")]
    public async Task<IActionResult> GetStudentTransaction(CancellationToken ct)
        => Ok(await service.GetReceiptsAsync(ct));

    [HttpGet("api/student-portal/org-user")]
    public async Task<IActionResult> GetStudentPortalUser(CancellationToken ct)
        => Ok(await service.GetMeAsync(ct));
}
