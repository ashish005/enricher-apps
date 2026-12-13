using Microsoft.AspNetCore.Mvc;
using TMS.DomainEntities.Rental;
using Tms.BAL.Services;

namespace Tms.Api.Controllers;

public sealed record TerminateAgreementRequest(string? Reason = null);

/// <summary>
/// Rental agreement lifecycle endpoints (the only agreement mutations): create
/// (Pending), activate (identity gate + allotment + deposit), complete (odometer +
/// excess mileage), terminate (early-termination fee + installment cancellation),
/// recharges (extension purchases) and damage reporting/waiver. Reads are tenant/
/// branch scoped in BAL. Payments, refunds, late fees and lease installments are
/// created/settled by workers — never through this controller.
/// </summary>
[ApiController]
[Route("api/rental-agreements")]
public class RentalAgreementsController(IEntityService<RentalAgreement> service, IRentalService rental) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RentalAgreement>>> GetAll(CancellationToken ct)
        => Ok(await service.ListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RentalAgreement>> GetById(int id, CancellationToken ct)
    {
        var agreement = await service.GetAsync(id, ct);
        return agreement is null ? NotFound() : Ok(agreement);
    }

    [HttpPost]
    public async Task<ActionResult<RentalAgreement>> Create([FromBody] CreateAgreementRequest request, CancellationToken ct)
    {
        try { return Ok(await rental.CreateAgreementAsync(request, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("{id:int}/activate")]
    public async Task<ActionResult<RentalAgreement>> Activate(int id, [FromBody] ActivateAgreementRequest request, CancellationToken ct)
    {
        try { return Ok(await rental.ActivateAsync(id, request, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("{id:int}/complete")]
    public async Task<ActionResult<RentalAgreement>> Complete(int id, [FromBody] CompleteAgreementRequest request, CancellationToken ct)
    {
        try { return Ok(await rental.CompleteAsync(id, request, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("{id:int}/terminate")]
    public async Task<ActionResult<RentalAgreement>> Terminate(int id, [FromBody] TerminateAgreementRequest request, CancellationToken ct)
    {
        try { return Ok(await rental.TerminateAsync(id, request.Reason, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("{id:int}/recharges")]
    public async Task<ActionResult<RentalRecharge>> CreateRecharge(int id, [FromBody] CreateRechargeRequest request, CancellationToken ct)
    {
        try { return Ok(await rental.CreateRechargeAsync(id, request, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("{id:int}/damages")]
    public async Task<ActionResult<RentalDamage>> ReportDamage(int id, [FromBody] ReportDamageRequest request, CancellationToken ct)
    {
        try { return Ok(await rental.ReportDamageAsync(id, request, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("damages/{damageId:int}/waive")]
    public async Task<ActionResult<RentalDamage>> WaiveDamage(int damageId, CancellationToken ct)
    {
        try { return Ok(await rental.WaiveDamageAsync(damageId, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }
}
