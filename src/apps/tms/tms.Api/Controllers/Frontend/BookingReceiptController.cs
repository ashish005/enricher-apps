using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services.Frontend;

namespace TMS.Api.Controllers.Frontend;

/// <summary>Approved booking-receipt trip-sheet lines.</summary>
[ApiController]
[Route("api/bookingReceipt")]
public class BookingReceiptController(ITmsFrontendReadService read) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetBookingReceiptsAsync(q, ct));
}
