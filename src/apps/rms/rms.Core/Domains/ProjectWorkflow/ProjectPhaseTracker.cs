using System;
using System.Collections.Generic;
using Shared.Core;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.DomainEntities
{
    public class ProjectPhaseTracker: OrgBranchEntityAudit
    {
        public int Id { get; set; }  
        public Guid ModuleId { get; set; }
        public int OrgWorkflowPhaseId { get; set; }
        public DateTimeOffset? FromDate { get; set; } 
        public DateTimeOffset? ToDate { get; set; }
        public virtual ProjectModule? Module { get; set; }
        public virtual OrgWorkflowPhase? OrgWorkflowPhase { get; set; }

        public object GetProjectGridStatus()
        {
            return new {
                Id = Id,
                PhaseId = OrgWorkflowPhaseId,
                FromDate = FromDate,
                ToDate = ToDate,
                PhaseName = OrgWorkflowPhase?.Name,
            };
        }
        public object GetGridRow(){
            return new {
                Id = Id,
                PhaseId = OrgWorkflowPhaseId,
                FromDate = FromDate,
                ToDate = ToDate,

                Name = Module?.Name,
                PhaseName = OrgWorkflowPhase?.Name,
                // statusType = Phase.StatusType?.Name
            };
        }
   }
}