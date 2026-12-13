using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities;

/// <summary>Insurance company master (Tier C — country-scoped seed).</summary>
public class InsuranceCompany : OrgCountryEntityAudit
{
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;
}
