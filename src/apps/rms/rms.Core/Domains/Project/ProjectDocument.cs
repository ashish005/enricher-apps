using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace RMS.DomainEntities
{
    public class ProjectDocument : OrgBranchEntityAudit
    {
        public Guid Id { get; set; }
        public int DivisionId { get; set; }
        public Guid ProjectId { get; set; }
        public Guid ModuleId { get; set; }

        /// <summary>External reference to the document in enricher-ai-extension.</summary>
        [StringLength(100)]
        public string? ExternalDocumentRef { get; set; }

        [StringLength(300)]
        public string? FileName { get; set; }

        [StringLength(100)]
        public string? ContentType { get; set; }

        public virtual ProjectModule Module { get; set; } = null!;
        public virtual ProjectDivision Division { get; set; } = null!;
    }
}
