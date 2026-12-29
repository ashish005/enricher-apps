using Microsoft.AspNetCore.Mvc;
using Shared.Infra;
using TMS.DomainEntities.Rental;
using TMS.BAL.Services;

namespace TMS.Api.Controllers;

/// <summary>
/// Rental payment reads + the single staff mutation: recording a cash settlement
/// (permission-gated when role claims are present). Online/EnricherAiPay execution,
/// confirmation polling and voucher sync run in the payment-sync worker; amounts,
/// types and references are never client-editable.
/// </summary>
[ApiController]
[Route("api/rental-payments")]
public class RentalPaymentsController(
    IEntityService<RentalPayment> service, IPaymentService payments, ITenantContextService tenantContextService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RentalPayment>>> GetAll(CancellationToken ct)
        => Ok(await service.ListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RentalPayment>> GetById(int id, CancellationToken ct)
    {
        var payment = await service.GetAsync(id, ct);
        return payment is null ? NotFound() : Ok(payment);
    }

    [HttpPost("{id:int}/record-cash")]
    public async Task<ActionResult<RentalPayment>> RecordCash(int id, CancellationToken ct)
    {
        if (tenantContextService.ForbiddenAccess("TMS.payments.record"))
            return Forbid();
        try { return Ok(await payments.RecordCashAsync(id, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }
}
