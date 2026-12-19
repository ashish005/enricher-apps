using Microsoft.EntityFrameworkCore;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using TMS.DomainEntities;
using TMS.Infra.Persistence;

namespace TMS.BAL.Services;

public sealed record StartTripRequest(
    int? BookingId, Guid? DriverId, int? VehicleId, int? OperatorId,
    DateTimeOffset FromDate, double FromMeterReading);

public sealed record TripLineInput(int TripSheetLineHeadId, decimal Amount, double MeasurementValue, int? BillDocId);

public sealed record CompleteTripRequest(double TillMeterReading, DateTimeOffset TillDate, List<TripLineInput> Lines);

/// <summary>
/// Trip-sheet ledger lifecycle (Phase 6.2): staff trip-start creates the shell
/// (from a booking — resolving driver/vehicle via the active VehicleAssignment — or
/// ad-hoc); readings/lines are entered at trip end; TravelDistance is server-computed;
/// lines needing approval stay Pending until an employee approves them (payout inputs
/// only count Approved lines).
/// </summary>
public interface ITripSheetService
{
    const string Approved = "Approved";
    const string PendingApproval = "Pending";
    const string Rejected = "Rejected";

    Task<TripSheet> StartAsync(StartTripRequest request, CancellationToken ct = default);
    Task<TripSheet> CompleteAsync(int tripSheetId, CompleteTripRequest request, CancellationToken ct = default);
    Task<TripSheetLine> ApproveLineAsync(int lineId, CancellationToken ct = default);
    Task<TripSheetLine> RejectLineAsync(int lineId, CancellationToken ct = default);
}

public sealed class TripSheetService(IAppDbContext db, ITenantContext tenant) : ITripSheetService
{
    public async Task<TripSheet> StartAsync(StartTripRequest request, CancellationToken ct = default)
    {
        var driverId = request.DriverId;
        var vehicleId = request.VehicleId;

        if (request.BookingId is { } bookingId)
        {
            var booking = await db.Set<RideBooking>().FirstOrDefaultAsync(b => b.Id == bookingId, ct)
                ?? throw new InvalidOperationException($"Ride booking {bookingId} not found.");
            if (booking.TripSheetId is not null)
                throw new InvalidOperationException($"Booking {bookingId} already has trip sheet {booking.TripSheetId}.");
            var travelDate = BranchCalendar.ZonedDate(booking.TravelDateFrom, tenant.TimeZoneId);
            var assignment = await db.Set<VehicleAssignment>().AsNoTracking()
                .Where(a => a.ValidFrom <= travelDate && a.ValidTill >= travelDate)
                .OrderByDescending(a => a.ValidFrom)
                .FirstOrDefaultAsync(ct)
                ?? throw new InvalidOperationException("No active vehicle assignment covers this booking's travel date.");
            driverId ??= assignment.DriverId;
            vehicleId ??= assignment.VehicleId;
        }

        if (driverId is null || vehicleId is null || request.OperatorId is null)
            throw new InvalidOperationException("Driver, vehicle and operator are required to start a trip sheet.");

        var sheet = new TripSheet
        {
            OrgUnitId = tenant.OrgId ?? throw new InvalidOperationException("Tenant org is required."),
            TrackerNo = string.Empty, // stamped after insert
            DriverId = driverId.Value,
            VehicleId = vehicleId.Value,
            OperatorId = request.OperatorId.Value,
            FromDate = request.FromDate,
            TillDate = request.FromDate,
            FromMeterReading = request.FromMeterReading,
            TillMeterReading = request.FromMeterReading,
            TravelDistance = 0,
            TravelCharges = 0,
        };
        db.Set<TripSheet>().Add(sheet);
        await db.SaveChangesAsync(ct);
        sheet.TrackerNo = $"TS-{DateTimeOffset.UtcNow.Year}-{sheet.Id}";
        await db.SaveChangesAsync(ct);

        if (request.BookingId is { } linkedBookingId)
        {
            var booking = await db.Set<RideBooking>().FirstOrDefaultAsync(b => b.Id == linkedBookingId, ct);
            if (booking is not null) booking.TripSheetId = sheet.Id;
            await db.SaveChangesAsync(ct);
        }

        return sheet;
    }

    public async Task<TripSheet> CompleteAsync(int tripSheetId, CompleteTripRequest request, CancellationToken ct = default)
    {
        var sheet = await db.Set<TripSheet>().Include(s => s.Lines).FirstOrDefaultAsync(s => s.Id == tripSheetId, ct)
            ?? throw new InvalidOperationException($"Trip sheet {tripSheetId} not found.");
        if (request.TillMeterReading < sheet.FromMeterReading)
            throw new InvalidOperationException("Till meter reading cannot be less than from meter reading.");
        if (request.TillDate < sheet.FromDate)
            throw new InvalidOperationException("Till date cannot be before from date.");

        sheet.TillMeterReading = request.TillMeterReading;
        sheet.TillDate = request.TillDate;
        sheet.TravelDistance = request.TillMeterReading - sheet.FromMeterReading;

        // Completion replaces entered lines wholesale (re-completion before approval is allowed).
        db.Set<TripSheetLine>().RemoveRange(sheet.Lines);
        sheet.Lines.Clear();
        foreach (var input in request.Lines)
        {
            var head = await db.Set<TripSheetLineHead>().AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == input.TripSheetLineHeadId, ct)
                ?? throw new InvalidOperationException($"Trip sheet line head {input.TripSheetLineHeadId} not found.");
            sheet.Lines.Add(new TripSheetLine
            {
                OrgUnitId = sheet.OrgUnitId,
                TripSheetLineHeadId = input.TripSheetLineHeadId,
                Amount = input.Amount,
                MeasurementValue = input.MeasurementValue,
                BillDocId = input.BillDocId,
                ApprovalStatus = head.NeedApproval ? ITripSheetService.PendingApproval : ITripSheetService.Approved,
                ApprovalDate = DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime),
            });
        }
        await db.SaveChangesAsync(ct);
        await RecomputeTravelChargesAsync(sheet, ct);
        return sheet;
    }

    public async Task<TripSheetLine> ApproveLineAsync(int lineId, CancellationToken ct = default)
        => await SetLineApprovalAsync(lineId, ITripSheetService.Approved, ct);

    public async Task<TripSheetLine> RejectLineAsync(int lineId, CancellationToken ct = default)
        => await SetLineApprovalAsync(lineId, ITripSheetService.Rejected, ct);

    private async Task<TripSheetLine> SetLineApprovalAsync(int lineId, string status, CancellationToken ct)
    {
        var line = await db.Set<TripSheetLine>().FirstOrDefaultAsync(l => l.Id == lineId, ct)
            ?? throw new InvalidOperationException($"Trip sheet line {lineId} not found.");
        line.ApprovalStatus = status;
        line.ApprovalDate = DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime);
        await db.SaveChangesAsync(ct);

        var sheet = await db.Set<TripSheet>().Include(s => s.Lines).ThenInclude(l => l.TripSheetLineHead)
            .FirstOrDefaultAsync(s => s.Id == line.TripSheetId, ct);
        if (sheet is not null) await RecomputeTravelChargesAsync(sheet, ct);
        return line;
    }

    private async Task RecomputeTravelChargesAsync(TripSheet sheet, CancellationToken ct)
    {
        var lines = await db.Set<TripSheetLine>().AsNoTracking()
            .Include(l => l.TripSheetLineHead)
            .Where(l => l.TripSheetId == sheet.Id && l.ApprovalStatus == ITripSheetService.Approved)
            .ToListAsync(ct);
        sheet.TravelCharges = lines.Where(l => l.TripSheetLineHead.IsBookingReceipt).Sum(l => l.Amount);
        await db.SaveChangesAsync(ct);
    }
}
