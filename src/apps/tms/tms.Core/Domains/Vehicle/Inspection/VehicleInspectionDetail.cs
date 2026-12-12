using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities
{
    public class VehicleInspectionDetail: OrgEntityAudit
    {
        public int Id { get; set; }
        public int InspectionId { get; set; }
        public int InspectionHeadId { get; set; }
        public int? InspectionScheduleId { get; set; }
        public int? RateInspection { get; set; }
        public bool IsInspected { get; set; }
        public InspectionStatusEnum InspectionStatus { get; set; }
        public bool IsRepairRequired { get; set; }
        public string? Remark { get; set; }
        public virtual VehicleInspection Inspection { get; set; } = null!;
        public virtual VehicleInspectionHead InspectionHead { get; set; } = null!;
        public virtual VehicleInspectionSchedule InspectionSchedule { get; set; } = null!;
   }
}