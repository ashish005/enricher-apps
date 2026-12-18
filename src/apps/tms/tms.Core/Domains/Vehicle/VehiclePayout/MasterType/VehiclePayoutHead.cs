using System.ComponentModel.DataAnnotations;
using Shared.Core;

namespace TMS.DomainEntities;

/// <summary>
/// Vehicle-owner payout earning/deduction head. <see cref="ExternalAccountRef"/> is the
/// enricher-ai-extension chart-of-accounts id (accounting lives there, not in tms).
/// </summary>
public class VehiclePayoutHead : OrgEntityAudit
{
    public int Id { get; set; }

    [StringLength(100)] public string Name { get; set; } = null!;
    [StringLength(50)] public string? Code { get; set; }

    [StringLength(100)] public string? ExternalAccountRef { get; set; }
}
