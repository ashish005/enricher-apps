using Shared.Core;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenantDemo.Demo;

internal sealed record RideServiceProviderCatalogItem(
    string Name,
    string Code
);

internal sealed record ServiceLocationCatalogItem(
    string Name,
    string Code,
    string Address,
    string City,
    string PostalCode,
    string Phone,
    string Email,
    double? Latitude,
    double? Longitude,
    string OperatingHours
);

internal static class DemoCatalog
{
    internal static readonly RideServiceProviderCatalogItem[] RideServiceProviders =
    [
        new("Ola", "OLA"),
        new("Uber", "UBER"),
        new("Rapido", "RAPIDO"),
        new("BluSmart", "BLU_SMART"),
        new("Meru", "MERU"),
        new("Mega Cabs", "MEGA_CABS"),
        new("Local Operator", "LOCAL_OPERATOR"),
    ];

    internal static readonly ServiceLocationCatalogItem[] ServiceLocations_IN =
    [
        new("Koramangala Hub", "KORAMANGALA_HUB", "1st Block, Koramangala", "Bangalore", "560034", "080-12345678", "koramangala@tms.com", 12.9352, 77.6245, "08:00-20:00"),
        new("Indiranagar Hub", "INDIRAGNAGAR_HUB", "100 Feet Road, Indiranagar", "Bangalore", "560038", "080-87654321", "indiranagar@tms.com", 12.9784, 77.6408, "08:00-20:00"),
        new("Whitefield Hub", "WHITEFIELD_HUB", "ITPL Main Road, Whitefield", "Bangalore", "560066", "080-11223344", "whitefield@tms.com", 12.9698, 77.7499, "08:00-20:00"),
        new("Electronic City Hub", "ELECTRONIC_CITY_HUB", "Phase 1, Electronic City", "Bangalore", "560100", "080-44332211", "electroniccity@tms.com", 12.8456, 77.6603, "08:00-20:00"),
        new("Airport Hub", "AIRPORT_HUB", "Kempegowda International Airport", "Bangalore", "560300", "080-99887766", "airport@tms.com", 13.1986, 77.7066, "24/7"),
        new("Mumbai Central", "MUMBAI_CENTRAL", "CST Road, Fort", "Mumbai", "400001", "022-12345678", "mumbaicentral@tms.com", 18.9398, 72.8355, "08:00-20:00"),
        new("Bandra Hub", "BANDRA_HUB", "Linking Road, Bandra West", "Mumbai", "400050", "022-87654321", "bandra@tms.com", 19.0596, 72.8295, "08:00-20:00"),
        new("Andheri Hub", "ANDHERI_HUB", "SV Road, Andheri West", "Mumbai", "400058", "022-11223344", "andheri@tms.com", 19.1197, 72.8464, "08:00-20:00"),
        new("Delhi Connaught Place", "DELHI_CP", "Outer Circle, Connaught Place", "Delhi", "110001", "011-12345678", "cp@tms.com", 28.6315, 77.2167, "08:00-20:00"),
        new("Gurgaon Cyber Hub", "GURGAON_CYBER_HUB", "DLF Cyber City", "Gurgaon", "122002", "0124-87654321", "gurgaon@tms.com", 28.4595, 77.0266, "08:00-20:00"),
    ];
}