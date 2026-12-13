using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities;

/// <summary>Performed vehicle inspection. Inspector is an external subject (no local user row).</summary>
public class VehicleInspection : OrgEntityAudit
{
    public int Id { get; set; }
    public int VehicleId { get; set; }

    /// <summary>Inspection due date (calendar date in branch zone).</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>External subject of the inspector; null until performed.</summary>
    [StringLength(200)]
    public string? InspectorExternalSubject { get; set; }

    public InspectionStatusEnum InspectionStatus { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
    public virtual ICollection<VehicleInspectionDetail> Details { get; set; } = new List<VehicleInspectionDetail>();
}
