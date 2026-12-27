using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;
namespace RMS.DomainEntities
{
    public class Auditor : OrgBranchEntityAudit
    {
        // Education ,Road
        public Guid Id { get; set; }
        [StringLength(100)]
        public required string Name { get; set; }
        public string? Address { get; set; }
        [StringLength(20)]
        public string? ContactNo { get; set; }
        [StringLength(100)]
        public string? EmailId { get; set; }
        public bool IsInternal { get; set; }
        // [ForeignKey("Employee")]
        // public Guid? EmployeeId{ get; set; }
        // [ForeignKey("Vendor")]
        // public Guid? VendorId{ get; set; }
        // public virtual Employee Employee{ get; set; }
        // public virtual Vendor Vendor{ get; set; }
    }
}