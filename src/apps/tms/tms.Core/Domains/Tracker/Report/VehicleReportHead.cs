using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
namespace TMS.DomainEntities
{
    public class VehicleReportHead: OrgEntityAudit
    {
        public int Id { get; set; }
        public int VehicleReportTypeId { get; set; }
        public int? MetricUnitTypeId { get; set; }
        [StringLength(50)]
        public string Name { get; set; } = null!;
        public Guid? AccountId { get; set; }
        // Qty, Piece
        public bool HasMeasurement { get; set; }
        public bool NeedApproval { get; set; }
        public bool NeedBill { get; set; }
        public bool IsBookingReceipt { get; set; }
        public bool IsExpenseHead { get; set; }
        public bool IsIncomeHead { get; set; }
        public bool IsLedgerRequired { get; set; }

        public int? PaymentSystemTypeId { get; set; }// Prefilled
        public virtual MetricUnitType MetricUnitType { get; set; } = null!;
        public virtual VehicleReportType VehicleReportType { get; set; } = null!;
        public virtual Account Account { get; set; } = null!;
        public virtual PaymentSystemType PaymentSystemType { get; set; } = null!;
   }
}