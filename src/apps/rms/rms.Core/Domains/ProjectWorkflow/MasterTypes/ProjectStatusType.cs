using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core;

namespace RMS.DomainEntities
{
    public class ProjectStatusType: OrgEntityAudit
    {
        // Quotation,Project Lead
        public int Id { get; set; }  
        [StringLength(100)]
        public string Name { get; set; } = null!;
        [StringLength(40)]
        public string? MasterType { get; set; }
        public virtual ICollection<OrgWorkflowPhase> Phases { get; set; } = new List<OrgWorkflowPhase>();
   }
}