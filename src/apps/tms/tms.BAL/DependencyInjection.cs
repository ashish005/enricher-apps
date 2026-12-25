using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TMS.BAL.Seed;
using TMS.BAL.Services;
using TMS.BAL.Services.Frontend;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>Registers tms BAL services (seeders, domain services, workers' job services).</summary>
    public static IServiceCollection RegisterTmsBalServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.RegisterTmsInfraDbContext(configuration);
        services.RegisterTmsSeedServices(configuration);

        // Existing services
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<INotificationDeliveryService, NotificationDeliveryService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IRentalService, RentalService>();
        services.AddScoped<IVerificationService, VerificationService>();
        services.AddScoped<IInspectionService, InspectionService>();
        services.AddScoped<ITripSheetService, TripSheetService>();
        services.AddScoped<IPayoutService, PayoutService>();
        services.AddScoped<IRentalAutomationService, RentalAutomationService>();
        services.AddScoped<IAccountSyncService, AccountSyncService>();
        services.AddScoped<ITmsFrontendReadService, TmsFrontendReadService>();
        services.AddScoped<ITmsFrontendCommandService, TmsFrontendCommandService>();
        services.AddTmsEntityServices();
        return services;
    }
}
