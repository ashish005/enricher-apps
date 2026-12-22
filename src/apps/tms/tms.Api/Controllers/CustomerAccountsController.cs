using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra;
using TMS.BAL.Services;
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

public sealed record ReportOwnDamageRequest(
    string Category, string Description, decimal RecoveryAmount = 0m, string? Photos = null);

/// <summary>
/// Customer self-service (row-scoped to the caller's ExternalSubject): location-first
/// registration (IdP/enricher-ai-extension owns OTP + subject issuance; tms only
/// consumes the subject), own bookings/documents/notifications/profile, and rental
/// agreements + billing (agreements, payments, damages, activity) once staff create
/// an agreement against the customer's id as the renter reference.
/// Staff customer directory list is permission-gated like the rider directory.
/// </summary>
[ApiController]
[Route("api/customers")]
public class CustomerAccountsController(AppDbContext db, ITenantContext tenant, IRentalService rental) : ControllerBase
{
    /// <summary>Staff customer directory for agreement pickers (tenant-scoped).</summary>
    [HttpGet]
    public async Task<ActionResult<object>> GetAll([FromQuery] string? search, CancellationToken ct)
    {
        if (tenant.Permissions.Count > 0 && !tenant.HasPermission("TMS.customers.read"))
            return Forbid();

        var query = db.Customers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Name.Contains(search) || c.MobileNo.Contains(search) || c.EmailId.Contains(search));

        var customers = await query
            .OrderByDescending(c => c.RegistrationDate)
            .Take(200)
            .Select(c => new { c.Id, c.Name, c.MobileNo, c.EmailId, c.City, c.RegistrationDate })
            .ToListAsync(ct);
        return Ok(customers);
    }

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

    [HttpGet("me/agreements")]
    public async Task<ActionResult<List<RentalAgreement>>> GetMyAgreements(CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();
        return Ok(await db.RentalAgreements.AsNoTracking()
            .Include(a => a.Model).ThenInclude(m => m.BaseModel)
            .Include(a => a.Plan)
            .Include(a => a.AllottedVehicle)
            .Include(a => a.PickupLocation)
            .Include(a => a.DropoffLocation)
            .Where(a => a.RenterId == customer.Id && !a.IsDeleted)
            .OrderByDescending(a => a.Id)
            .Take(100).ToListAsync(ct));
    }

    [HttpGet("me/payments")]
    public async Task<ActionResult<List<RentalPayment>>> GetMyPayments(CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();
        return Ok(await db.RentalPayments.AsNoTracking()
            .Where(p => p.RenterId == customer.Id && !p.IsDeleted)
            .OrderByDescending(p => p.Id)
            .Take(100).ToListAsync(ct));
    }

    [HttpGet("me/damages")]
    public async Task<ActionResult<List<RentalDamage>>> GetMyDamages(CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();
        return Ok(await db.RentalDamages.AsNoTracking()
            .Include(d => d.Agreement)
            .Include(d => d.Vehicle)
            .Where(d => d.RenterId == customer.Id && !d.IsDeleted)
            .OrderByDescending(d => d.Id)
            .Take(100).ToListAsync(ct));
    }

    /// <summary>Report a damage against own active agreement's allotted vehicle.</summary>
    [HttpPost("me/agreements/{id:int}/damages")]
    public async Task<ActionResult<RentalDamage>> ReportDamage(int id, [FromBody] ReportOwnDamageRequest request, CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();
        var agreement = await db.RentalAgreements.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id && a.RenterId == customer.Id && !a.IsDeleted, ct);
        if (agreement is null) return NotFound();
        if (agreement.AllottedVehicleId is not { } vehicleId)
            return Conflict("No vehicle is allotted on this agreement.");

        try
        {
            var damage = await rental.ReportDamageAsync(agreement.Id, new ReportDamageRequest(
                vehicleId, "Customer", request.Category, request.Description,
                request.RecoveryAmount, request.Photos), ct);
            return Ok(damage);
        }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpGet("me/activity")]
    public async Task<ActionResult<List<CustomerActivity>>> GetMyActivity(CancellationToken ct)
    {
        var customer = await CurrentCustomerAsync(ct);
        if (customer is null) return Unauthorized();
        return Ok(await db.CustomerActivities.AsNoTracking()
            .Where(a => a.CustomerId == customer.Id && !a.IsDeleted)
            .OrderByDescending(a => a.Timestamp)
            .Take(100).ToListAsync(ct));
    }

    private async Task<Customer?> CurrentCustomerAsync(CancellationToken ct)
    {
        var subject = tenant.ExternalSubject;
        if (string.IsNullOrWhiteSpace(subject)) return null;
        return await db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.ExternalSubject == subject, ct);
    }
}
