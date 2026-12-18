using System.ComponentModel.DataAnnotations;
using Shared.Core;

namespace TMS.DomainEntities;

/// <summary>Insurance company master (Tier C — country-scoped seed).</summary>
public class InsuranceCompany : OrgCountryEntityAudit
{
    public int Id { get; set; }

    [StringLength(100)] public string Name { get; set; } = null!;

    [StringLength(50)] public string Code { get; set; } = null!;
}
