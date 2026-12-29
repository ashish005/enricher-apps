// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using Shared.Core;
// using Shared.Infra;
// using TMS.DomainEntities;
// using TMS.DomainEntities.Rental;
// using TMS.Enums;
// using TMS.Infra.Persistence;

// namespace TMS.Api.Controllers;

// public sealed record RegisterRiderRequest(
//     int ServiceLocationId, string Name, string MobileNo, string EmailId,
//     string? City = null, bool LocationConsent = false, bool ContactsConsent = false, string? ReferralCode = null);

// public sealed record CreateBookingRequest(
//     int BookingTypeId, DateTimeOffset TravelDateFrom, DateTimeOffset TravelDateTo,
//     string LocationFrom, string LocationTo, double TravelDistance, bool IncludeRoundTrip = false);

// public sealed record UpdateRiderProfileRequest(
//     string? Name = null, string? MobileNo = null, string? EmailId = null,
//     string? City = null, string? LocationLabel = null,
//     bool? LocationConsent = null, bool? ContactsConsent = null);

// public sealed record UploadDocumentRequest(
//     int DocumentTypeId, string DocumentNumber, string? FrontPhoto = null, string? BackPhoto = null,
//     DateOnly? ExpiresAt = null, string? FieldValues = null);

// /// <summary>
// /// Rider self-service (row-scoped to the caller's ExternalSubject): location-first
// /// registration (IdP/enricher-ai-extension owns OTP + subject issuance; tms only
// /// consumes the subject), own agreements/payments/damages/notifications, bookings
// /// and verification-document uploads. No org browsing, no cross-rider reads.
// /// </summary>
// [ApiController]
// [Route("api/riders")]
// public class RiderAccountsController(AppDbContext db, ITenantContext tenant) : ControllerBase
// {
//     [HttpPost("register")]
//     public async Task<ActionResult<Rider>> Register([FromBody] RegisterRiderRequest request, CancellationToken ct)
//     {
//         var subject = tenant.ExternalSubject;

//         var existing = await db.Riders.FirstOrDefaultAsync(r => r.ExternalSubject == subject, ct);
//         if (existing is not null) return Ok(existing);

//         var location = await db.ServiceLocations.AsNoTracking()
//             .FirstOrDefaultAsync(l => l.Id == request.ServiceLocationId && l.IsActive && !l.IsDeleted, ct);
//         if (location is null) return NotFound($"Service location {request.ServiceLocationId} not found.");

//         var rider = new Rider
//         {
//             Id = Guid.NewGuid(),
//             ExternalSubject = subject,
//             UserId = tenant.UserId,
//             Name = request.Name,
//             MobileNo = request.MobileNo,
//             EmailId = request.EmailId,
//             City = request.City,
//             LocationLabel = location.Name,
//             LocationConsent = request.LocationConsent,
//             ContactsConsent = request.ContactsConsent,
//             ConsentUpdatedAt = DateTimeOffset.UtcNow,
//             ReferralCode = request.ReferralCode,
//             RegistrationDate = DateTimeOffset.UtcNow,
//         };
//         db.Riders.Add(rider);
//         await db.SaveChangesAsync(ct);

//         db.RenterIdentityVerifications.Add(new RenterIdentityVerification
//         {
//             RenterId = rider.Id,
//             Status = IdentityVerificationStatus.Pending
//         });
//         db.RenterActivities.Add(new RenterActivity
//         {
//             RenterId = rider.Id,
//             Action = "Registered",
//             Details = $"Registered at {location.Name}",
//             Timestamp = DateTimeOffset.UtcNow,
//         });
//         await db.SaveChangesAsync(ct);
//         return CreatedAtAction(nameof(GetMe), null, rider);
//     }

//     [HttpGet("me")]
//     public async Task<ActionResult<Rider>> GetMe(CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         return rider is null ? NotFound() : Ok(rider);
//     }

//     [HttpGet("me/agreements")]
//     public async Task<ActionResult<List<RentalAgreement>>> GetMyAgreements(CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         return Ok(await db.RentalAgreements.AsNoTracking()
//             .Include(a => a.Model)
//             .Include(a => a.Plan)
//             .Include(a => a.AllottedVehicle)
//             .Where(a => a.RenterId == rider.Id && !a.IsDeleted)
//             .OrderByDescending(a => a.Id)
//             .Take(100).ToListAsync(ct));
//     }

//     [HttpGet("me/payments")]
//     public async Task<ActionResult<List<RentalPayment>>> GetMyPayments(CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         return Ok(await db.RentalPayments.AsNoTracking()
//             .Where(p => p.RenterId == rider.Id && !p.IsDeleted)
//             .OrderByDescending(p => p.Id)
//             .Take(100).ToListAsync(ct));
//     }

//     [HttpGet("me/damages")]
//     public async Task<ActionResult<List<RentalDamage>>> GetMyDamages(CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         return Ok(await db.RentalDamages.AsNoTracking()
//             .Include(d => d.Vehicle)
//             .Include(d => d.Agreement)
//             .Where(d => d.RenterId == rider.Id && !d.IsDeleted)
//             .OrderByDescending(d => d.Id)
//             .Take(100).ToListAsync(ct));
//     }

//     [HttpGet("me/notifications")]
//     public async Task<ActionResult<List<Notification>>> GetMyNotifications(CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         var riderRef = rider.Id.ToString();
//         return Ok(await db.Notifications.AsNoTracking()
//             .Where(n => n.RecipientKind == RecipientKind.Rider && n.RecipientRef == riderRef && !n.IsDeleted)
//             .OrderByDescending(n => n.CreatedAt)
//             .Take(100).ToListAsync(ct));
//     }

//     [HttpPost("me/notifications/{id:int}/read")]
//     public async Task<IActionResult> MarkNotificationRead(int id, CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         var riderRef = rider.Id.ToString();
//         var notification = await db.Notifications.FirstOrDefaultAsync(
//             n => n.Id == id && n.RecipientKind == RecipientKind.Rider && n.RecipientRef == riderRef, ct);
//         if (notification is null) return NotFound();
//         notification.IsRead = true;
//         notification.ReadAt = DateTimeOffset.UtcNow;
//         await db.SaveChangesAsync(ct);
//         return NoContent();
//     }

//     [HttpPost("me/bookings")]
//     public async Task<ActionResult<RideBooking>> CreateBooking([FromBody] CreateBookingRequest request, CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         var booking = new RideBooking
//         {
//             OrgUnitId = rider.OrgUnitId,
//             RiderId = rider.Id,
//             BookingTypeId = request.BookingTypeId,
//             BookingDate = DateTimeOffset.UtcNow,
//             TravelDateFrom = request.TravelDateFrom,
//             TravelDateTo = request.TravelDateTo,
//             LocationFrom = request.LocationFrom,
//             LocationTo = request.LocationTo,
//             TravelDistance = request.TravelDistance,
//             IncludeRoundTrip = request.IncludeRoundTrip,
//         };
//         db.RideBookings.Add(booking);
//         await db.SaveChangesAsync(ct);
//         return CreatedAtAction(nameof(GetMyBookings), null, booking);
//     }

//     [HttpGet("me/bookings")]
//     public async Task<ActionResult<List<RideBooking>>> GetMyBookings(CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         return Ok(await db.RideBookings.AsNoTracking()
//             .Include(b => b.BookingType)
//             .Where(b => b.RiderId == rider.Id && !b.IsDeleted)
//             .OrderByDescending(b => b.Id)
//             .Take(100).ToListAsync(ct));
//     }

//     [HttpPost("me/documents")]
//     public async Task<ActionResult<VerificationDocument>> UploadDocument([FromBody] UploadDocumentRequest request, CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();

//         var verification = await db.RenterIdentityVerifications
//             .FirstOrDefaultAsync(v => v.RenterId == rider.Id, ct);
//         if (verification is null)
//         {
//             verification = new RenterIdentityVerification
//             {
//                 OrgUnitId = rider.OrgUnitId,
//                 RenterId = rider.Id,
//                 Status = IdentityVerificationStatus.Pending,
//             };
//             db.RenterIdentityVerifications.Add(verification);
//             await db.SaveChangesAsync(ct);
//         }

//         var document = new VerificationDocument
//         {
//             OrgUnitId = rider.OrgUnitId,
//             RenterId = rider.Id,
//             IdentityVerificationId = verification.Id,
//             DocumentTypeId = request.DocumentTypeId,
//             DocumentNumber = request.DocumentNumber,
//             FrontPhoto = request.FrontPhoto,
//             BackPhoto = request.BackPhoto,
//             ExpiresAt = request.ExpiresAt,
//             FieldValues = request.FieldValues,
//             Status = VerificationDocumentStatus.Pending,
//         };
//         db.VerificationDocuments.Add(document);
//         await db.SaveChangesAsync(ct);
//         return CreatedAtAction(nameof(GetMyDocuments), null, document);
//     }

//     [HttpGet("me/activity")]
//     public async Task<ActionResult<List<RenterActivity>>> GetMyActivity(CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         return Ok(await db.RenterActivities.AsNoTracking()
//             .Where(a => a.RenterId == rider.Id && !a.IsDeleted)
//             .OrderByDescending(a => a.Timestamp)
//             .Take(100).ToListAsync(ct));
//     }

//     [HttpGet("me/documents")]
//     public async Task<ActionResult<List<VerificationDocument>>> GetMyDocuments(CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         return Ok(await db.VerificationDocuments.AsNoTracking()
//             .Include(d => d.DocumentType)
//             .Where(d => d.RenterId == rider.Id && !d.IsDeleted)
//             .OrderByDescending(d => d.Id)
//             .Take(100).ToListAsync(ct));
//     }

//     [HttpPut("me")]
//     public async Task<ActionResult<Rider>> UpdateMe([FromBody] UpdateRiderProfileRequest request, CancellationToken ct)
//     {
//         var subject = tenant.ExternalSubject;
//         if (string.IsNullOrWhiteSpace(subject)) return Unauthorized();
//         var rider = await db.Riders.FirstOrDefaultAsync(r => r.ExternalSubject == subject, ct);
//         if (rider is null) return NotFound();

//         if (request.Name is not null) rider.Name = request.Name;
//         if (request.MobileNo is not null) rider.MobileNo = request.MobileNo;
//         if (request.EmailId is not null) rider.EmailId = request.EmailId;
//         if (request.City is not null) rider.City = request.City;
//         if (request.LocationLabel is not null) rider.LocationLabel = request.LocationLabel;
//         if (request.LocationConsent is { } lc) rider.LocationConsent = lc;
//         if (request.ContactsConsent is { } cc) rider.ContactsConsent = cc;
//         if (request.LocationConsent is not null || request.ContactsConsent is not null)
//             rider.ConsentUpdatedAt = DateTimeOffset.UtcNow;

//         await db.SaveChangesAsync(ct);
//         return Ok(rider);
//     }

//     [HttpPost("me/notifications/read-all")]
//     public async Task<IActionResult> MarkAllNotificationsRead(CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         var riderRef = rider.Id.ToString();
//         await db.Notifications
//             .Where(n => n.RecipientKind == RecipientKind.Rider && n.RecipientRef == riderRef && !n.IsRead)
//             .ExecuteUpdateAsync(s => s
//                 .SetProperty(n => n.IsRead, true)
//                 .SetProperty(n => n.ReadAt, DateTimeOffset.UtcNow), ct);
//         return NoContent();
//     }

//     [HttpGet("dashboard")]
//     public async Task<ActionResult<object>> GetDashboard(CancellationToken ct)
//     {
//         var rider = await CurrentRiderAsync(ct);
//         if (rider is null) return Unauthorized();
//         var riderId = rider.Id;
//         var riderRef = riderId.ToString();

//         var activeAgreements = await db.RentalAgreements.CountAsync(a =>
//             a.RenterId == riderId && !a.IsDeleted &&
//             (a.AgreementStatus == RentalStatus.Active || a.AgreementStatus == RentalStatus.Confirmed), ct);
//         var upcomingBookings = await db.RideBookings.CountAsync(b =>
//             b.RiderId == riderId && !b.IsDeleted && b.TripSheetId == null, ct);
//         var unreadNotifications = await db.Notifications.CountAsync(n =>
//             n.RecipientKind == RecipientKind.Rider && n.RecipientRef == riderRef && !n.IsRead && !n.IsDeleted, ct);
//         var pendingDamages = await db.RentalDamages.CountAsync(d =>
//             d.RenterId == riderId && !d.IsDeleted && d.SettlementStatus == DamageSettlement.Pending, ct);
//         var pendingDocuments = await db.VerificationDocuments.CountAsync(d =>
//             d.RenterId == riderId && !d.IsDeleted && d.Status == VerificationDocumentStatus.Pending, ct);
//         var identityStatus = await db.RenterIdentityVerifications.AsNoTracking()
//             .Where(v => v.RenterId == riderId)
//             .Select(v => (int?)v.Status)
//             .FirstOrDefaultAsync(ct);

//         return Ok(new
//         {
//             activeAgreements,
//             upcomingBookings,
//             unreadNotifications,
//             pendingDamages,
//             pendingDocuments,
//             identityVerificationStatus = identityStatus,
//         });
//     }

//     private async Task<Rider?> CurrentRiderAsync(CancellationToken ct)
//     {
//         var subject = tenant.ExternalSubject;
//         if (string.IsNullOrWhiteSpace(subject)) return null;
//         return await db.Riders.AsNoTracking().FirstOrDefaultAsync(r => r.ExternalSubject == subject, ct);
//     }
// }
