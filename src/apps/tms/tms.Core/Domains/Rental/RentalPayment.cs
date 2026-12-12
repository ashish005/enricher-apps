using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;
using PaymentModeEnum = TMS.Enums.PaymentMode;

namespace TMS.DomainEntities.Rental
{
    /// <summary>
    /// Payment transaction for rental agreements, damages, deposits, etc.
    /// </summary>
    public class RentalPayment : OrgBranchEntityAudit
    {
        public int Id { get; set; }

        /// <summary>Unique transaction ID (e.g., TXN-RA-9011).</summary>
        [StringLength(50)]
        public string TransactionId { get; set; } = null!;

        /// <summary>Idempotency key to prevent duplicate charges.</summary>
        [StringLength(100)]
        public string IdempotencyKey { get; set; } = null!;

        public Guid RenterId { get; set; }

        /// <summary>Vehicle registration number (if applicable).</summary>
        [StringLength(20)]
        public string? VehicleNumber { get; set; }

        /// <summary>Type of payment.</summary>
        public PaymentType Type { get; set; }

        /// <summary>Payment mode used.</summary>
        public PaymentModeEnum Mode { get; set; }

        /// <summary>Payment amount (INR).</summary>
        public decimal Amount { get; set; }

        /// <summary>Payment status.</summary>
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        /// <summary>Reference ID (agreement ID, recharge ID, damage ID).</summary>
        [StringLength(50)]
        public string? ReferenceId { get; set; }

        /// <summary>Optional notes about the payment.</summary>
        [StringLength(500)]
        public string? Notes { get; set; }

        /// <summary>Whether payment was verified server-side.</summary>
        public bool VerifiedServerSide { get; set; }

        /// <summary>Payment gateway response/metadata (JSON).</summary>
        public string? GatewayResponse { get; set; }

        public DateTime? ProcessedAt { get; set; }

        // Navigation
        [ForeignKey("RenterId")]
        public virtual Rider Renter { get; set; } = null!;
    }
}
