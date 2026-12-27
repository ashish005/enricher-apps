using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace RMS.DomainEntities;

/// <summary>
/// Employee / staff member who can be assigned as project manager, executive, or auditor.
/// Tenant-scoped. References the identity/user subject from enricher-ai-extension via ExternalSubject.
/// </summary>
public class Employee : OrgEntityAudit
{
    public Guid Id { get; set; }

    [StringLength(200)]
    public string? ExternalSubject { get; set; }

    [StringLength(200)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    public string? ShortName { get; set; }

    [StringLength(100)]
    public string? Designation { get; set; }

    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(30)]
    public string? MobileNo { get; set; }

    [StringLength(50)]
    public string? EmployeeCode { get; set; }

    public virtual ICollection<Project> ManagedProjects { get; set; } = new List<Project>();
    public virtual ICollection<ProjectModule> ExecutiveModules { get; set; } = new List<ProjectModule>();
    public virtual ICollection<ProjectResource> ExecutiveResources { get; set; } = new List<ProjectResource>();
}
