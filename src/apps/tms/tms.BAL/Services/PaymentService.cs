using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.EnricherAi;
using Shared.Infra.Persistence.DbContext;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;

namespace TMS.BAL.Services;

/// <summary>
/// Rental payment creation + enricher-ai-extension sync (Phases 6c/6e).
/// ReferenceId convention: Recharge → recharge id; DamageRecovery → damage id;
/// every other type → agreement id. Cash payments are employee-recorded at creation
/// (Success) and only need voucher sync; Online/EnricherAiPay execute in
/// enricher-ai-extension and are confirmed by this service's polling.
/// </summary>
public interface IPaymentService
{
    Task<RentalPayment> CreatePaymentAsync(RentalAgreement agreement, PaymentType type, decimal amount,
        PaymentMethod mode, string? referenceId, string idempotencyKey, string? notes = null, CancellationToken ct = default);

    /// <summary>Staff records a cash settlement (API context). Applies settlement side-effects immediately.</summary>
    Task<RentalPayment> RecordCashAsync(int paymentId, CancellationToken ct = default);

    /// <summary>Worker cycle for one branch: execute pending online/AiPay payments, pollconfirm, post vouchers, settle side-effects.</summary>
    Task SyncBranchAsync(SeedReq req, CancellationToken ct = default);

    /// <summary>Recomputes PaidAmount/Outstanding/settlement state from linked successful DamageRecovery payments.</summary>
    Task RecomputeDamageAsync(RentalDamage damage, CancellationToken ct = default);
}

public sealed class PaymentService(
    IAppDbContext db, ITenantContext tenant, IEnricherAiClient aiClient,
    INotificationService notifications, ILogger<PaymentService> logger) : IPaymentService
{
    private static readonly string[] SuccessStatuses = ["Success", "Succeeded", "Completed", "Confirmed", "Paid"];

    public async Task<RentalPayment> CreatePaymentAsync(RentalAgreement agreement, PaymentType type, decimal amount,
        PaymentMethod mode, string? referenceId, string idempotencyKey, string? notes = null, CancellationToken ct = default)
    {
        var existing = await db.Set<RentalPayment>().FirstOrDefaultAsync(p => p.IdempotencyKey == idempotencyKey, ct);
        if (existing is not null) return existing;

        var recordedCash = mode == PaymentMethod.Cash;
        var payment = new RentalPayment
        {
            OrgUnitId = agreement.OrgUnitId,
            OrgBranchId = agreement.OrgBranchId,
            TransactionId = string.Empty, // stamped after insert (needs generated Id)
            IdempotencyKey = idempotencyKey,
            RenterId = agreement.RenterId,
            Type = type,
            Mode = mode,
            Amount = amount,
            Status = recordedCash ? PaymentStatus.Success : PaymentStatus.Pending,
            ReferenceId = referenceId,
            Notes = notes,
            VerifiedServerSide = recordedCash,
            ProcessedAt = recordedCash ? DateTimeOffset.UtcNow : null,
        };
        db.Set<RentalPayment>().Add(payment);
        await db.SaveChangesAsync(ct);
        payment.TransactionId = $"TXN-{payment.Id}";
        await db.SaveChangesAsync(ct);
        return payment;
    }

    public async Task<RentalPayment> RecordCashAsync(int paymentId, CancellationToken ct = default)
    {
        var payment = await db.Set<RentalPayment>().FirstOrDefaultAsync(p => p.Id == paymentId, ct)
            ?? throw new InvalidOperationException($"Rental payment {paymentId} not found.");
        if (payment.Status != PaymentStatus.Pending)
            throw new InvalidOperationException($"Payment {paymentId} is {payment.Status}; only Pending payments can be cash-recorded.");

        payment.Mode = PaymentMethod.Cash;
        payment.Status = PaymentStatus.Success;
        payment.VerifiedServerSide = true;
        payment.ProcessedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);

        await ApplySuccessSideEffectsAsync(payment, ct);
        await db.SaveChangesAsync(ct);
        _ = tenant;
        return payment;
    }

    public async Task SyncBranchAsync(SeedReq req, CancellationToken ct = default)
    {
        var payments = await db.Set<RentalPayment>()
            .Where(p => p.OrgUnitId == req.OrgId && p.OrgBranchId == req.OrgBranchId && !p.IsDeleted)
            .ToListAsync(ct);

        foreach (var payment in payments)
        {
            try
            {
                if (payment.Status == PaymentStatus.Pending
                    && payment.Mode is PaymentMethod.Online or PaymentMethod.EnricherAiPay)
                {
                    if (payment.ExternalPaymentRef is null)
                    {
                        var currency = await ResolveCurrencyAsync(payment, ct);
                        var paymentRequest = new PaymentRequestDto(
                            payment.IdempotencyKey,
                            payment.Amount,
                            currency,
                            (int)payment.Mode,
                            payment.RenterId.ToString(),
                            payment.Notes ?? payment.Type.ToString()
                        );
                        var created = await aiClient.CreatePaymentRequestAsync(paymentRequest, ct);

                        if (!string.IsNullOrWhiteSpace(created?.ExternalPaymentRef))
                            payment.ExternalPaymentRef = created.ExternalPaymentRef;
                        await db.SaveChangesAsync(ct);
                    }

                    if (payment.ExternalPaymentRef is not null)
                        await PollConfirmAsync(payment, ct);
                }

                if (payment.Status == PaymentStatus.Success && payment.Type == PaymentType.DamageRecovery
                    && int.TryParse(payment.ReferenceId, out var damageId))
                {
                    var damage = await db.Set<RentalDamage>().FirstOrDefaultAsync(d => d.Id == damageId, ct);
                    if (damage is not null) await RecomputeDamageAsync(damage, ct);
                }

                if (payment.Status == PaymentStatus.Success && payment.ExternalVoucherRef is null)
                {
                    var currency = await ResolveCurrencyAsync(payment, ct);
                    var voucherRequest = new VoucherRequestDto(
                        $"voucher-{payment.IdempotencyKey}",
                        payment.Amount,
                        currency,
                        (int)payment.Mode,
                        payment.ExternalPaymentRef,
                        $"{payment.Type} payment {payment.TransactionId}"
                    );

                    var voucherRef = await aiClient.CreateVoucherAsync(voucherRequest, ct);
                    if (!string.IsNullOrWhiteSpace(voucherRef))
                    {
                        payment.ExternalVoucherRef = voucherRef;
                        if (payment.Type == PaymentType.Refund) payment.Status = PaymentStatus.Refunded;
                        await db.SaveChangesAsync(ct);
                    }
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Payment sync failed for payment {PaymentId} ({Key})", payment.Id, payment.IdempotencyKey);
                db.ClearTracked();
            }
        }
    }

    private async Task PollConfirmAsync(RentalPayment payment, CancellationToken ct)
    {
        var status = await aiClient.GetPaymentStatusAsync(payment.IdempotencyKey, ct);
        if (status is null) return;

        if (IsSuccess(status))
        {
            payment.Status = PaymentStatus.Success;
            payment.ProcessedAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync(ct);
            await ApplySuccessSideEffectsAsync(payment, ct);
            await db.SaveChangesAsync(ct);
            await notifications.CreateAsync(payment.OrgUnitId, payment.OrgBranchId,
                await RenterRecipient.KindAsync(db, payment.RenterId, ct),
                payment.RenterId.ToString(), NotificationType.PaymentConfirmed,
                $"Payment confirmed {payment.TransactionId}", $"{payment.Type} payment of {payment.Amount} confirmed.", ct);
        }
        else if (string.Equals(status.Status, "Failed", StringComparison.OrdinalIgnoreCase))
        {
            payment.Status = PaymentStatus.Failed;
            await db.SaveChangesAsync(ct);
        }
    }

    private static bool IsSuccess(PaymentStatusDto status)
        => status.ConfirmedAmount is > 0
           || SuccessStatuses.Any(s => string.Equals(status.Status, s, StringComparison.OrdinalIgnoreCase));

    /// <summary>Side-effects of a newly successful payment: recharge extension, damage settlement, agreement payment status.</summary>
    private async Task ApplySuccessSideEffectsAsync(RentalPayment payment, CancellationToken ct)
    {
        var agreementId = await ResolveAgreementIdAsync(payment, ct);
        if (payment.Type == PaymentType.Recharge && int.TryParse(payment.ReferenceId, out var rechargeId))
        {
            var recharge = await db.Set<RentalRecharge>().FirstOrDefaultAsync(r => r.Id == rechargeId, ct);
            if (recharge is not null)
            {
                recharge.PaymentStatus = PaymentStatus.Success;
                recharge.TransactionId = payment.TransactionId;
                recharge.UnblockedVehicle = true;
                var agreement = await db.Set<RentalAgreement>().FirstOrDefaultAsync(a => a.Id == recharge.AgreementId, ct);
                if (agreement is not null)
                {
                    agreement.ExpiryAt = recharge.NewExpiryAt;
                    if (agreement.AgreementStatus == RentalStatus.Overdue)
                        agreement.AgreementStatus = RentalStatus.Active;
                    agreementId = agreement.Id;
                }
            }
        }

        if (payment.Type == PaymentType.DamageRecovery
            && int.TryParse(payment.ReferenceId, out var damageId))
        {
            var damage = await db.Set<RentalDamage>().FirstOrDefaultAsync(d => d.Id == damageId, ct);
            if (damage is not null)
            {
                await RecomputeDamageAsync(damage, ct);
                agreementId = damage.AgreementId;
            }
        }

        if (agreementId is not null)
        {
            var agreement = await db.Set<RentalAgreement>().FirstOrDefaultAsync(a => a.Id == agreementId.Value, ct);
            if (agreement is not null)
                await RecomputeAgreementPaymentStatusAsync(agreement, ct);
        }
    }

    public async Task RecomputeDamageAsync(RentalDamage damage, CancellationToken ct = default)
    {
        if (damage.SettlementStatus == DamageSettlement.Waived) return;

        var damageRef = damage.Id.ToString();
        var paid = await db.Set<RentalPayment>().AsNoTracking()
            .Where(p => p.Type == PaymentType.DamageRecovery && p.ReferenceId == damageRef && p.Status == PaymentStatus.Success)
            .SumAsync(p => p.Amount, ct);
        damage.PaidAmount = paid;
        damage.OutstandingAmount = Math.Max(damage.RecoveryAmount - paid, 0m);
        damage.SettlementStatus = damage.OutstandingAmount == 0m
            ? DamageSettlement.Settled
            : paid > 0 ? DamageSettlement.Partial : DamageSettlement.Pending;
        if (damage.SettlementStatus == DamageSettlement.Settled && damage.SettledAt is null)
            damage.SettledAt = DateTimeOffset.UtcNow;
    }

    private async Task RecomputeAgreementPaymentStatusAsync(RentalAgreement agreement, CancellationToken ct)
    {
        var agreementRef = agreement.Id.ToString();
        var payments = await db.Set<RentalPayment>().AsNoTracking()
            .Where(p => p.ReferenceId == agreementRef && p.Type != PaymentType.Refund)
            .ToListAsync(ct);
        if (payments.Count == 0) return;

        agreement.PaymentStatus = payments.Any(p => p.Status == PaymentStatus.Pending)
            ? PaymentStatus.Pending
            : payments.Any(p => p.Status == PaymentStatus.Failed)
                ? PaymentStatus.Failed
                : payments.All(p => p.Status is PaymentStatus.Success or PaymentStatus.Cancelled)
                    ? PaymentStatus.Success
                    : agreement.PaymentStatus;
    }

    private async Task<int?> ResolveAgreementIdAsync(RentalPayment payment, CancellationToken ct)
    {
        if (payment.Type == PaymentType.Recharge && int.TryParse(payment.ReferenceId, out var rechargeId))
            return await db.Set<RentalRecharge>().AsNoTracking().Where(r => r.Id == rechargeId).Select(r => (int?)r.AgreementId).FirstOrDefaultAsync(ct);
        if (payment.Type == PaymentType.DamageRecovery && int.TryParse(payment.ReferenceId, out var damageId))
            return await db.Set<RentalDamage>().AsNoTracking().Where(d => d.Id == damageId).Select(d => (int?)d.AgreementId).FirstOrDefaultAsync(ct);
        return int.TryParse(payment.ReferenceId, out var agreementId) ? agreementId : null;
    }

    private async Task<string?> ResolveCurrencyAsync(RentalPayment payment, CancellationToken ct)
    {
        var agreementId = await ResolveAgreementIdAsync(payment, ct);
        if (agreementId is null) return null;
        return await db.Set<RentalAgreement>().AsNoTracking()
            .Where(a => a.Id == agreementId.Value).Select(a => a.CurrencyCode).FirstOrDefaultAsync(ct);
    }
}
