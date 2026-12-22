using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;
using TMS.Infra.Persistence;

namespace TMS.BAL.Services;

public sealed record CreateAgreementRequest(
    Guid? RenterId, Guid? CustomerId, int RentalVehicleModelId, int RentalPlanId,
    int? AllottedVehicleId = null, Guid? AssignedDriverId = null,
    int? PickupLocationId = null, int? DropoffLocationId = null,
    CustomerType CustomerType = CustomerType.Rider,
    string? AllotmentCondition = null, string? AllotmentPhotos = null);

public sealed record ActivateAgreementRequest(
    int AllottedVehicleId, int? PickupOdometerKm, int? PickupFuelLevelPct,
    DateTimeOffset? StartAt, PaymentMethod DepositMode);

public sealed record CompleteAgreementRequest(int? DropoffOdometerKm, int? DropoffFuelLevelPct);

public sealed record CreateRechargeRequest(int Duration, string DurationUnit, decimal Amount, PaymentMethod Mode);

public sealed record ReportDamageRequest(
    int VehicleId, string Source, string Category, string Description,
    decimal RecoveryAmount, string? Photos = null, int? InspectionId = null);

/// <summary>
/// Rental agreement lifecycle (Phase 6.2/6e). Create → Pending; Activate applies the
/// identity gate, allots the vehicle, snapshots deposit payment (and upfront lease
/// installments); Complete/Terminate release the vehicle and raise excess-mileage /
/// early-termination charges — deposit refunds and damage deductions settle via the
/// rental automation + payment sync workers. No generic update endpoint exists for
/// agreements: every transition is server-validated here.
/// </summary>
public interface IRentalService
{
    Task<RentalAgreement> CreateAgreementAsync(CreateAgreementRequest request, CancellationToken ct = default);
    Task<RentalAgreement> ActivateAsync(int agreementId, ActivateAgreementRequest request, CancellationToken ct = default);
    Task<RentalAgreement> CompleteAsync(int agreementId, CompleteAgreementRequest request, CancellationToken ct = default);
    Task<RentalAgreement> TerminateAsync(int agreementId, string? reason, CancellationToken ct = default);
    Task<RentalRecharge> CreateRechargeAsync(int agreementId, CreateRechargeRequest request, CancellationToken ct = default);
    Task<RentalDamage> ReportDamageAsync(int agreementId, ReportDamageRequest request, CancellationToken ct = default);
    Task<RentalDamage> WaiveDamageAsync(int damageId, CancellationToken ct = default);
}

public sealed class RentalService(
    AppDbContext db, ITenantContext tenant, IPaymentService payments, INotificationService notifications)
    : IRentalService
{
    public async Task<RentalAgreement> CreateAgreementAsync(CreateAgreementRequest request, CancellationToken ct = default)
    {
        var orgId = tenant.OrgId ?? throw new InvalidOperationException("Tenant org is required.");
        var renterId = request.RenterId ?? request.CustomerId
            ?? throw new InvalidOperationException("RenterId or CustomerId is required.");
        if (request.RenterId is { } riderId)
            _ = await db.Riders.FirstOrDefaultAsync(r => r.Id == riderId, ct)
                ?? throw new InvalidOperationException($"Rider {riderId} not found.");
        if (request.CustomerId is { } customerId)
            _ = await db.Customers.FirstOrDefaultAsync(c => c.Id == customerId, ct)
                ?? throw new InvalidOperationException($"Customer {customerId} not found.");
        _ = await db.RentalVehicleModels.FirstOrDefaultAsync(m => m.Id == request.RentalVehicleModelId, ct)
            ?? throw new InvalidOperationException($"Rental vehicle model {request.RentalVehicleModelId} not found.");
        var plan = await db.RentalPlans.FirstOrDefaultAsync(p => p.Id == request.RentalPlanId, ct)
            ?? throw new InvalidOperationException($"Rental plan {request.RentalPlanId} not found.");

        Guid? branchId = tenant.OrgBranchId is { } b && b != Guid.Empty ? b : null;
        if (request.PickupLocationId is { } pickupId)
        {
            var location = await db.ServiceLocations.AsNoTracking().FirstOrDefaultAsync(l => l.Id == pickupId, ct)
                ?? throw new InvalidOperationException($"Pickup location {pickupId} not found.");
            branchId ??= location.OrgBranchId;
        }
        if (request.DropoffLocationId is { } dropoffId)
            _ = await db.ServiceLocations.FirstOrDefaultAsync(l => l.Id == dropoffId, ct)
                ?? throw new InvalidOperationException($"Dropoff location {dropoffId} not found.");
        if (request.AllottedVehicleId is { } vehicleId)
            _ = await db.RentalVehicles.FirstOrDefaultAsync(v => v.Id == vehicleId, ct)
                ?? throw new InvalidOperationException($"Rental vehicle {vehicleId} not found.");
        if (branchId is null || branchId.Value == Guid.Empty)
            throw new InvalidOperationException("Agreement branch cannot be resolved (user branch context or pickup location required).");

        var isLease = plan.PlanType == RentalPlanType.Lease;
        var agreement = new RentalAgreement
        {
            OrgUnitId = orgId,
            OrgBranchId = branchId.Value,
            AgreementRef = string.Empty, // stamped after insert
            AgreementType = isLease ? AgreementType.Lease : AgreementType.Rent,
            CustomerType = request.CustomerType,
            RenterId = renterId,
            RentalVehicleModelId = request.RentalVehicleModelId,
            RentalPlanId = plan.Id,
            Duration = plan.Duration,
            DurationUnit = isLease ? "months" : "days",
            Rate = plan.Rate,
            SecurityDeposit = plan.SecurityDeposit,
            TotalPayable = plan.Rate * plan.Duration,
            CurrencyCode = plan.CurrencyCode,
            InstallmentGenerationMode = plan.InstallmentGenerationMode,
            IncludedMileageKm = plan.IncludedMileageKm,
            ExcessMileageRate = plan.ExcessMileageRate,
            AssignedDriverId = request.AssignedDriverId,
            PickupLocationId = request.PickupLocationId,
            DropoffLocationId = request.DropoffLocationId,
            AllotmentCondition = request.AllotmentCondition,
            AllotmentPhotos = request.AllotmentPhotos,
            TermsAccepted = true,
            AgreementDate = DateTimeOffset.UtcNow,
            AgreementStatus = RentalStatus.Pending,
            PaymentStatus = PaymentStatus.Pending,
        };
        db.RentalAgreements.Add(agreement);
        await db.SaveChangesAsync(ct);
        agreement.AgreementRef = $"RA-{DateTimeOffset.UtcNow.Year}-{agreement.Id}";
        await db.SaveChangesAsync(ct);
        return agreement;
    }

    public async Task<RentalAgreement> ActivateAsync(int agreementId, ActivateAgreementRequest request, CancellationToken ct = default)
    {
        var agreement = await db.RentalAgreements.FirstOrDefaultAsync(a => a.Id == agreementId, ct)
            ?? throw new InvalidOperationException($"Agreement {agreementId} not found.");
        if (agreement.AgreementStatus is not (RentalStatus.Pending or RentalStatus.Confirmed))
            throw new InvalidOperationException($"Agreement {agreementId} is {agreement.AgreementStatus}; only Pending/Confirmed can be activated.");
        if (request.PickupOdometerKm is null)
            throw new InvalidOperationException("Pickup odometer reading is required at activation.");

        var branch = await GetBranchAsync(agreement.OrgBranchId, ct);
        // Identity gate applies to rider renters only — customer KYC is document-based.
        if (await RenterRecipient.KindAsync(db, agreement.RenterId, ct) == RecipientKind.Rider)
            await EnsureIdentityGateAsync(agreement, branch, ct);

        var vehicle = await db.RentalVehicles.FirstOrDefaultAsync(v => v.Id == request.AllottedVehicleId, ct)
            ?? throw new InvalidOperationException($"Rental vehicle {request.AllottedVehicleId} not found.");
        if (vehicle.FleetStatus != FleetStatus.Available || vehicle.ActiveAgreementId is not null)
            throw new InvalidOperationException($"Vehicle {vehicle.FleetCode} is not available for allotment.");

        var plan = agreement.RentalPlanId is { } planId
            ? await db.RentalPlans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == planId, ct) : null;

        var startAt = request.StartAt ?? DateTimeOffset.UtcNow;
        agreement.StartAt = startAt;
        agreement.PickupAt = startAt;
        agreement.PickupOdometerKm = request.PickupOdometerKm;
        agreement.PickupFuelLevelPct = request.PickupFuelLevelPct;
        agreement.AllottedVehicleId = vehicle.Id;
        agreement.AllottedRegNumber = vehicle.RegistrationNumber;
        agreement.AllottedFleetCode = vehicle.FleetCode;
        agreement.ExpiryAt = agreement.DurationUnit == "months"
            ? BranchCalendar.AddMonths(startAt, agreement.Duration, branch?.TimeZoneId)
            : startAt.AddDays(agreement.Duration);
        agreement.AgreementStatus = RentalStatus.Active;

        vehicle.FleetStatus = FleetStatus.Allotted;
        vehicle.AssignedRenterId = agreement.RenterId;
        vehicle.ActiveAgreementId = agreement.Id;
        await db.SaveChangesAsync(ct);

        if (agreement.SecurityDeposit > 0)
            await payments.CreatePaymentAsync(agreement, PaymentType.SecurityDeposit, agreement.SecurityDeposit,
                request.DepositMode, agreement.Id.ToString(), $"deposit-{agreement.Id}", "Security deposit", ct);

        if (agreement.AgreementType == AgreementType.Lease
            && agreement.InstallmentGenerationMode == InstallmentGenerationMode.UpfrontSchedule)
        {
            var termMonths = plan?.MaxLeaseMonths ?? agreement.Duration;
            for (var n = 1; n <= termMonths; n++)
            {
                await payments.CreatePaymentAsync(agreement, PaymentType.LeaseInstallment,
                    InstallmentAmount(agreement, termMonths, n), PaymentMethod.Online,
                    agreement.Id.ToString(), $"lease-{agreement.Id}-{n}", $"Lease installment {n}/{termMonths}", ct);
            }
        }

        await notifications.CreateAsync(agreement.OrgUnitId, agreement.OrgBranchId,
            await RenterRecipient.KindAsync(db, agreement.RenterId, ct),
            agreement.RenterId.ToString(), NotificationType.General,
            $"Agreement {agreement.AgreementRef} active", "Your rental agreement is now active.", ct);
        return agreement;
    }

    public async Task<RentalAgreement> CompleteAsync(int agreementId, CompleteAgreementRequest request, CancellationToken ct = default)
    {
        var agreement = await LoadActiveAgreementAsync(agreementId, ct);
        var plan = agreement.RentalPlanId is { } planId
            ? await db.RentalPlans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == planId, ct) : null;

        var hasMileageTerms = agreement.IncludedMileageKm is not null || agreement.ExcessMileageRate is not null
            || plan?.IncludedMileageKm is not null || plan?.ExcessMileageRate is not null;
        if (hasMileageTerms)
        {
            if (request.DropoffOdometerKm is null)
                throw new InvalidOperationException("Dropoff odometer reading is required: the plan has mileage terms.");
            if (agreement.PickupOdometerKm is null)
                throw new InvalidOperationException("Pickup odometer reading is missing on this agreement.");
            agreement.DropoffOdometerKm = request.DropoffOdometerKm;
            agreement.TotalMileageUsedKm = request.DropoffOdometerKm.Value - agreement.PickupOdometerKm.Value;
            if (agreement.TotalMileageUsedKm < 0)
                throw new InvalidOperationException("Dropoff odometer cannot be less than pickup odometer.");

            var included = agreement.IncludedMileageKm ?? plan?.IncludedMileageKm;
            var rate = agreement.ExcessMileageRate ?? plan?.ExcessMileageRate;
            if (included is not null && rate is not null && agreement.TotalMileageUsedKm.Value > included.Value)
            {
                var excessKm = agreement.TotalMileageUsedKm.Value - included.Value;
                await payments.CreatePaymentAsync(agreement, PaymentType.ExcessMileage, excessKm * rate.Value,
                    PaymentMethod.Online, agreement.Id.ToString(), $"excess-{agreement.Id}",
                    $"Excess mileage {excessKm} km", ct);
            }
        }
        else if (request.DropoffOdometerKm is not null && agreement.PickupOdometerKm is not null)
        {
            agreement.DropoffOdometerKm = request.DropoffOdometerKm;
            agreement.TotalMileageUsedKm = request.DropoffOdometerKm.Value - agreement.PickupOdometerKm.Value;
        }

        agreement.DropoffOdometerKm ??= request.DropoffOdometerKm;
        agreement.DropoffFuelLevelPct = request.DropoffFuelLevelPct;
        agreement.DropoffAt = DateTimeOffset.UtcNow;
        agreement.CompletedAt = DateTimeOffset.UtcNow;
        agreement.AgreementStatus = RentalStatus.Completed;
        await ReleaseVehicleAsync(agreement, ct);
        await db.SaveChangesAsync(ct);

        await notifications.CreateAsync(agreement.OrgUnitId, agreement.OrgBranchId,
            await RenterRecipient.KindAsync(db, agreement.RenterId, ct),
            agreement.RenterId.ToString(), NotificationType.DepositRefund,
            $"Agreement {agreement.AgreementRef} completed", "Deposit refund (if any) is being processed.", ct);
        return agreement;
    }

    public async Task<RentalAgreement> TerminateAsync(int agreementId, string? reason, CancellationToken ct = default)
    {
        var agreement = await LoadActiveAgreementAsync(agreementId, ct);
        var branch = await GetBranchAsync(agreement.OrgBranchId, ct);
        var today = BranchCalendar.Today(branch?.TimeZoneId);
        var plan = agreement.RentalPlanId is { } planId
            ? await db.RentalPlans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == planId, ct) : null;

        if (plan?.EarlyTerminationFeePct is { } pct && pct > 0)
        {
            var settledInstallments = await db.RentalPayments.AsNoTracking()
                .Where(p => p.ReferenceId == agreement.Id.ToString() && p.Type == PaymentType.LeaseInstallment
                    && p.Status == PaymentStatus.Success)
                .SumAsync(p => p.Amount, ct);
            var fee = Math.Max(agreement.TotalPayable * pct / 100m - settledInstallments, 0m);
            if (fee > 0)
                await payments.CreatePaymentAsync(agreement, PaymentType.EarlyTerminationFee, fee,
                    PaymentMethod.Online, agreement.Id.ToString(), $"earlyterm-{agreement.Id}",
                    "Early termination fee", ct);
        }

        // Cancel not-yet-due upfront installments; already-due amounts stay payable.
        var anchor = agreement.StartAt is { } start ? BranchCalendar.ZonedDate(start, branch?.TimeZoneId) : today;
        var pendingInstallments = await db.RentalPayments
            .Where(p => p.ReferenceId == agreement.Id.ToString() && p.Type == PaymentType.LeaseInstallment
                && p.Status == PaymentStatus.Pending)
            .ToListAsync(ct);
        foreach (var installment in pendingInstallments)
        {
            var n = ParseInstallmentNumber(installment.IdempotencyKey) ?? 1;
            if (BranchCalendar.AddMonthsAnchored(anchor, n - 1) > today)
                installment.Status = PaymentStatus.Cancelled;
        }

        agreement.AgreementStatus = RentalStatus.Terminated;
        agreement.CompletedAt = DateTimeOffset.UtcNow;
        agreement.TerminationDetails = reason;
        await ReleaseVehicleAsync(agreement, ct);
        await db.SaveChangesAsync(ct);
        return agreement;
    }

    public async Task<RentalRecharge> CreateRechargeAsync(int agreementId, CreateRechargeRequest request, CancellationToken ct = default)
    {
        var agreement = await LoadActiveAgreementAsync(agreementId, ct);
        var branch = await GetBranchAsync(agreement.OrgBranchId, ct);
        var previousExpiry = agreement.ExpiryAt ?? DateTimeOffset.UtcNow;
        var newExpiry = request.DurationUnit == "months"
            ? BranchCalendar.AddMonths(previousExpiry, request.Duration, branch?.TimeZoneId)
            : previousExpiry.AddDays(request.Duration);

        var recharge = new RentalRecharge
        {
            OrgUnitId = agreement.OrgUnitId,
            OrgBranchId = agreement.OrgBranchId,
            RechargeRef = string.Empty,
            AgreementId = agreement.Id,
            RenterId = agreement.RenterId,
            Duration = request.Duration,
            DurationUnit = request.DurationUnit,
            Amount = request.Amount,
            PreviousExpiryAt = previousExpiry,
            NewExpiryAt = newExpiry,
            PaymentStatus = PaymentStatus.Pending,
        };
        db.RentalRecharges.Add(recharge);
        await db.SaveChangesAsync(ct);
        recharge.RechargeRef = $"RR-{DateTimeOffset.UtcNow.Year}-{recharge.Id}";
        await db.SaveChangesAsync(ct);

        await payments.CreatePaymentAsync(agreement, PaymentType.Recharge, request.Amount, request.Mode,
            recharge.Id.ToString(), $"recharge-{recharge.Id}", $"Agreement extension {recharge.RechargeRef}", ct);
        return recharge;
    }

    public async Task<RentalDamage> ReportDamageAsync(int agreementId, ReportDamageRequest request, CancellationToken ct = default)
    {
        var agreement = await db.RentalAgreements.FirstOrDefaultAsync(a => a.Id == agreementId, ct)
            ?? throw new InvalidOperationException($"Agreement {agreementId} not found.");

        var damage = new RentalDamage
        {
            OrgUnitId = agreement.OrgUnitId,
            OrgBranchId = agreement.OrgBranchId,
            DamageRef = string.Empty,
            AgreementId = agreement.Id,
            RenterId = agreement.RenterId,
            VehicleId = request.VehicleId,
            Source = request.Source,
            Category = request.Category,
            Description = request.Description,
            Photos = request.Photos,
            RecoveryAmount = request.RecoveryAmount,
            PaidAmount = 0m,
            OutstandingAmount = request.RecoveryAmount,
            SettlementStatus = DamageSettlement.Pending,
            AuthorizedBy = tenant.ExternalSubject,
            InspectionId = request.InspectionId,
        };
        db.RentalDamages.Add(damage);
        await db.SaveChangesAsync(ct);
        damage.DamageRef = $"DMG-{DateTimeOffset.UtcNow.Year}-{damage.Id}";
        await db.SaveChangesAsync(ct);

        if (request.RecoveryAmount > 0)
            await payments.CreatePaymentAsync(agreement, PaymentType.DamageRecovery, request.RecoveryAmount,
                PaymentMethod.Online, damage.Id.ToString(), $"damage-{damage.Id}",
                $"Damage recovery {damage.DamageRef}", ct);

        await notifications.CreateAsync(agreement.OrgUnitId, agreement.OrgBranchId,
            await RenterRecipient.KindAsync(db, agreement.RenterId, ct),
            agreement.RenterId.ToString(), NotificationType.General,
            $"Damage charge {damage.DamageRef}", $"{request.Category} damage of {request.RecoveryAmount} recorded.", ct);
        return damage;
    }

    public async Task<RentalDamage> WaiveDamageAsync(int damageId, CancellationToken ct = default)
    {
        var damage = await db.RentalDamages.FirstOrDefaultAsync(d => d.Id == damageId, ct)
            ?? throw new InvalidOperationException($"Damage {damageId} not found.");
        if (damage.SettlementStatus is DamageSettlement.Settled or DamageSettlement.Waived)
            throw new InvalidOperationException($"Damage {damageId} is already {damage.SettlementStatus}.");

        damage.SettlementStatus = DamageSettlement.Waived;
        damage.OutstandingAmount = 0m;
        damage.SettledAt = DateTimeOffset.UtcNow;
        var damageRef = damage.Id.ToString();
        var pendingPayments = await db.RentalPayments
            .Where(p => p.Type == PaymentType.DamageRecovery && p.ReferenceId == damageRef && p.Status == PaymentStatus.Pending)
            .ToListAsync(ct);
        foreach (var payment in pendingPayments) payment.Status = PaymentStatus.Cancelled;
        await db.SaveChangesAsync(ct);

        await notifications.CreateAsync(damage.OrgUnitId, damage.OrgBranchId,
            await RenterRecipient.KindAsync(db, damage.RenterId, ct),
            damage.RenterId.ToString(), NotificationType.General,
            $"Damage {damage.DamageRef} waived", "The damage charge has been waived.", ct);
        return damage;
    }

    private async Task<RentalAgreement> LoadActiveAgreementAsync(int agreementId, CancellationToken ct)
    {
        var agreement = await db.RentalAgreements.FirstOrDefaultAsync(a => a.Id == agreementId, ct)
            ?? throw new InvalidOperationException($"Agreement {agreementId} not found.");
        if (agreement.AgreementStatus is not (RentalStatus.Active or RentalStatus.Overdue))
            throw new InvalidOperationException($"Agreement {agreementId} is {agreement.AgreementStatus}; only Active/Overdue agreements can move.");
        return agreement;
    }

    private async Task EnsureIdentityGateAsync(RentalAgreement agreement, OrgBranch? branch, CancellationToken ct)
    {
        var verification = await db.RenterIdentityVerifications.AsNoTracking()
            .FirstOrDefaultAsync(v => v.RenterId == agreement.RenterId, ct);
        var today = BranchCalendar.Today(branch?.TimeZoneId);
        var verified = verification is not null
            && verification.Status == IdentityVerificationStatus.Verified
            && verification.AllDocumentsVerified
            && (verification.ExpiresAt is null || verification.ExpiresAt.Value >= today)
            && (agreement.AgreementType != AgreementType.Lease || verification.BackgroundCheckDone);
        if (!verified)
            throw new InvalidOperationException(
                "Rider identity verification gate failed: verified status, all required documents, non-expired verification (and background check for leases) are required.");
    }

    private async Task ReleaseVehicleAsync(RentalAgreement agreement, CancellationToken ct)
    {
        if (agreement.AllottedVehicleId is not { } vehicleId) return;
        var vehicle = await db.RentalVehicles.FirstOrDefaultAsync(v => v.Id == vehicleId, ct);
        if (vehicle is null) return;
        vehicle.FleetStatus = FleetStatus.Available;
        vehicle.AssignedRenterId = null;
        vehicle.ActiveAgreementId = null;
    }

    private async Task<OrgBranch?> GetBranchAsync(Guid branchId, CancellationToken ct)
        => await db.OrgBranches.AsNoTracking().FirstOrDefaultAsync(b => b.Id == branchId, ct);

    internal static decimal InstallmentAmount(RentalAgreement agreement, int termMonths, int n)
    {
        var baseAmount = Math.Round(agreement.TotalPayable / termMonths, 2);
        return n < termMonths ? baseAmount : agreement.TotalPayable - baseAmount * (termMonths - 1);
    }

    internal static int? ParseInstallmentNumber(string idempotencyKey)
        => int.TryParse(idempotencyKey.Split('-').LastOrDefault(), out var n) ? n : null;
}
