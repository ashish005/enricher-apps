using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities;

/// <summary>
/// Fleet vehicle. FuelTypeId is per-vehicle and authoritative for inspection
/// applicability (handles fuel conversions); VehicleModel.FuelTypeId is only the
/// creation default. Manager is an external subject ref (no local user row).
/// </summary>
public class Vehicle : OrgEntityAudit
{
    public int Id { get; set; }

    [ForeignKey("Contractor")]
    public Guid? ContractorId { get; set; }

    // Self Owned, Leased, rented
    public int? ContractTypeId { get; set; }
    public decimal ContractAmount { get; set; }

    /// <summary>External subject of the managing employee; null when unassigned.</summary>
    [StringLength(200)]
    public string? ManagerExternalSubject { get; set; }

    public InspectionFrequencyEnum? InspectionFrequency { get; set; }
    public DateOnly? LastInspectionDate { get; set; }
    public DateOnly? LastServiceDate { get; set; }
    public bool IsUnderInspection { get; set; }
    public bool IsUnderService { get; set; }
    public VehicleStatus? VehicleStatus { get; set; }

    [StringLength(50)]
    public string VehicleNo { get; set; } = null!;

    public DateOnly RegistrationValidity { get; set; }
    public int ModelId { get; set; }
    public int FuelTypeId { get; set; }
    public double Mileage { get; set; }
    public MileageTypeEnum? MileageType { get; set; }

    public int? PlanId { get; set; }
    public int? TripSheetLineTypeId { get; set; }

    [StringLength(50)]
    public string InsuranceNo { get; set; } = null!;

    public DateOnly InsuranceValidity { get; set; }
    public int? InsuranceCompanyId { get; set; }
    public int? InsuranceTypeId { get; set; }
    public int? RegistrationDocumentId { get; set; }
    public int? InsuranceDocumentId { get; set; }
    public bool IsDriveByOwner { get; set; }

    public virtual VehicleContractor? Contractor { get; set; }
    public virtual ContractType? ContractType { get; set; }

    [ForeignKey("ModelId")]
    public virtual VehicleModel Model { get; set; } = null!;

    [ForeignKey("FuelTypeId")]
    public virtual FuelType FuelType { get; set; } = null!;

    public virtual VehiclePayoutPlan? Plan { get; set; }
    public virtual TripSheetLineType? TripSheetLineType { get; set; }
    public virtual InsuranceCompany? InsuranceCompany { get; set; }
    public virtual InsuranceType? InsuranceType { get; set; }
    public virtual ICollection<VehicleCertification> Certifications { get; set; } = new List<VehicleCertification>();
}
