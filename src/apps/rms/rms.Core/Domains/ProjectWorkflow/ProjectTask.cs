using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;
namespace RMS.DomainEntities
{
    public class ProjectTask : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        [ForeignKey("Process")]
        public int ProcessId { get; set; }
        public virtual ProjectProcess Process { get; set; } = null!;
    }
}
