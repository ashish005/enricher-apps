using Shared.Core;
using TMS.Enums;

namespace TMS.DomainEntities.Rental.Events;

/// <summary>Raised when a rental agreement changes lifecycle status.</summary>
public sealed record RentalAgreementStatusChanged : DomainEvent
{
    public int AgreementId { get; init; }
    public string AgreementRef { get; init; } = null!;
    public RentalStatus PreviousStatus { get; init; }
    public RentalStatus NewStatus { get; init; }
    public Guid RenterId { get; init; }
}

/// <summary>Raised when a lease installment is generated for an agreement.</summary>
public sealed record LeaseInstallmentGenerated : DomainEvent
{
    public int AgreementId { get; init; }
    public string AgreementRef { get; init; } = null!;
    public int InstallmentNumber { get; init; }
    public decimal Amount { get; init; }
    public string CurrencyCode { get; init; } = null!;
    public DateOnly DueDate { get; init; }
}

/// <summary>Raised when a security deposit refund is queued on completion/termination.</summary>
public sealed record DepositRefundQueued : DomainEvent
{
    public int AgreementId { get; init; }
    public string AgreementRef { get; init; } = null!;
    public Guid RenterId { get; init; }
    public decimal RefundAmount { get; init; }
    public string CurrencyCode { get; init; } = null!;
}
