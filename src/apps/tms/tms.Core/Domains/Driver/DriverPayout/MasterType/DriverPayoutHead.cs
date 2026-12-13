using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities;

/// <summary>
/// Driver payout earning/deduction head. <see cref="ExternalAccountRef"/> is the
/// enricher-ai-extension chart-of-accounts id (accounting lives there, not in tms).
/// </summary>
public class DriverPayoutHead : OrgEntityAudit
{
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    public string? ExternalAccountRef { get; set; }
}
