using System;
using Shared.Core.Domains;
using IMS.Enums;
namespace IMS.CoreEntities
{
    public class FeeChallanReceipt : OrgEntityAudit
    {
        public int Id { get; set; }
        public OrgStatusEnum Status { get; set; }
        public int FeeChallanId { get; set; }
        public decimal DueAmount { get; set; } // The total amount due for the specific receipt.
        public int ReceiptId { get; set; }
        public decimal? Paid { get; set; } // The amount paid for that receipt.
        public virtual Receipt Receipt { get; set; } = null!;
        public virtual FeeChallan FeeChallan { get; set; } = null!;
    }
}
