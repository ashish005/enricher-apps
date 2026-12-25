using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.EnricherAi;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;
using TMS.Infra.Persistence;


namespace TMS.BAL.Services;

/// <summary>
/// Payout calculation + dispatch + confirmation polling (Phase 6d.3).
/// Calculation runs only on each plan's payout day (branch-zone calendar): heads are
/// computed from composable bases over the just-completed period — missing inputs
/// yield 0 with a remark, never invented values. Dispatch executes in
/// enricher-ai-extension (EnricherAiPay); polling stamps PaidDate/ConfirmedPaidAmount
/// and posts the voucher idempotently. Plan resolution: driver → Driver.PlanId
/// (required); vehicle → Vehicle.PlanId ?? IsDefault vehicle plan ?? skip.
/// </summary>
public interface IPayoutService
{
    Task CalculateForBranchAsync(OrgBranch branch, CancellationToken ct = default);
    Task SyncBranchAsync(OrgBranch branch, CancellationToken ct = default);
}

public sealed class PayoutService(
    AppDbContext db, IEnricherAiClient aiClient, INotificationService notifications,
    ILogger<PayoutService> logger) : IPayoutService
{
    private sealed record Period(DateOnly Start, DateOnly EndExclusive);

    private sealed record BasisInputs(
        decimal ApprovedReceipts, double DistanceKm, int ActiveDays, int BookingCount,
        decimal RentalRevenue, decimal LeaseInstallmentRevenue, bool HasAnyInput);

    public async Task CalculateForBranchAsync(OrgBranch branch, CancellationToken ct = default)
    {
        var today = BranchCalendar.Today(branch.TimeZoneId);
        await CalculateDriverPayoutsAsync(branch, today, ct);
        await CalculateVehiclePayoutsAsync(branch, today, ct);
    }

    private async Task CalculateDriverPayoutsAsync(OrgBranch branch, DateOnly today, CancellationToken ct)
    {
        var drivers = await db.Drivers.AsNoTracking()
            .Where(d => d.OrgUnitId == branch.OrgUnitId && d.IsActive && !d.IsDeleted)
            .ToListAsync(ct);

        foreach (var driver in drivers)
        {
            try
            {
                var plan = await db.DriverPayoutPlans.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == driver.PlanId && p.OrgUnitId == branch.OrgUnitId, ct);
                if (plan is null)
                {
                    logger.LogWarning("Driver {DriverId} has no payout plan {PlanId}; skipping", driver.Id, driver.PlanId);
                    continue;
                }

                var period = CompletedPeriod(plan.PayoutFrequency, plan.PayoutDay, plan.WeekDay, today);
                if (period is null) continue;

                var periodDate = period.EndExclusive.AddDays(-1);
                var exists = await db.DriverPayouts.AsNoTracking()
                    .AnyAsync(p => p.DriverId == driver.Id && p.Month == periodDate.Month && p.Year == periodDate.Year, ct);
                if (exists) continue;

                var heads = await db.DriverPayoutPlanHeads.AsNoTracking()
                    .Where(h => h.PlanId == plan.Id && h.IsActive && !h.IsDeleted)
                    .ToListAsync(ct);
                if (heads.Count == 0) continue;

                var inputs = await LoadDriverInputsAsync(branch, driver.Id, period, ct);
                var payout = new DriverPayout
                {
                    OrgUnitId = branch.OrgUnitId,
                    DriverId = driver.Id,
                    Month = periodDate.Month,
                    Year = periodDate.Year,
                    DueDate = today,
                    Mode = PaymentMethod.EnricherAiPay,
                    PayoutStatus = "Calculated",
                    IdempotencyKey = $"DP:{periodDate.Year}:{periodDate.Month}:{driver.Id}",
                    Remark = $"freq:{plan.PayoutFrequency}",
                };
                db.DriverPayouts.Add(payout);
                await db.SaveChangesAsync(ct);

                foreach (var head in heads)
                {
                    var (amount, basisValue, basisUnit, remark) = await ComputeHeadAsync(
                        head.BasedOn, head.Amount, head.MileageMode, head.RevenueSource, head.RequiredPlanInclude,
                        inputs, () => DriverPlanIncludeMetAsync(driver.Id, head.RequiredPlanInclude, period, ct), ct);
                    payout.PayoutDetails.Add(new DriverPayoutDetail
                    {
                        OrgUnitId = branch.OrgUnitId,
                        PayoutId = payout.Id,
                        PayoutHeadId = head.HeadId,
                        DueAmount = amount,
                        TaxDeduction = 0m,
                        NetAmount = amount,
                        BasisValue = basisValue,
                        BasisUnit = basisUnit,
                        Remark = remark,
                    });
                }
                await db.SaveChangesAsync(ct);
                await DispatchDriverPayoutAsync(branch, payout, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Driver payout calculation failed for driver {DriverId}", driver.Id);
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task CalculateVehiclePayoutsAsync(OrgBranch branch, DateOnly today, CancellationToken ct)
    {
        var vehicles = await db.Vehicles.AsNoTracking()
            .Where(v => v.OrgUnitId == branch.OrgUnitId && v.IsActive && !v.IsDeleted)
            .ToListAsync(ct);

        foreach (var vehicle in vehicles)
        {
            try
            {
                var plan = vehicle.PlanId is { } planId
                    ? await db.VehiclePayoutPlans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == planId && p.OrgUnitId == branch.OrgUnitId, ct)
                    : await db.VehiclePayoutPlans.AsNoTracking()
                        .FirstOrDefaultAsync(p => p.IsDefault && p.OrgUnitId == branch.OrgUnitId && p.IsActive && !p.IsDeleted, ct);
                if (plan is null) continue; // no explicit/default plan: skip silently (nothing to calculate against)

                var heads = await db.VehiclePayoutPlanHeads.AsNoTracking()
                    .Where(h => h.PlanId == plan.Id && h.IsActive && !h.IsDeleted)
                    .ToListAsync(ct);

                foreach (var freqGroup in heads.GroupBy(h => h.Frequency))
                {
                    var period = CompletedPeriod(freqGroup.Key, 1, null, today);
                    if (period is null) continue;

                    var periodDate = period.EndExclusive.AddDays(-1);
                    var exists = await db.VehiclePayouts.AsNoTracking()
                        .AnyAsync(p => p.VehicleId == vehicle.Id && p.Month == periodDate.Month && p.Year == periodDate.Year
                            && p.Remark == $"freq:{freqGroup.Key}", ct);
                    if (exists) continue;

                    var inputs = await LoadVehicleInputsAsync(branch, vehicle.Id, period, ct);
                    var payout = new VehiclePayout
                    {
                        OrgUnitId = branch.OrgUnitId,
                        VehicleId = vehicle.Id,
                        Month = periodDate.Month,
                        Year = periodDate.Year,
                        DueDate = today,
                        Mode = PaymentMethod.EnricherAiPay,
                        PayoutStatus = "Calculated",
                        IdempotencyKey = $"VP:{periodDate.Year}:{periodDate.Month}:{vehicle.Id}:{freqGroup.Key}",
                        Remark = $"freq:{freqGroup.Key}",
                    };
                    db.VehiclePayouts.Add(payout);
                    await db.SaveChangesAsync(ct);

                    foreach (var head in freqGroup)
                    {
                        var (amount, basisValue, basisUnit, remark) = await ComputeHeadAsync(
                            head.BasedOn, head.Amount, head.MileageMode, head.RevenueSource, head.RequiredPlanInclude,
                            inputs, () => VehiclePlanIncludeMetAsync(vehicle.Id, head.RequiredPlanInclude, period, ct), ct);
                        payout.PayoutDetails.Add(new VehiclePayoutDetail
                        {
                            OrgUnitId = branch.OrgUnitId,
                            PayoutId = payout.Id,
                            PayoutHeadId = head.HeadId,
                            DueAmount = amount,
                            TaxDeduction = 0m,
                            NetAmount = amount,
                            BasisValue = basisValue,
                            BasisUnit = basisUnit,
                            Remark = remark,
                        });
                    }
                    await db.SaveChangesAsync(ct);
                    await DispatchVehiclePayoutAsync(branch, payout, ct);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Vehicle payout calculation failed for vehicle {VehicleId}", vehicle.Id);
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task<(decimal Amount, decimal? BasisValue, string? BasisUnit, string? Remark)> ComputeHeadAsync(
        PayoutBasisEnum basis, decimal rate, MileageModeEnum? mileageMode, RevenueSourceEnum? revenueSource,
        PlanIncludeEnum? requiredInclude, BasisInputs inputs, Func<Task<bool>> includeMet, CancellationToken ct)
    {
        _ = ct;
        if (requiredInclude is not null && !await includeMet())
            return (0m, null, null, $"Required plan include {requiredInclude} not met in period.");

        return basis switch
        {
            PayoutBasisEnum.Fixed => (rate, rate, "amount", null),
            PayoutBasisEnum.ByBill => (
                inputs.ApprovedReceipts * RateFactor(rate),
                inputs.ApprovedReceipts, "bill-amount",
                inputs.HasAnyInput ? null : "No approved trip receipts in period."),
            PayoutBasisEnum.PerKm => (
                (decimal)inputs.DistanceKm * rate,
                (decimal)inputs.DistanceKm, "km",
                mileageMode == MileageModeEnum.ExcessOnly
                    ? "ExcessOnly treated as Total (no mileage allowance on payout head)."
                    : inputs.HasAnyInput ? null : "No trip distance in period."),
            PayoutBasisEnum.PerDay => (
                inputs.ActiveDays * rate, inputs.ActiveDays, "days",
                inputs.HasAnyInput ? null : "No trip activity in period."),
            PayoutBasisEnum.PerBooking => (
                inputs.BookingCount * rate, inputs.BookingCount, "bookings",
                inputs.HasAnyInput ? null : "No linked bookings in period."),
            PayoutBasisEnum.RevenueShare => (
                RevenueFor(revenueSource, inputs) * RateFactor(rate),
                RevenueFor(revenueSource, inputs), "revenue",
                inputs.HasAnyInput ? null : "No revenue inputs in period."),
            PayoutBasisEnum.LeaseShare => (
                inputs.LeaseInstallmentRevenue * RateFactor(rate),
                inputs.LeaseInstallmentRevenue, "lease-revenue",
                inputs.HasAnyInput ? null : "No settled lease installments in period."),
            _ => (0m, null, null, $"Unsupported payout basis {basis}."),
        };
    }

    private static decimal RevenueFor(RevenueSourceEnum? source, BasisInputs inputs) => source switch
    {
        RevenueSourceEnum.RentalPayments => inputs.RentalRevenue,
        RevenueSourceEnum.Both => inputs.ApprovedReceipts + inputs.RentalRevenue,
        _ => inputs.ApprovedReceipts, // TrackerReceipts default
    };

    /// <summary>Percentage-style rates: ≤100 treated as percent; larger values as basis points divisor.</summary>
    private static decimal RateFactor(decimal rate) => rate <= 100m ? rate / 100m : rate / 10000m;

    private async Task<BasisInputs> LoadDriverInputsAsync(OrgBranch branch, Guid driverId, Period period, CancellationToken ct)
    {
        var start = BranchCalendar.StartOfDay(period.Start, branch.TimeZoneId);
        var end = BranchCalendar.StartOfDay(period.EndExclusive, branch.TimeZoneId);
        var sheets = await db.TripSheets.AsNoTracking()
            .Where(s => s.OrgUnitId == branch.OrgUnitId && s.DriverId == driverId && s.FromDate >= start && s.FromDate < end)
            .ToListAsync(ct);
        var sheetIds = sheets.Select(s => s.Id).ToList();

        var receipts = sheetIds.Count == 0 ? 0m : await db.TripSheetLines.AsNoTracking()
            .Where(l => sheetIds.Contains(l.TripSheetId) && l.ApprovalStatus == ITripSheetService.Approved && l.TripSheetLineHead.IsBookingReceipt)
            .SumAsync(l => l.Amount, ct);
        var bookings = sheetIds.Count == 0 ? 0 : await db.RideBookings.AsNoTracking()
            .CountAsync(b => b.TripSheetId != null && sheetIds.Contains(b.TripSheetId.Value)
                && b.TravelDateFrom >= start && b.TravelDateFrom < end, ct);

        var agreementIds = await AgreementIdsWhereAsync(branch, a => a.AssignedDriverId == driverId, start, end, ct);
        var rentalRevenue = await SettledRentalRevenueAsync(agreementIds, ct);
        var leaseRevenue = await SettledPaymentsSumAsync(agreementIds, PaymentType.LeaseInstallment, ct);

        return new BasisInputs(
            receipts,
            sheets.Sum(s => s.TravelDistance),
            sheets.Select(s => BranchCalendar.ZonedDate(s.FromDate, branch.TimeZoneId)).Distinct().Count(),
            bookings,
            rentalRevenue,
            leaseRevenue,
            sheets.Count > 0);
    }

    private async Task<BasisInputs> LoadVehicleInputsAsync(OrgBranch branch, int vehicleId, Period period, CancellationToken ct)
    {
        var start = BranchCalendar.StartOfDay(period.Start, branch.TimeZoneId);
        var end = BranchCalendar.StartOfDay(period.EndExclusive, branch.TimeZoneId);
        var sheets = await db.TripSheets.AsNoTracking()
            .Where(s => s.OrgUnitId == branch.OrgUnitId && s.VehicleId == vehicleId && s.FromDate >= start && s.FromDate < end)
            .ToListAsync(ct);
        var sheetIds = sheets.Select(s => s.Id).ToList();

        var receipts = sheetIds.Count == 0 ? 0m : await db.TripSheetLines.AsNoTracking()
            .Where(l => sheetIds.Contains(l.TripSheetId) && l.ApprovalStatus == ITripSheetService.Approved && l.TripSheetLineHead.IsBookingReceipt)
            .SumAsync(l => l.Amount, ct);
        var bookings = sheetIds.Count == 0 ? 0 : await db.RideBookings.AsNoTracking()
            .CountAsync(b => b.TripSheetId != null && sheetIds.Contains(b.TripSheetId.Value)
                && b.TravelDateFrom >= start && b.TravelDateFrom < end, ct);

        var agreementIds = await AgreementIdsWhereAsync(branch, a => a.AllottedVehicleId == vehicleId, start, end, ct);
        var rentalRevenue = await SettledRentalRevenueAsync(agreementIds, ct);
        var leaseRevenue = await SettledPaymentsSumAsync(agreementIds, PaymentType.LeaseInstallment, ct);

        return new BasisInputs(
            receipts,
            sheets.Sum(s => s.TravelDistance),
            sheets.Select(s => BranchCalendar.ZonedDate(s.FromDate, branch.TimeZoneId)).Distinct().Count(),
            bookings,
            rentalRevenue,
            leaseRevenue,
            sheets.Count > 0 || agreementIds.Count > 0);
    }

    private async Task<List<string>> AgreementIdsWhereAsync(OrgBranch branch,
        System.Linq.Expressions.Expression<Func<RentalAgreement, bool>> predicate, DateTimeOffset start, DateTimeOffset end, CancellationToken ct)
    {
        var agreements = await db.RentalAgreements.AsNoTracking()
            .Where(a => a.OrgUnitId == branch.OrgUnitId && a.OrgBranchId == branch.Id)
            .Where(predicate)
            .Where(a => (a.StartAt == null || a.StartAt < end) && (a.ExpiryAt == null || a.ExpiryAt > start))
            .Select(a => a.Id)
            .ToListAsync(ct);
        return agreements.Select(id => id.ToString()).ToList();
    }

    private async Task<decimal> SettledRentalRevenueAsync(List<string> agreementIds, CancellationToken ct)
    {
        if (agreementIds.Count == 0) return 0m;
        return await db.RentalPayments.AsNoTracking()
            .Where(p => agreementIds.Contains(p.ReferenceId ?? "") && p.Status == PaymentStatus.Success
                && p.Type != PaymentType.Refund && p.Type != PaymentType.DamageRecovery)
            .SumAsync(p => p.Amount, ct);
    }

    private async Task<decimal> SettledPaymentsSumAsync(List<string> agreementIds, PaymentType type, CancellationToken ct)
    {
        if (agreementIds.Count == 0) return 0m;
        return await db.RentalPayments.AsNoTracking()
            .Where(p => agreementIds.Contains(p.ReferenceId ?? "") && p.Type == type && p.Status == PaymentStatus.Success)
            .SumAsync(p => p.Amount, ct);
    }

    private async Task<bool> DriverPlanIncludeMetAsync(Guid driverId, PlanIncludeEnum? include, Period period, CancellationToken ct)
    {
        if (include is null) return true;
        var agreements = await db.RentalAgreements.AsNoTracking().Include(a => a.Plan)
            .Where(a => a.AssignedDriverId == driverId && a.RentalPlanId != null)
            .Where(a => a.StartAt == null || a.StartAt < BranchCalendar.StartOfDay(period.EndExclusive, null))
            .ToListAsync(ct);
        return agreements.Any(a => PlanIncludes(a.Plan, include.Value));
    }

    private async Task<bool> VehiclePlanIncludeMetAsync(int vehicleId, PlanIncludeEnum? include, Period period, CancellationToken ct)
    {
        if (include is null) return true;
        var agreements = await db.RentalAgreements.AsNoTracking().Include(a => a.Plan)
            .Where(a => a.AllottedVehicleId == vehicleId && a.RentalPlanId != null)
            .ToListAsync(ct);
        return agreements.Any(a => PlanIncludes(a.Plan, include.Value));
    }

    private static bool PlanIncludes(RentalPlan? plan, PlanIncludeEnum include) => plan is not null && include switch
    {
        PlanIncludeEnum.Driver => plan.IncludesDriver,
        PlanIncludeEnum.Energy => plan.EnergyIncluded,
        PlanIncludeEnum.Maintenance => plan.IncludesMaintenance,
        PlanIncludeEnum.Insurance => plan.IncludesInsurance,
        _ => false,
    };

    private async Task DispatchDriverPayoutAsync(OrgBranch branch, DriverPayout payout, CancellationToken ct)
    {
        var netDue = payout.NetDueAmount();
        if (netDue <= 0) return;
        var key = $"driver-payout-{payout.Id}";
        var req = new PaymentRequestDto(
            key,
            netDue,
            null,
            (int)PaymentMethod.EnricherAiPay,
            payout.DriverId.ToString(),
            $"Driver payout {payout.Month}/{payout.Year}"
        );
        var created = await aiClient.CreatePaymentRequestAsync(req, ct);
        if (!string.IsNullOrWhiteSpace(created?.ExternalPaymentRef))
        {
            payout.ExternalPaymentRef = created.ExternalPaymentRef;
            await db.SaveChangesAsync(ct);
        }
        await notifications.CreateAsync(payout.OrgUnitId, branch.Id, RecipientKind.Driver,
            payout.DriverId.ToString(), NotificationType.PayoutCalculated,
            $"Payout calculated {payout.Month}/{payout.Year}", $"Driver payout of {netDue} calculated.", ct);
    }

    private async Task DispatchVehiclePayoutAsync(OrgBranch branch, VehiclePayout payout, CancellationToken ct)
    {
        var netDue = payout.NetDueAmount();
        if (netDue <= 0) return;
        var key = $"vehicle-payout-{payout.Id}";
        var req = new PaymentRequestDto(
            key,
            netDue,
            null,
            (int)PaymentMethod.EnricherAiPay,
            payout.VehicleId.ToString(),
            $"Vehicle payout {payout.Month}/{payout.Year}"
        );
        var created = await aiClient.CreatePaymentRequestAsync(req, ct);
        if (!string.IsNullOrWhiteSpace(created?.ExternalPaymentRef))
        {
            payout.ExternalPaymentRef = created.ExternalPaymentRef;
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task SyncBranchAsync(OrgBranch branch, CancellationToken ct = default)
    {
        string? currency = null;
        var driverPayouts = await db.DriverPayouts
            .Include(p => p.PayoutDetails)
            .Where(p => p.OrgUnitId == branch.OrgUnitId && p.PaidDate == null && !p.IsDeleted)
            .ToListAsync(ct);
        foreach (var payout in driverPayouts)
        {
            try
            {
                var key = $"driver-payout-{payout.Id}";
                payout.ExternalPaymentRef = await EnsureDispatchedAsync(
                    key,
                    payout.NetDueAmount(),
                    currency,
                    payout.DriverId.ToString(),
                    $"Driver payout {payout.Month}/{payout.Year}",
                    payout.ExternalPaymentRef,
                    async () => await db.SaveChangesAsync(ct),
                ct);

                if (payout.ExternalPaymentRef is null) continue;
                await ConfirmPayoutAsync(
                    key,
                    payout.NetDueAmount(),
                    currency,
                    payout.Mode,
                    s => payout.ExternalVoucherRef = s,
                    async () =>
                    {
                        payout.PaidDate = DateTimeOffset.UtcNow;
                        await db.SaveChangesAsync(ct);
                    }, ct);
                if (payout.PaidDate is not null)
                    await notifications.CreateAsync(branch.OrgUnitId, branch.Id, RecipientKind.Driver,
                        payout.DriverId.ToString(), NotificationType.PayoutPaid,
                        $"Payout paid {payout.Month}/{payout.Year}", "Driver payout confirmed paid.", ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Driver payout sync failed for payout {PayoutId}", payout.Id);
                db.ChangeTracker.Clear();
            }
        }

        var vehiclePayouts = await db.VehiclePayouts
            .Include(p => p.PayoutDetails)
            .Where(p => p.OrgUnitId == branch.OrgUnitId && p.PaidDate == null && !p.IsDeleted)
            .ToListAsync(ct);
        foreach (var payout in vehiclePayouts)
        {
            try
            {
                var key = $"vehicle-payout-{payout.Id}";
                payout.ExternalPaymentRef = await EnsureDispatchedAsync(
                    key,
                    payout.NetDueAmount(),
                    currency,
                    payout.VehicleId.ToString(),
                    $"Vehicle payout {payout.Month}/{payout.Year}",
                    payout.ExternalPaymentRef,
                    async () => await db.SaveChangesAsync(ct),
                ct);
                if (payout.ExternalPaymentRef is null) continue;
                await ConfirmPayoutAsync(key,
                    payout.NetDueAmount(),
                    currency,
                    payout.Mode,
                    s => payout.ExternalVoucherRef = s,
                    async () =>
                    {
                        payout.PaidDate = DateTimeOffset.UtcNow;
                        await db.SaveChangesAsync(ct);
                    }, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Vehicle payout sync failed for payout {PayoutId}", payout.Id);
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task<string?> EnsureDispatchedAsync(string key, decimal netDue, string? currency, string partyRef,
        string description, string? externalPaymentRef, Func<Task> save, CancellationToken ct)
    {
        if (externalPaymentRef is not null || netDue <= 0) return externalPaymentRef;
        var created = await aiClient.CreatePaymentRequestAsync(new PaymentRequestDto(
            key,
            netDue,
            currency,
            (int)PaymentMethod.EnricherAiPay,
            partyRef,
            description
        ), ct);
        if (!string.IsNullOrWhiteSpace(created?.ExternalPaymentRef))
        {
            externalPaymentRef = created.ExternalPaymentRef;
            await save();
        }
        return externalPaymentRef;
    }

    private async Task ConfirmPayoutAsync(string key, decimal netDue, string? currency, PaymentMethod mode,
        Action<string> setVoucherRef, Func<Task> markPaid, CancellationToken ct)
    {
        var status = await aiClient.GetPaymentStatusAsync(key, ct);
        if (status is null) return;
        var success = status.ConfirmedAmount is > 0
            || new[] { "Success", "Succeeded", "Completed", "Confirmed", "Paid" }
                .Any(s => string.Equals(status.Status, s, StringComparison.OrdinalIgnoreCase));
        if (!success) return;

        await markPaid();
        var voucherRef = await aiClient.CreateVoucherAsync(new VoucherRequestDto(
            $"voucher-{key}", status.ConfirmedAmount ?? netDue, currency, (int)mode, null, key), ct);
        if (!string.IsNullOrWhiteSpace(voucherRef))
        {
            setVoucherRef(voucherRef);
            await markPaid(); // persist voucher ref (PaidDate already stamped; save carries both)
        }
    }

    /// <summary>The just-completed period when today is the plan's payout day; otherwise null.</summary>
    private static Period? CompletedPeriod(PayoutFrequencyEnum frequency, int? payoutDay, int? weekDay, DateOnly today)
    {
        switch (frequency)
        {
            case PayoutFrequencyEnum.Daily:
                return new Period(today.AddDays(-1), today);
            case PayoutFrequencyEnum.Weekly:
                {
                    var targetWeekday = weekDay is { } wd && wd is >= 1 and <= 7 ? wd : 1; // ISO Mon=1..Sun=7
                    return IsoWeekday(today) == targetWeekday
                        ? new Period(today.AddDays(-7), today)
                        : null;
                }
            case PayoutFrequencyEnum.Monthly:
                {
                    var day = Math.Clamp(payoutDay ?? 1, 1, 28);
                    if (today.Day != day) return null;
                    var end = new DateOnly(today.Year, today.Month, 1);
                    return new Period(end.AddMonths(-1), end);
                }
            case PayoutFrequencyEnum.Quarterly:
                {
                    var quarterStartMonths = new[] { 1, 4, 7, 10 };
                    var day = Math.Clamp(payoutDay ?? 1, 1, 28);
                    if (!quarterStartMonths.Contains(today.Month) || today.Day != day) return null;
                    var end = new DateOnly(today.Year, today.Month, 1);
                    return new Period(end.AddMonths(-3), end);
                }
            case PayoutFrequencyEnum.Yearly:
                {
                    var day = Math.Clamp(payoutDay ?? 1, 1, 28);
                    if (today.Month != 1 || today.Day != day) return null;
                    var end = new DateOnly(today.Year, 1, 1);
                    return new Period(end.AddMonths(-12), end);
                }
            default:
                return null;
        }
    }

    private static int IsoWeekday(DateOnly date) => ((int)date.DayOfWeek + 6) % 7 + 1; // Mon=1..Sun=7
}
