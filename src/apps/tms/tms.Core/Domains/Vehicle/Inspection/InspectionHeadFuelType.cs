using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities;

/// <summary>Powertrain applicability row: which fuel types an inspection head applies to.</summary>
public class InspectionHeadFuelType : OrgEntityAudit
{
    public int Id { get; set; }
    public int VehicleInspectionHeadId { get; set; }
    public int FuelTypeId { get; set; }

    public virtual VehicleInspectionHead VehicleInspectionHead { get; set; } = null!;
    public virtual FuelType FuelType { get; set; } = null!;
}
