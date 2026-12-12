using Shared.Core.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace TMS.DomainEntities
{
    public class VehicleTracker: OrgEntityAudit
    {
        public int Id { get; set; }
        public string TrackerNo { get; set; } = null!;
        public Guid DriverId { get; set; }
        public int VehicleId { get; set; }
        public int OperatorId { get; set; }
        public decimal TravelCharges { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime TillDate { get; set; }
        public double FromMeterReading { get; set; }
        public double TillMeterReading { get; set; }
        public double TravelDistance { get; set; }
        public virtual Driver Driver { get; set; } = null!;
        public virtual Vehicle Vehicle { get; set; } = null!;
        public virtual RideServiceProvider Operator { get; set; } = null!;
        public virtual ICollection<VehicleTrackerDetail> Details { get; set; } = new List<VehicleTrackerDetail>();
        public decimal NetReceipt () => Details.Where(r => r.ReportHead.IsBookingReceipt.Equals(true)).Sum(r => r.Amount);
        public object GetGridRow(){
            decimal netReceipt = NetReceipt();
            return new {
                Id = Id,
                TrackerNo = TrackerNo,
                DriverId = DriverId,
                VehicleId = VehicleId,
                OperatorId = OperatorId,
                FromDate = FromDate,
                TillDate = TillDate,
                FromMeterReading = FromMeterReading,
                TillMeterReading = TillMeterReading,
                TravelDistance = string.Format("{0} {1}", TravelDistance, Vehicle?.MileageType.ToString()),
                
                DriverDLNumber = Driver?.DLNumber,
                DriverName = Driver?.User?.Name,
                
                VehicleNo = Vehicle?.VehicleNo,
                VehicleModel = Vehicle?.Model?.Name,
                VehicleTypeName = Vehicle?.Model?.VehicleType?.Name,
                VehicleManufactureName = Vehicle?.Model?.Manufacture?.Name,
                OperatorName = Operator?.Name,
                Receipt = netReceipt,
                Balance = TravelCharges - netReceipt
            };
        }
         
   }
}
