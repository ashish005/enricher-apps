using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities;

/// <summary>
/// Vehicle contractor (fleet owner supplying vehicles). Identity lives in
/// enricher-ai-extension; only the external subject ref is stored here.
/// </summary>
public class VehicleContractor : OrgEntityAudit
{
    public Guid Id { get; set; }

    /// <summary>External identity subject (enricher-ai-extension); null until account sync.</summary>
    [StringLength(200)]
    public string? ExternalSubject { get; set; }

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
