using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
namespace TMS.DomainEntities
{
    public class VehicleTrackerDetail: OrgEntityAudit
    {
        public int Id { get; set; }
        public int TrackerId { get; set; }
        public int? ReceiptId { get; set; }
        public int ReportHeadId { get; set; }
        public double MeasurementValue { get; set; } // Only to show. No Calculation
        public decimal Amount { get; set; }
        public int? BillDocId { get; set; }
        public string? ApprovalStatus { get; set; }
        public DateOnly ApprovalDate { get; set; }
        //public Guid ApprovedBy { get; set; }
        public virtual VehicleTracker Tracker { get; set; } = null!;
        public virtual Receipt? Receipt {get; set; } = null!;
        public virtual VehicleReportHead ReportHead { get; set; } = null!;
        //public virtual EmployeeId ApprovedBy { get; set; } = null!;

        public object GetGridRow(){
            return new {
                Id = Id,
                TrackerNo = Tracker?.TrackerNo,
                ReceiptId = ReceiptId,
                ReportHeadId = ReportHeadId,

                VehicleNo = Tracker?.Vehicle?.VehicleNo,
                VehicleModel = Tracker?.Vehicle?.Model?.Name,
                VehicleTypeName = Tracker?.Vehicle?.Model?.VehicleType?.Name,
                VehicleManufactureName = Tracker?.Vehicle?.Model?.Manufacture?.Name,

                ReportHeadName = ReportHead?.Name,
                TrxnMode = Receipt?.TrxnMode?.Name,
                PartyName = Receipt?.Party?.Name,
                VoucherNo = Receipt?.VoucherNo,
                VoucherDate = Receipt?.VoucherDate,
                VoucherTypeId = Receipt?.VoucherTypeId,
                NetAmount = Receipt?.NetAmount
            };
        }
   }
}
