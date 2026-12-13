using Shared.Core.Domains;

namespace TMS.DomainEntities;

/// <summary>
/// Tier A overlay: per-country availability of a (global) vehicle model.
/// Absence of a row = available everywhere.
/// </summary>
public class VehicleModelCountryAvailability : OrgCountryEntityAudit
{
    public int Id { get; set; }
    public int VehicleModelId { get; set; }
    public bool IsAvailable { get; set; } = true;

    public virtual VehicleModel VehicleModel { get; set; } = null!;
}
