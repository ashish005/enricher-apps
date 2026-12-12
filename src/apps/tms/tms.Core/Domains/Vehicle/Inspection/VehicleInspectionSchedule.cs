using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities
{
    public class VehicleInspectionSchedule: OrgEntityAudit
    {
        public int Id { get; set; }
        public int InspectionHeadId { get; set; }
        public int VehicleId { get; set; }
        public decimal Amount { get; set; }// Charges
        public DateTime DueDate { get; set; } //DateOnly
        public string ServiceProvider { get; set; } = null!;
        public int? BillDocId { get; set; }
        public ServiceStatusEnum ServiceStatus { get; set; }
        public virtual VehicleInspectionHead InspectionHead { get; set; } = null!;
        public virtual Vehicle Vehicle { get; set; } = null!;
   }
}