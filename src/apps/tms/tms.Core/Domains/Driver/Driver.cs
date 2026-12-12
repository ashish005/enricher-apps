using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities
{
    public class Driver: OrgEntityAudit
    {
        public Guid Id { get; set; } 
        public Guid UserId { get; set; }
        public int PlanId { get; set; }
        public int LicenseTypeId { get; set; }
        [StringLength(50)]
        public string DLNumber { get; set; } = null!;
        public DateTime DLValidity { get; set; }
        public int? DLDocumentId { get; set; }
        public int? ShiftId { get; set; }
        public int Experience { get; set; }
        public DateTime InsuranceValidity { get; set; }
        public DateTime JoiningDate { get; set; }
        public virtual DriverPayoutPlan Plan { get; set; } = null!;
        public virtual User User { get; set; } = null!;
        public virtual DLType LicenseType { get; set; } = null!;
        public virtual TransportShift Shift { get; set; } = null!;
   }
}