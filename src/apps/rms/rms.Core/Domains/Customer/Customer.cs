using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace RMS.DomainEntities;

/// <summary>
/// Customer / client organisation for a real-estate or construction project.
/// Tenant-scoped (OrgUnitId + OrgBranchId). One customer can have many projects.
/// </summary>
public class Customer : OrgEntityAudit
{
    public Guid Id { get; set; }

    [StringLength(200)]
    public string? ExternalSubject { get; set; }

    [StringLength(200)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    public string? ShortName { get; set; }

    [StringLength(100)]
    public string? CompanyName { get; set; }

    [StringLength(50)]
    public string? TaxRegistrationNo { get; set; }

    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(200)]
    public string? AddressLine1 { get; set; }

    [StringLength(200)]
    public string? AddressLine2 { get; set; }

    [StringLength(100)]
    public string? City { get; set; }

    [StringLength(100)]
    public string? State { get; set; }

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [StringLength(3)]
    public string? CountryCode { get; set; }

    [StringLength(50)]
    public string? CurrencyCode { get; set; }

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
}
