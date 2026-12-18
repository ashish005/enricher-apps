using System.ComponentModel.DataAnnotations;
using Shared.Core;

namespace TMS.DomainEntities;

/// <summary>Vehicle certificate type master, e.g. registration/fitness/permit (Tier C).</summary>
public class VehicleCertificateType : OrgCountryEntityAudit
{
    public int Id { get; set; }
    [StringLength(50)] public string Name { get; set; } = null!;
    [StringLength(50)] public string? Code { get; set; }

    [StringLength(200)] public string AuthorityName { get; set; } = null!;

    public bool IsDocumentRequired { get; set; }
}
