using Edu.BAL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Edu.Api.Controllers;

[ApiController]
[Route("api/edu/students/me")]
public class EduStudentPortalController(IEduStudentPortalService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMe(CancellationToken ct)
        => Ok(await service.GetMeAsync(ct));

    [HttpGet("challans")]
    public async Task<IActionResult> GetChallans(CancellationToken ct)
        => Ok(await service.GetChallansAsync(ct));

    [HttpGet("challans/{id:int}")]
    public async Task<IActionResult> GetChallan(int id, CancellationToken ct)
        => Ok(await service.GetChallanAsync(id, ct));

    [HttpGet("challans/{id:int}/print")]
    public async Task<IActionResult> PrintChallan(int id, CancellationToken ct)
        => Ok(await service.GetChallanAsync(id, ct));

    [HttpPost("challans/{id:int}/receipts")]
    public async Task<IActionResult> CreateReceipt(int id, [FromBody] CreateReceiptRequest request, CancellationToken ct)
        => Ok(await service.CreateReceiptAsync(id, request, ct));

    [HttpGet("receipts")]
    public async Task<IActionResult> GetReceipts(CancellationToken ct)
        => Ok(await service.GetReceiptsAsync(ct));

    [HttpGet("fee-schedules")]
    public async Task<IActionResult> GetFeeSchedules(CancellationToken ct)
        => Ok(await service.GetFeeSchedulesAsync(ct));

    [HttpGet("fee-reminders")]
    public async Task<IActionResult> GetFeeReminders(CancellationToken ct)
        => Ok(await service.GetFeeRemindersAsync(ct));

    [HttpGet("transport")]
    public async Task<IActionResult> GetTransport(CancellationToken ct)
        => Ok(await service.GetTransportAsync(ct));

    [HttpGet("academics")]
    public async Task<IActionResult> GetAcademics(CancellationToken ct)
        => Ok(await service.GetAcademicsAsync(ct));

    [HttpGet("notices")]
    public async Task<IActionResult> GetNotices(CancellationToken ct)
        => Ok(await service.GetNoticesAsync(ct));
}
