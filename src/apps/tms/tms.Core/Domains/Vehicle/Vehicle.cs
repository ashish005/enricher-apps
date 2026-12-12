using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities
{
    public class Vehicle: OrgEntityAudit
    {
        public int Id { get; set; }
        [ForeignKey("Contractor")]
        public Guid? ContractorId { get; set; }
        // Self Owned, Leased, rented
        public int? ContractTypeId { get; set; }
        public decimal ContractAmount { get; set; }
        public Guid? ManagerId { get; set; }
        public InspectionFrequencyEnum? InspectionFrequency { get; set; } // Daily, Weekly, Monthly, etc.
        public DateTime? LastInspectionDate { get; set; }
        public DateTime? LastServiceDate { get; set; }
        public bool IsUnderInspection { get; set; }// job fields
        public bool IsUnderService { get; set; }// job fields
        public VehicleStatus? VehicleStatus { get; set; }// job fields

        [StringLength(50)]
        public string VehicleNo { get; set; }
        public DateTime RegistrationValidity { get; set; }
        public int ModelId { get; set; }
        public int FuelTypeId { get; set; }
        public double Mileage { get; set; }
        public MileageTypeEnum? MileageType { get; set; }
        
        public int? PlanId { get; set; }
        public int? ReportTypeId { get; set; }

        [StringLength(50)]
        public string InsuranceNo { get; set; }
        public DateTime InsuranceValidity { get; set; } //DateOnly
        public int? InsuranceCompanyId { get; set; }
        public int? InsuranceTypeId { get; set; }
        public int? RegistrationDocumentId { get; set; }//Registration document
        public int? InsuranceDocumentId { get; set; }//InsuranceDocumentId document
        public bool IsDriveByOwner { get; set; }
        public virtual VehicleContractor Contractor {get; set; }
        public virtual ContractType ContractType {get; set; }
        public virtual User Manager {get; set; }
        
        [ForeignKey("ModelId")]
        public virtual VehicleModel Model {get; set; }
        [ForeignKey("FuelTypeId")]
        public virtual FuelType FuelType {get; set; }
        public virtual VehiclePayoutPlan Plan { get; set; }
        public virtual VehicleReportType ReportType { get; set; }
        public virtual InsuranceCompany InsuranceCompany {get; set; }
        public virtual InsuranceType InsuranceType { get; set; }
        public virtual ICollection<VehicleCertification> Certifications {get; set; }
   }
}