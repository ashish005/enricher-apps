using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using Shared.Core.Enums;
using TMS.Enums;

namespace TMS.DomainEntities.Rental;

/// <summary>
/// Payment transaction for rental agreements, damages, deposits, etc.
/// Execution + voucher posting happen in enricher-ai-extension; this row stores
/// the operational amount/status plus external refs (idempotency key = this row's
/// TransactionId, stable across retries).
/// </summary>
public class RentalPayment : OrgBranchEntityAudit
{
    public int Id { get; set; }

    /// <summary>Unique transaction ID (e.g., TXN-RA-9011); also the finance idempotency key.</summary>
    [StringLength(50)]
    public string TransactionId { get; set; } = null!;

    /// <summary>Unique creation key guarding worker-generated rows (installments, late fees).</summary>
    [StringLength(100)]
    public string IdempotencyKey { get; set; } = null!;

    public Guid RenterId { get; set; }

    /// <summary>Vehicle registration number (if applicable).</summary>
    [StringLength(20)]
    public string? VehicleNumber { get; set; }

    public PaymentType Type { get; set; }

    /// <summary>Shared payment vocabulary (Phase 1b). EnricherAiPay ≠ hosted-gateway Online.</summary>
    public PaymentMethod Mode { get; set; }

    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    /// <summary>Reference ID (agreement ID, recharge ID, damage ID).</summary>
    [StringLength(50)]
    public string? ReferenceId { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    /// <summary>Whether payment was verified server-side.</summary>
    public bool VerifiedServerSide { get; set; }

    /// <summary>Payment gateway response/metadata (JSON).</summary>
    public string? GatewayResponse { get; set; }

    /// <summary>Enricher-ai-extension payment ref once executed/confirmed.</summary>
    [StringLength(100)]
    public string? ExternalPaymentRef { get; set; }

    /// <summary>Enricher-ai-extension voucher ref once voucher sync confirms.</summary>
    [StringLength(100)]
    public string? ExternalVoucherRef { get; set; }

    /// <summary>Enricher-ai-extension finance document (invoice) ref.</summary>
    [StringLength(100)]
    public string? ExternalInvoiceId { get; set; }

    public DateTimeOffset? ProcessedAt { get; set; }

    [ForeignKey("RenterId")]
    public virtual Rider Renter { get; set; } = null!;
}
