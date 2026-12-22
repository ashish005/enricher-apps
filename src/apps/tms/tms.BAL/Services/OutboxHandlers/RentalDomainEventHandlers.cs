using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.EnricherAi;
using Shared.Infra.Messaging.Handlers;
using Shared.Infra.Persistence.DbContext;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.DomainEntities.Rental.Events;
using TMS.Enums;

namespace TMS.BAL.Services.OutboxHandlers;

/// <summary>
/// Handles <see cref="RentalAgreementStatusChanged"/> domain events by notifying
/// the renter of the status transition (active → overdue, etc.).
/// </summary>
public sealed class RentalAgreementStatusChangedHandler(
    ILogger<RentalAgreementStatusChangedHandler> logger)
    : OutboxHandlerBase<RentalAgreementStatusChanged>
{
    public override async Task HandleAsync(IServiceProvider services, RentalAgreementStatusChanged payload,
        OutboxMessage message, CancellationToken ct)
    {
        using var _ = logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = message.CorrelationId ?? message.MessageId.ToString(),
            ["CausationId"] = message.CausationId ?? string.Empty,
            ["MessageType"] = message.MessageType,
            ["OutboxMessageId"] = message.Id,
        });

        var db = services.GetRequiredService<IAppDbContext>();
        var notifications = services.GetRequiredService<INotificationService>();

        var agreement = await db.Set<RentalAgreement>()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == payload.AgreementId, ct);
        if (agreement is null)
        {
            logger.LogWarning("Agreement {AgreementId} not found for status-changed event", payload.AgreementId);
            return;
        }

        var type = payload.NewStatus switch
        {
            RentalStatus.Active => NotificationType.PaymentConfirmed,
            RentalStatus.Overdue => NotificationType.AgreementOverdue,
            RentalStatus.Completed => NotificationType.PaymentConfirmed,
            RentalStatus.Terminated => NotificationType.General,
            _ => NotificationType.General,
        };

        await notifications.CreateAsync(
            agreement.OrgUnitId, agreement.OrgBranchId,
            await RenterRecipient.KindAsync(db, payload.RenterId, ct),
            payload.RenterId.ToString(), type,
            $"Agreement {agreement.AgreementRef} is now {payload.NewStatus}",
            $"Your rental agreement {agreement.AgreementRef} moved to {payload.NewStatus} " +
            $"(was {payload.PreviousStatus}).", ct);

        logger.LogInformation("Status-changed notification queued for agreement {AgreementRef} ({Previous} → {New})",
            agreement.AgreementRef, payload.PreviousStatus, payload.NewStatus);
    }
}

/// <summary>
/// Handles <see cref="LeaseInstallmentGenerated"/> domain events by creating a
/// finance receivable document in enricher-ai-extension and notifying the renter.
/// </summary>
public sealed class LeaseInstallmentGeneratedHandler(
    ILogger<LeaseInstallmentGeneratedHandler> logger)
    : OutboxHandlerBase<LeaseInstallmentGenerated>
{
    public override async Task HandleAsync(IServiceProvider services, LeaseInstallmentGenerated payload,
        OutboxMessage message, CancellationToken ct)
    {
        using var _ = logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = message.CorrelationId ?? message.MessageId.ToString(),
            ["CausationId"] = message.CausationId ?? string.Empty,
            ["MessageType"] = message.MessageType,
            ["OutboxMessageId"] = message.Id,
        });

        var db = services.GetRequiredService<IAppDbContext>();
        var aiClient = services.GetRequiredService<IEnricherAiClient>();
        var notifications = services.GetRequiredService<INotificationService>();

        var agreement = await db.Set<RentalAgreement>()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == payload.AgreementId, ct);
        if (agreement is null)
        {
            logger.LogWarning("Agreement {AgreementId} not found for installment event", payload.AgreementId);
            return;
        }

        var documentId = await aiClient.CreateFinanceDocumentAsync(new FinanceDocumentRequestDto(
            $"installment-{payload.AgreementId}-{payload.InstallmentNumber}",
            "Receivable", payload.Amount, payload.CurrencyCode,
            agreement.RenterId.ToString(),
            $"Lease installment {payload.InstallmentNumber} for agreement {agreement.AgreementRef}"), ct);

        await notifications.CreateAsync(
            agreement.OrgUnitId, agreement.OrgBranchId,
            await RenterRecipient.KindAsync(db, agreement.RenterId, ct),
            agreement.RenterId.ToString(), NotificationType.PaymentConfirmed,
            $"Lease installment {payload.InstallmentNumber} due",
            $"Installment {payload.InstallmentNumber} of {payload.Amount} {payload.CurrencyCode} " +
            $"is due on {payload.DueDate:yyyy-MM-dd} for agreement {agreement.AgreementRef}.", ct);

        logger.LogInformation("Installment {InstallmentNumber} finance doc={DocumentId} for agreement {AgreementRef}",
            payload.InstallmentNumber, documentId, agreement.AgreementRef);
    }
}

/// <summary>
/// Handles <see cref="DepositRefundQueued"/> domain events by notifying the renter
/// that their security deposit refund is being processed.
/// </summary>
public sealed class DepositRefundQueuedHandler(
    ILogger<DepositRefundQueuedHandler> logger)
    : OutboxHandlerBase<DepositRefundQueued>
{
    public override async Task HandleAsync(IServiceProvider services, DepositRefundQueued payload,
        OutboxMessage message, CancellationToken ct)
    {
        using var _ = logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = message.CorrelationId ?? message.MessageId.ToString(),
            ["CausationId"] = message.CausationId ?? string.Empty,
            ["MessageType"] = message.MessageType,
            ["OutboxMessageId"] = message.Id,
        });

        var db = services.GetRequiredService<IAppDbContext>();
        var notifications = services.GetRequiredService<INotificationService>();

        var agreement = await db.Set<RentalAgreement>()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == payload.AgreementId, ct);
        if (agreement is null)
        {
            logger.LogWarning("Agreement {AgreementId} not found for deposit-refund event", payload.AgreementId);
            return;
        }

        await notifications.CreateAsync(
            agreement.OrgUnitId, agreement.OrgBranchId,
            await RenterRecipient.KindAsync(db, payload.RenterId, ct),
            payload.RenterId.ToString(), NotificationType.DepositRefund,
            $"Deposit refund {agreement.AgreementRef}",
            $"A deposit refund of {payload.RefundAmount} {payload.CurrencyCode} is being processed " +
            $"for agreement {agreement.AgreementRef}.", ct);

        logger.LogInformation("Deposit refund notification queued for agreement {AgreementRef} amount {Amount}",
            agreement.AgreementRef, payload.RefundAmount);
    }
}
