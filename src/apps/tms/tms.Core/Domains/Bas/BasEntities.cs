using Shared.Core.Domains;

namespace TMS.DomainEntities
{
    public class MetricUnitType : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public string? SortName { get; set; }
    }

    /// <summary>
    /// Branch reference row synced from enricher-ai-extension (account system of record).
    /// Never edited from tms except permission-gated TimeZoneId correction
    /// (TimeZoneOverridden) and seed status stamping.
    /// </summary>
    public class OrgBranch : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int CountryId { get; set; }
        public string? TimeZoneId { get; set; }
        public bool TimeZoneOverridden { get; set; }
        public DateTimeOffset? SeedAppliedAt { get; set; }
        [System.ComponentModel.DataAnnotations.StringLength(30)]
        public string? SeedStatus { get; set; }
    }

    public class OrgWorkflow : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string MasterType { get; set; } = null!;
        public int SortOrder { get; set; }
        public int? ParentId { get; set; }
        public virtual OrgWorkflow Parent { get; set; } = null!;
        public virtual ICollection<OrgWorkflow> Children { get; set; } = new List<OrgWorkflow>();
        public virtual ICollection<OrgWorkflowPhase> Phases { get; set; } = new List<OrgWorkflowPhase>();
    }

    public class OrgWorkflowPhase : OrgEntityAudit
    {
        public int Id { get; set; }
        public int OrgWorkflowId { get; set; }
        public string Name { get; set; } = null!;
        public int SortOrder { get; set; }
        public bool IsDefault { get; set; }
        public string Color { get; set; } = null!;
        public virtual OrgWorkflow OrgWorkflow { get; set; } = null!;
        public virtual ICollection<OrgWorkflowPhaseStep> Steps { get; set; } = new List<OrgWorkflowPhaseStep>();
    }

    public class OrgWorkflowPhaseStep : OrgEntityAudit
    {
        public int Id { get; set; }
        public int OrgWorkflowPhaseId { get; set; }
        public string Name { get; set; } = null!;
        public int SortOrder { get; set; }
        public string AssignedToRole { get; set; } = null!;
        public bool CanAutoGenerateTask { get; set; }
        public virtual OrgWorkflowPhase OrgWorkflowPhase { get; set; } = null!;
        public virtual ICollection<OrgWorkflowPhaseStepTask> Tasks { get; set; } = new List<OrgWorkflowPhaseStepTask>();
    }

    public class OrgWorkflowPhaseStepTask : OrgEntityAudit
    {
        public int Id { get; set; }
        public int OrgWorkflowPhaseStepId { get; set; }
        public string Name { get; set; } = null!;
        public string MasterType { get; set; } = null!;
        public virtual OrgWorkflowPhaseStep OrgWorkflowPhaseStep { get; set; } = null!;
    }
}
