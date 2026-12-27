using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core;

namespace RMS.DomainEntities
{
    public class ProjectAuditor : OrgBranchEntityAudit
    {
        // Education ,Road
        public Guid Id { get; set; }
        public Guid? AuditorId { get; set; }
        public Guid? ProjectId { get; set; }
        public virtual Project? Project { get; set; }
        public virtual Auditor? Auditor { get; set; }
        public virtual ICollection<ProjectResource> Resources { get; set; } = new List<ProjectResource>();
    }
}