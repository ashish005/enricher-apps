using Microsoft.Extensions.DependencyInjection;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;

namespace Tms.BAL.Services;

/// <summary>Generated IEntityService&lt;T&gt; registrations matching tms.Api CRUD controllers (Phase 6).</summary>
public static class EntityServiceRegistration
{
    public static IServiceCollection AddTmsEntityServices(this IServiceCollection services)
    {
        services.AddScoped<IEntityService<FuelType>, EntityService<FuelType>>();
        services.AddScoped<IEntityService<VehicleType>, EntityService<VehicleType>>();
        services.AddScoped<IEntityService<VehicleManufacturer>, EntityService<VehicleManufacturer>>();
        services.AddScoped<IEntityService<VehicleModel>, EntityService<VehicleModel>>();
        services.AddScoped<IEntityService<VehicleModelCountryAvailability>, CountryEntityService<VehicleModelCountryAvailability>>();
        services.AddScoped<IEntityService<VehicleCertificateType>, CountryEntityService<VehicleCertificateType>>();
        services.AddScoped<IEntityService<InsuranceCompany>, CountryEntityService<InsuranceCompany>>();
        services.AddScoped<IEntityService<InsuranceType>, EntityService<InsuranceType>>();
        services.AddScoped<IEntityService<LicenseType>, CountryEntityService<LicenseType>>();
        services.AddScoped<IEntityService<ContractType>, EntityService<ContractType>>();
        services.AddScoped<IEntityService<MetricUnitType>, EntityService<MetricUnitType>>();
        services.AddScoped<IEntityService<Vehicle>, EntityService<Vehicle>>();
        services.AddScoped<IEntityService<VehicleCertification>, EntityService<VehicleCertification>>();
        services.AddScoped<IEntityService<Driver>, DriverEntityService>();
        services.AddScoped<IEntityService<VehicleAssignment>, VehicleAssignmentEntityService>();
        services.AddScoped<IEntityService<OrgBranch>, EntityService<OrgBranch>>();
        services.AddScoped<IEntityService<VehicleContractor>, EntityService<VehicleContractor>>();
        services.AddScoped<IEntityService<VehicleInspectionHead>, EntityService<VehicleInspectionHead>>();
        services.AddScoped<IEntityService<InspectionHeadFuelType>, EntityService<InspectionHeadFuelType>>();
        services.AddScoped<IEntityService<VehicleInspectionSchedule>, EntityService<VehicleInspectionSchedule>>();
        services.AddScoped<IEntityService<VehicleInspection>, EntityService<VehicleInspection>>();
        services.AddScoped<IEntityService<VehicleInspectionDetail>, EntityService<VehicleInspectionDetail>>();
        services.AddScoped<IEntityService<TripSheet>, EntityService<TripSheet>>();
        services.AddScoped<IEntityService<TripSheetLine>, EntityService<TripSheetLine>>();
        services.AddScoped<IEntityService<TripSheetLineHead>, EntityService<TripSheetLineHead>>();
        services.AddScoped<IEntityService<TripSheetLineType>, EntityService<TripSheetLineType>>();
        services.AddScoped<IEntityService<RideServiceProvider>, EntityService<RideServiceProvider>>();
        services.AddScoped<IEntityService<TransportShift>, EntityService<TransportShift>>();
        services.AddScoped<IEntityService<VehicleOperator>, EntityService<VehicleOperator>>();
        services.AddScoped<IEntityService<DriverPayout>, EntityService<DriverPayout>>();
        services.AddScoped<IEntityService<DriverPayoutDetail>, EntityService<DriverPayoutDetail>>();
        services.AddScoped<IEntityService<DriverPayoutHead>, EntityService<DriverPayoutHead>>();
        services.AddScoped<IEntityService<DriverPayoutPlan>, EntityService<DriverPayoutPlan>>();
        services.AddScoped<IEntityService<DriverPayoutPlanHead>, EntityService<DriverPayoutPlanHead>>();
        services.AddScoped<IEntityService<VehiclePayout>, EntityService<VehiclePayout>>();
        services.AddScoped<IEntityService<VehiclePayoutDetail>, EntityService<VehiclePayoutDetail>>();
        services.AddScoped<IEntityService<VehiclePayoutHead>, EntityService<VehiclePayoutHead>>();
        services.AddScoped<IEntityService<VehiclePayoutPlan>, EntityService<VehiclePayoutPlan>>();
        services.AddScoped<IEntityService<VehiclePayoutPlanHead>, EntityService<VehiclePayoutPlanHead>>();
        services.AddScoped<IEntityService<Rider>, EntityService<Rider>>();
        services.AddScoped<IEntityService<RideBooking>, EntityService<RideBooking>>();
        services.AddScoped<IEntityService<RideBookingType>, EntityService<RideBookingType>>();
        services.AddScoped<IEntityService<ServiceLocation>, EntityService<ServiceLocation>>();
        services.AddScoped<IEntityService<DocumentType>, EntityService<DocumentType>>();
        services.AddScoped<IEntityService<VerificationDocument>, EntityService<VerificationDocument>>();
        services.AddScoped<IEntityService<RentalPlan>, EntityService<RentalPlan>>();
        services.AddScoped<IEntityService<RentalVehicleModel>, EntityService<RentalVehicleModel>>();
        services.AddScoped<IEntityService<RentalVehicle>, EntityService<RentalVehicle>>();
        services.AddScoped<IEntityService<RentalAgreement>, EntityService<RentalAgreement>>();
        services.AddScoped<IEntityService<RentalRecharge>, EntityService<RentalRecharge>>();
        services.AddScoped<IEntityService<RentalPayment>, EntityService<RentalPayment>>();
        services.AddScoped<IEntityService<RentalDamage>, EntityService<RentalDamage>>();
        services.AddScoped<IEntityService<RenterIdentityVerification>, EntityService<RenterIdentityVerification>>();
        services.AddScoped<IEntityService<RenterActivity>, EntityService<RenterActivity>>();
        services.AddScoped<IEntityService<RenterReferral>, EntityService<RenterReferral>>();
        services.AddScoped<IEntityService<Notification>, EntityService<Notification>>();
        services.AddScoped<IEntityService<OrgWorkflow>, EntityService<OrgWorkflow>>();
        services.AddScoped<IEntityService<OrgWorkflowPhase>, EntityService<OrgWorkflowPhase>>();
        services.AddScoped<IEntityService<OrgWorkflowPhaseStep>, EntityService<OrgWorkflowPhaseStep>>();
        services.AddScoped<IEntityService<OrgWorkflowPhaseStepTask>, EntityService<OrgWorkflowPhaseStepTask>>();
        return services;
    }
}
