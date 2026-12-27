using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace RMS.DomainEntities
{
    public class ProjectTransaction : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        [Required]
        public Guid ProjectId { get; set; }
        [Required]
        public Guid ModuleId { get; set; }
        public Guid? ResourceId { get; set; }

        /// <summary>External reference to the voucher in enricher-ai-extension.</summary>
        [StringLength(100)]
        public string? ExternalVoucherRef { get; set; }

        public virtual Project Project { get; set; } = null!;
        public virtual ProjectModule Module { get; set; } = null!;
        public virtual ProjectResource? Resource { get; set; }
    }
}
