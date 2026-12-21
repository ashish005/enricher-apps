using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;
using TMS.Infra.Persistence;

public sealed record RegisterCustomerRequest(
    int ServiceLocationId, string Name, string MobileNo, string EmailId,
    string? City = null, bool LocationConsent = false, bool ContactsConsent = false, string? ReferralCode = null);

public sealed record CreateCustomerBookingRequest(
    int BookingTypeId, DateTimeOffset TravelDateFrom, DateTimeOffset TravelDateTo,
    string LocationFrom, string LocationTo, double TravelDistance, bool IncludeRoundTrip = false);

public sealed record UploadCustomerDocumentRequest(
    int DocumentTypeId, string DocumentNumber, string? FrontPhoto = null, string? BackPhoto = null,
    DateOnly? ExpiresAt = null, string? FieldValues = null);

public sealed record UpdateCustomerProfileRequest(
    string? Name = null, string? MobileNo = null, string? EmailId = null,
    string? City = null, string? LocationLabel = null,
    bool? LocationConsent = null, bool? ContactsConsent = null);

/// <summary>
/// Customer self-service (row-scoped to the caller's ExternalSubject): location-first
/// registration (IdP/enricher-ai-extension owns OTP + subject issuance; tms only
/// consumes the subject), own bookings, documents, notifications and profile.
/// No org browsing, no cross-customer reads.
/// </summary>
[ApiController]
[Route("api/customers")]
public class CustomerAccountsController(AppDbContext db, ITenantContext tenant) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<Customer>> Register([FromBody] RegisterCustomerRequest request, CancellationToken ct)
    {
        var subject = tenant.ExternalSubject;
        var orgId = tenant.OrgId;
        if (string.IsNullOrWhiteSpace(subject) || orgId is null)
            return Unauthorized("Customer subject/tenant context is required (complete OTP verification first).");

        var existing = await db.Customers.FirstOrDefaultAsync(c => c.ExternalSubject == subject, ct);
        if (existing is not null) return Ok(existing);

        var location = await db.ServiceLocations.AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == request.ServiceLocationId && l.IsActive && !l.IsDeleted, ct);
        if (location is null) return NotFound($"Service location {request.ServiceLocationId} not found.");
        if (location.OrgUnitId != orgId.Value)
            return Conflict("The selected location belongs to a different org than your account.");

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            OrgUnitId = orgId.Value,
            ExternalSubject = subject,
            UserId = tenant.UserId != Guid.Empty ? tenant.UserId : null,
            Name = request.Name,
            MobileNo = request.MobileNo,
            EmailId = request.EmailId,
            City = request.City,
            LocationLabel = location.Name,
            LocationConsent = request.LocationConsent,
            ContactsConsent = request.ContactsConsent,
            ConsentUpdatedAt = DateTimeOffset.UtcNow,
            ReferralCode = request.ReferralCode,
            RegistrationDate = DateTimeOffset.UtcNow,
        };
        db.Customers.Add(customer);
        await db.SaveChangesAsync(ct);

        db.CustomerActivities.Add(new CustomerActivity
        {
            OrgUnitId = orgId.Value,
            CustomerId = customer.Id,
            Action = "Registered",
            Details = $"Registered at {location.Name}",
            Timestamp = DateTimeOffset.UtcNow,
        });
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetMe), null, customer);
    }

    [HttpGet("me")]
    public async Task<ActionResult<Customer>> GetMe(CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPut("me")]
    public async Task<ActionResult<Customer>> UpdateMe([FromBody] UpdateCustomerProfileRequest request, CancellationToken ct)
    {
        var subject = tenant.ExternalSubject;
        if (string.IsNullOrWhiteSpace(subject)) return Unauthorized();
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.ExternalSubject == subject, ct);
        if (customer is null) return NotFound();

        if (request.Name is not null) customer.Name = request.Name;
        if (request.MobileNo is not null) customer.MobileNo = request.MobileNo;
        if (request.EmailId is not null) customer.EmailId = request.EmailId;
        if (request.City is not null) customer.City = request.City;
        if (request.LocationLabel is not null) customer.LocationLabel = request.LocationLabel;
        if (request.LocationConsent is { } lc) customer.LocationConsent = lc;
        if (request.ContactsConsent is { } cc) customer.ContactsConsent = cc;
        if (request.LocationConsent is not null || request.ContactsConsent is not null)
            customer.ConsentUpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(ct);
        return Ok(customer);
    }

    [HttpGet("me/bookings")]
    public async Task<ActionResult<List<RideBooking>>> GetMyBookings(CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();
        return Ok(await db.RideBookings.AsNoTracking()
            .Include(b => b.BookingType)
            .Where(b => b.CustomerId == customer.Id && !b.IsDeleted)
            .OrderByDescending(b => b.Id)
            .Take(100).ToListAsync(ct));
    }

    [HttpPost("me/bookings")]
    public async Task<ActionResult<RideBooking>> CreateBooking([FromBody] CreateCustomerBookingRequest request, CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();
        var booking = new RideBooking
        {
            OrgUnitId = customer.OrgUnitId,
            CustomerId = customer.Id,
            BookingTypeId = request.BookingTypeId,
            BookingDate = DateTimeOffset.UtcNow,
            TravelDateFrom = request.TravelDateFrom,
            TravelDateTo = request.TravelDateTo,
            LocationFrom = request.LocationFrom,
            LocationTo = request.LocationTo,
            TravelDistance = request.TravelDistance,
            IncludeRoundTrip = request.IncludeRoundTrip,
        };
        db.RideBookings.Add(booking);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetMyBookings), null, booking);
    }

    [HttpGet("me/notifications")]
    public async Task<ActionResult<List<Notification>>> GetMyNotifications(CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();
        var customerRef = customer.Id.ToString();
        return Ok(await db.Notifications.AsNoTracking()
            .Where(n => n.RecipientKind == RecipientKind.Customer && n.RecipientRef == customerRef && !n.IsDeleted)
            .OrderByDescending(n => n.CreatedAt)
            .Take(100).ToListAsync(ct));
    }

    [HttpPost("me/notifications/{id:int}/read")]
    public async Task<IActionResult> MarkNotificationRead(int id, CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();
        var customerRef = customer.Id.ToString();
        var notification = await db.Notifications.FirstOrDefaultAsync(
            n => n.Id == id && n.RecipientKind == RecipientKind.Customer && n.RecipientRef == customerRef, ct);
        if (notification is null) return NotFound();
        notification.IsRead = true;
        notification.ReadAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("me/documents")]
    public async Task<ActionResult<List<VerificationDocument>>> GetMyDocuments(CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();
        return Ok(await db.VerificationDocuments.AsNoTracking()
            .Include(d => d.DocumentType)
            .Where(d => d.CustomerId == customer.Id && !d.IsDeleted)
            .OrderByDescending(d => d.Id)
            .Take(100).ToListAsync(ct));
    }

    [HttpPost("me/documents")]
    public async Task<ActionResult<VerificationDocument>> UploadDocument([FromBody] UploadCustomerDocumentRequest request, CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();

        var document = new VerificationDocument
        {
            OrgUnitId = customer.OrgUnitId,
            CustomerId = customer.Id,
            DocumentTypeId = request.DocumentTypeId,
            DocumentNumber = request.DocumentNumber,
            FrontPhoto = request.FrontPhoto,
            BackPhoto = request.BackPhoto,
            ExpiresAt = request.ExpiresAt,
            FieldValues = request.FieldValues,
            Status = VerificationDocumentStatus.Pending,
        };
        db.VerificationDocuments.Add(document);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetMyDocuments), null, document);
    }

    private async Task<Customer?> CurrentCustomerAsync(CancellationToken ct)
    {
        var subject = tenant.ExternalSubject;
        if (string.IsNullOrWhiteSpace(subject)) return null;
        return await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.ExternalSubject == subject, ct);
    }
}
