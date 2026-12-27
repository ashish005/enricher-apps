using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Shared.Core;

namespace RMS.DomainEntities
{
    public class ProjectProcess: OrgBranchEntityAudit
    {
        public int Id { get; set; }
        [ForeignKey("Module")]
        public Guid ModuleId { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!; // Process Name
        [StringLength(300)]
        public string? Description {get; set; }
        public DateTime? ProcessStartDate { get; set; }
        public DateTime? ProcessEndDate { get; set; }
        [ForeignKey("Parent")]
        public int? ParentId {get; set; }
        public int? SortOrder {get; set; }
        public Guid? EmployeeUserId {get; set; }
        
        //public virtual ProjectProcess NextProcess {get; set; }

        public virtual Employee? EmployeeUser {get; set; }
        public virtual ProjectModule? Module {get; set; }
        public virtual ProjectProcess? Parent {get; set; }
        public virtual ICollection<ProjectProcess> Children { get; set; } = new List<ProjectProcess>();
        public virtual ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
        public int? OrgWorkflowPhaseId { get; set; }
        public virtual OrgWorkflowPhase? OrgWorkflowPhase { get; set; }
        
        public bool IsCompleted 
        { 
            get { return ProcessEndDate.HasValue; }
        }

        public bool IsStarted 
        { 
            get { return (ProcessStartDate.HasValue && (DateTime.Compare(ProcessStartDate ?? DateTime.UtcNow, DateTime.UtcNow) <= 0)); }
        }
   }
}
