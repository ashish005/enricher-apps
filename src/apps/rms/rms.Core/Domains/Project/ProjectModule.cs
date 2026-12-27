using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace RMS.DomainEntities
{
    public class ProjectModule : OrgBranchEntityAudit
    {
        public Guid Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        [StringLength(300)]
        public string? Description { get; set; }
        public int DivisionId { get; set; }
        public string? TimeZoneId { get; set; }
        public Guid ProjectId { get; set; }

        public decimal? EstimatedCost { get; set; }
        public DateOnly? EstimatedStartDate { get; set; }
        public decimal? ApprovedCost { get; set; }
        public DateOnly? ActualStartDate { get; set; }
        [StringLength(300)]
        public string? StatusRemark { get; set; }

        public DateTimeOffset? AuditedDate { get; set; }
        [StringLength(300)]
        public string? AuditerRemark { get; set; }
        public Guid? EmpExecutiveId { get; set; }
        public Guid? AuditedById { get; set; }

        public virtual Project Project { get; set; } = null!;
        public virtual ProjectDivision Division { get; set; } = null!;
        public virtual Employee? EmpExecutive { get; set; }
        public virtual Employee? AuditedBy { get; set; }
        public virtual ICollection<ProjectProcess> Process { get; set; } = new List<ProjectProcess>();
        public virtual ICollection<ProjectPhaseTracker> StatusTrackers { get; set; } = new List<ProjectPhaseTracker>();
        public virtual ICollection<ProjectResource> Resources { get; set; } = new List<ProjectResource>();

        public ProjectPhaseTracker? CurrentPhase =>
            StatusTrackers?.OrderByDescending(k => k.ModifiedDate ?? k.CreatedDate).FirstOrDefault();

        public object GetGridRow() => new
        {
            Id,
            Name,
            Description,
            DivisionId,
            ProjectId,
            EmpExecutiveId,
            EstimatedCost,
            EstimatedStartDate,
            ApprovedCost,
            ActualStartDate,
            StatusRemark,
            AuditedById,
            AuditedDate,
            AuditerRemark,
            Status = CurrentPhase?.OrgWorkflowPhase?.Name,
            Division = Division?.Name,
            EmpExecutive = EmpExecutive?.Name,
            ProjectName = Project?.Name
        };

        public object GetGridRowSummary() => new
        {
            Id,
            Name,
            Description,
            DivisionId,
            ProjectId,
            EstimatedCost,
            EstimatedStartDate,
            ApprovedCost,
            ActualStartDate,
            AuditedById,
            AuditedDate,
            AuditerRemark,
            Status = CurrentPhase?.OrgWorkflowPhase?.Name,
            EmpExecutiveId,
            EmpExecutive = EmpExecutive?.Name
        };
    }
}
