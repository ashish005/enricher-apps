using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace RMS.DomainEntities;

/// <summary>
/// Workflow definition for a project/module lifecycle (Initiation -> Quote -> Planning -> Execution -> Monitor -> Closure).
/// Tenant-scoped; configurable per country/organisation.
/// </summary>
public class OrgWorkflow : OrgEntityAudit
{
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(40)]
    public string? Code { get; set; }

    [StringLength(300)]
    public string? Description { get; set; }

    public virtual ICollection<OrgWorkflowPhase> Phases { get; set; } = new List<OrgWorkflowPhase>();
    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}

/// <summary>
/// A phase within a workflow (e.g. Project Initiation, Planning, Execution).
/// Defines the order and status group (lead, quote, project).
/// </summary>
public class OrgWorkflowPhase : OrgEntityAudit
{
    public int Id { get; set; }

    public int OrgWorkflowId { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(40)]
    public string? Code { get; set; }

    public int SortOrder { get; set; }

    [StringLength(40)]
    public string? StatusGroup { get; set; } // lead, quote, project

    public bool IsInitial { get; set; }
    public bool IsTerminal { get; set; }

    public virtual OrgWorkflow Workflow { get; set; } = null!;
    public virtual ICollection<ProjectPhaseTracker> PhaseTrackers { get; set; } = new List<ProjectPhaseTracker>();
    public virtual ICollection<ProjectProcess> Processes { get; set; } = new List<ProjectProcess>();
}
