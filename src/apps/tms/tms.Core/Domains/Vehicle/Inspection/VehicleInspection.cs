using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities
{
    public class VehicleInspection: OrgEntityAudit
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public DateTime DueDate { get; set; }// DateOnly
        public Guid? InspectionById { get; set; }
        public InspectionStatusEnum InspectionStatus { get; set; }
        public virtual Vehicle Vehicle { get; set; }
        public virtual Employee InspectionBy { get; set; }
        public ICollection<VehicleInspectionDetail> Details { get; set; }
   }
}