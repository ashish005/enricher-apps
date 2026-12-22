using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.EnricherAi;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.DomainEntities.Rental.Events;
using TMS.Enums;
using TMS.Infra.Persistence;


namespace TMS.BAL.Services;

/// <summary>
/// Rental automation (Phase 6e): overdue flagging + automatic daily late-fee accrual,
/// rolling/upfront lease installment generation, damage settlement recomputation and
/// completion deposit refunds. Every generated row is idempotency-keyed, so hourly
/// runs (and retries) never double-accrue; human involvement is exception-only.
/// </summary>
public interface IRentalAutomationService
{
    Task RunBranchAsync(OrgBranch branch, CancellationToken ct = default);
}

public sealed class RentalAutomationService(
    AppDbContext db, IPaymentService payments, INotificationService notifications,
    IEnricherAiClient aiClient, ILogger<RentalAutomationService> logger) : IRentalAutomationService
{
    public async Task RunBranchAsync(OrgBranch branch, CancellationToken ct = default)
    {
        var today = BranchCalendar.Today(branch.TimeZoneId);
        await AccrueOverdueAndLateFeesAsync(branch, today, ct);
        await GenerateLeaseInstallmentsAsync(branch, today, ct);
        await RecomputeDamagesAsync(branch, ct);
        await QueueCompletionRefundsAsync(branch, ct);
    }

    private async Task AccrueOverdueAndLateFeesAsync(OrgBranch branch, DateOnly today, CancellationToken ct)
    {
        var agreements = await db.RentalAgreements
            .Where(a => a.OrgUnitId == branch.OrgUnitId && a.OrgBranchId == branch.Id && !a.IsDeleted
                && (a.AgreementStatus == RentalStatus.Active || a.AgreementStatus == RentalStatus.Overdue)
                && a.ExpiryAt != null)
            .ToListAsync(ct);

        foreach (var agreement in agreements)
        {
            try
            {
                var expiryDate = BranchCalendar.ZonedDate(agreement.ExpiryAt!.Value, branch.TimeZoneId);
                if (expiryDate >= today) continue;

                if (agreement.AgreementStatus == RentalStatus.Active)
                {
                    agreement.TransitionTo(RentalStatus.Overdue);
                    await db.SaveChangesAsync(ct);
                }

                await notifications.CreateOncePerDayAsync(branch.OrgUnitId, branch.Id, branch.TimeZoneId,
                    await RenterRecipient.KindAsync(db, agreement.RenterId, ct), agreement.RenterId.ToString(), NotificationType.AgreementOverdue,
                    $"Agreement {agreement.AgreementRef} overdue",
                    $"Agreement {agreement.AgreementRef} expired on {expiryDate:yyyy-MM-dd}.", ct);

                var plan = agreement.RentalPlanId is { } planId
                    ? await db.RentalPlans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == planId, ct) : null;
                if (plan is null || plan.LateFeeRatePerDay <= 0) continue;

                for (var day = expiryDate.AddDays(plan.LateFeeGraceDays + 1); day <= today; day = day.AddDays(1))
                {
                    var key = $"latefee-{agreement.Id}-{day:yyyyMMdd}";
                    var exists = await db.RentalPayments.AsNoTracking().AnyAsync(p => p.IdempotencyKey == key, ct);
                    if (exists) continue;

                    var accrued = await db.RentalPayments.AsNoTracking()
                        .Where(p => p.ReferenceId == agreement.Id.ToString() && p.Type == PaymentType.LateFee)
                        .SumAsync(p => p.Amount, ct);
                    var amount = plan.LateFeeRatePerDay;
                    if (plan.LateFeeCapAmount is { } cap)
                    {
                        var remaining = cap - accrued;
                        if (remaining <= 0) break;
                        amount = Math.Min(amount, remaining);
                    }

                    var payment = await payments.CreatePaymentAsync(agreement, PaymentType.LateFee, amount,
                        PaymentMethod.Online, agreement.Id.ToString(), key, $"Late fee for {day:yyyy-MM-dd}", ct);
                    await RequestFinanceDocumentAsync(payment, agreement, key, ct);
                }

                await notifications.CreateOncePerDayAsync(branch.OrgUnitId, branch.Id, branch.TimeZoneId,
                    await RenterRecipient.KindAsync(db, agreement.RenterId, ct), agreement.RenterId.ToString(), NotificationType.LateFeeAccrued,
                    $"Late fee accruing {agreement.AgreementRef}",
                    $"Daily late fees are accruing on agreement {agreement.AgreementRef}.", ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Overdue accrual failed for agreement {AgreementId}", agreement.Id);
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task GenerateLeaseInstallmentsAsync(OrgBranch branch, DateOnly today, CancellationToken ct)
    {
        var agreements = await db.RentalAgreements
            .Where(a => a.OrgUnitId == branch.OrgUnitId && a.OrgBranchId == branch.Id && !a.IsDeleted
                && a.AgreementType == AgreementType.Lease && a.StartAt != null
                && (a.AgreementStatus == RentalStatus.Active || a.AgreementStatus == RentalStatus.Overdue))
            .ToListAsync(ct);

        foreach (var agreement in agreements)
        {
            try
            {
                var plan = agreement.RentalPlanId is { } planId
                    ? await db.RentalPlans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == planId, ct) : null;
                var termMonths = plan?.MaxLeaseMonths ?? (agreement.DurationUnit == "months" ? agreement.Duration : 0);
                if (termMonths <= 0) continue;

                var anchor = BranchCalendar.ZonedDate(agreement.StartAt!.Value, branch.TimeZoneId);
                for (var n = 1; n <= termMonths; n++)
                {
                    var key = $"lease-{agreement.Id}-{n}";
                    if (await db.RentalPayments.AsNoTracking().AnyAsync(p => p.IdempotencyKey == key, ct)) continue;
                    var due = BranchCalendar.AddMonthsAnchored(anchor, n - 1);
                    if (agreement.InstallmentGenerationMode == InstallmentGenerationMode.Rolling && due > today) break;
                    var installmentAmount = RentalService.InstallmentAmount(agreement, termMonths, n);
                    await payments.CreatePaymentAsync(agreement, PaymentType.LeaseInstallment,
                        installmentAmount, PaymentMethod.Online,
                        agreement.Id.ToString(), key, $"Lease installment {n}/{termMonths}", ct);
                    agreement.AddDomainEvent(new LeaseInstallmentGenerated
                    {
                        AgreementId = agreement.Id,
                        AgreementRef = agreement.AgreementRef,
                        InstallmentNumber = n,
                        Amount = installmentAmount,
                        CurrencyCode = agreement.CurrencyCode,
                        DueDate = due,
                    });
                }

                // Unpaid installment past due feeds late-fee accrual (only while the agreement itself is not expired).
                var expired = agreement.ExpiryAt is { } exp && BranchCalendar.ZonedDate(exp, branch.TimeZoneId) < today;
                if (expired || plan is null || plan.LateFeeRatePerDay <= 0) continue;

                var oldestUnpaid = await db.RentalPayments.AsNoTracking()
                    .Where(p => p.ReferenceId == agreement.Id.ToString() && p.Type == PaymentType.LeaseInstallment
                        && p.Status == PaymentStatus.Pending)
                    .OrderBy(p => p.Id)
                    .FirstOrDefaultAsync(ct);
                if (oldestUnpaid?.IdempotencyKey is not string oldestKey) continue;
                var nOldest = RentalService.ParseInstallmentNumber(oldestKey) ?? 1;
                var oldestDue = BranchCalendar.AddMonthsAnchored(anchor, nOldest - 1);
                for (var day = oldestDue.AddDays(plan.LateFeeGraceDays + 1); day <= today; day = day.AddDays(1))
                {
                    var key = $"latefee-{agreement.Id}-i{nOldest}-{day:yyyyMMdd}";
                    if (await db.RentalPayments.AsNoTracking().AnyAsync(p => p.IdempotencyKey == key, ct)) continue;
                    var accrued = await db.RentalPayments.AsNoTracking()
                        .Where(p => p.ReferenceId == agreement.Id.ToString() && p.Type == PaymentType.LateFee)
                        .SumAsync(p => p.Amount, ct);
                    if (plan.LateFeeCapAmount is { } cap && accrued >= cap) break;
                    var amount = plan.LateFeeRatePerDay;
                    if (plan.LateFeeCapAmount is { } cap2) amount = Math.Min(amount, cap2 - accrued);
                    await payments.CreatePaymentAsync(agreement, PaymentType.LateFee, amount,
                        PaymentMethod.Online, agreement.Id.ToString(), key, $"Late fee (installment {nOldest}) {day:yyyy-MM-dd}", ct);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Lease installment generation failed for agreement {AgreementId}", agreement.Id);
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task RecomputeDamagesAsync(OrgBranch branch, CancellationToken ct)
    {
        var damages = await db.RentalDamages
            .Where(d => d.OrgUnitId == branch.OrgUnitId && d.OrgBranchId == branch.Id && !d.IsDeleted
                && d.SettlementStatus != DamageSettlement.Waived)
            .ToListAsync(ct);
        foreach (var damage in damages)
        {
            await payments.RecomputeDamageAsync(damage, ct);
        }
        await db.SaveChangesAsync(ct);
    }

    private async Task QueueCompletionRefundsAsync(OrgBranch branch, CancellationToken ct)
    {
        var agreements = await db.RentalAgreements.AsNoTracking()
            .Where(a => a.OrgUnitId == branch.OrgUnitId && a.OrgBranchId == branch.Id && !a.IsDeleted
                && (a.AgreementStatus == RentalStatus.Completed || a.AgreementStatus == RentalStatus.Terminated)
                && a.SecurityDeposit > 0)
            .ToListAsync(ct);

        foreach (var agreement in agreements)
        {
            try
            {
                var agreementRef = agreement.Id.ToString();
                var refundExists = await db.RentalPayments.AsNoTracking()
                    .AnyAsync(p => p.Type == PaymentType.Refund && p.ReferenceId == agreementRef
                        && p.Status != PaymentStatus.Cancelled, ct);
                if (refundExists) continue;

                var held = await db.RentalPayments.AsNoTracking()
                    .Where(p => p.ReferenceId == agreementRef && p.Type == PaymentType.SecurityDeposit
                        && p.Status == PaymentStatus.Success)
                    .SumAsync(p => p.Amount, ct);
                if (held <= 0) continue;

                var damages = await db.RentalDamages.AsNoTracking()
                    .Where(d => d.AgreementId == agreement.Id && d.SettlementStatus != DamageSettlement.Waived)
                    .ToListAsync(ct);
                var damageOutstanding = damages.Sum(d => Math.Max(d.RecoveryAmount - d.PaidAmount, 0m));
                var pendingCharges = await db.RentalPayments.AsNoTracking()
                    .Where(p => p.ReferenceId == agreementRef && p.Status == PaymentStatus.Pending
                        && (p.Type == PaymentType.LateFee || p.Type == PaymentType.ExcessMileage
                            || p.Type == PaymentType.EarlyTerminationFee))
                    .SumAsync(p => p.Amount, ct);

                var refundAmount = held - damageOutstanding - pendingCharges;
                if (refundAmount <= 0) continue; // shortfall stays outstanding; no negative refund

                // Tracked agreement instance needed for OrgUnit/branch stamping in CreatePayment.
                var tracked = await db.RentalAgreements.FirstOrDefaultAsync(a => a.Id == agreement.Id, ct);
                if (tracked is null) continue;
                await payments.CreatePaymentAsync(tracked, PaymentType.Refund, refundAmount,
                    PaymentMethod.EnricherAiPay, agreementRef, $"refund-{agreement.Id}",
                    "Security deposit refund", ct);
                tracked.AddDomainEvent(new DepositRefundQueued
                {
                    AgreementId = agreement.Id,
                    AgreementRef = agreement.AgreementRef,
                    RenterId = agreement.RenterId,
                    RefundAmount = refundAmount,
                    CurrencyCode = agreement.CurrencyCode,
                });
                await notifications.CreateAsync(branch.OrgUnitId, branch.Id,
                    await RenterRecipient.KindAsync(db, agreement.RenterId, ct),
                    agreement.RenterId.ToString(), NotificationType.DepositRefund,
                    $"Deposit refund {agreement.AgreementRef}",
                    $"A deposit refund of {refundAmount} {agreement.CurrencyCode} is being processed.", ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Completion refund queue failed for agreement {AgreementId}", agreement.Id);
                db.ChangeTracker.Clear();
            }
        }
    }

    private async Task RequestFinanceDocumentAsync(RentalPayment payment, RentalAgreement agreement, string key, CancellationToken ct)
    {
        try
        {
            if (payment.ExternalInvoiceId is not null) return;
            var documentId = await aiClient.CreateFinanceDocumentAsync(new FinanceDocumentRequestDto(
                key, "Receivable", payment.Amount, agreement.CurrencyCode,
                agreement.RenterId.ToString(), $"Late fee accrual {agreement.AgreementRef}"), ct);
            if (!string.IsNullOrWhiteSpace(documentId))
            {
                payment.ExternalInvoiceId = documentId;
                await db.SaveChangesAsync(ct);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Finance document request failed for late fee {Key}", key);
        }
    }
}
