namespace Shared.Core.Enums;

public enum PaymentMethod
{
    Cash = 1,
    BankTransfer = 2,
    CreditCard = 3,
    DebitCard = 4,
    Upi = 5,
    Cheque = 6,
    /// <summary>Paid on a hosted payment gateway page; the instrument is chosen there.</summary>
    Online = 7,
    Other = 99
}

public enum FREQUENCY_TYPE
{
    FIXED_TIME = 1,
    DAILY = 2,
    WEEKLY = 3,
    BIWEEKLY = 4,
    MONTHLY = 5,
    BIMONTHLY = 6,
    QUARTERLY = 7,
    SEMIANNUAL = 8,
    ANNUAL = 9,
    CUSTOM = 10
}

public static class ORG_SECTOR_TYPE
{
    public const string Company = "company";
    public const string RootSetup = "root_setup_org";
    public const string Education = "education";
    public const string RealEstate = "real_estate";
    public const string HealthCare = "health_care";
    public const string Retail = "retail";
    public const string Transportation = "transportation";
    public const string LeadGeneration = "lead_generation";
}
public static class ORG_SOFTWARE
{
    public const string ROOT_SETUP_BASE = "SETUP_BASE";
    public const string COMPANY_BASE = "COMPANY_BASE";
    public const string EDU_SUITE = "EDU_SUITE";
    public const string RMS = "RMS";
    public const string HMS = "HMS";
    public const string HSMS = "HSMS";
    public const string TMS = "TMS";

    public static class EDU_SUITE_Business
    {
        public const string University = "university";
        public const string College = "college";
        public const string School = "school";
        public const string Coaching = "coaching";
    }

    public static class RMS_Business
    {
        public const string Construction = "real_estate";
    }
    public static class HMS_Business
    {
        public const string Hospital = "hospital";
    }
    public static class HSMS_Business
    {
        public const string Hotel = "hotel";
        public const string Restaurant = "restaurant";
        public const string Cafeteria = "cafeteria";
    }

    public static class TMS_Business
    {
        public const string Uber_Lyft = "uber_lyft";
    }
}

public static class USER_TYPE
{
    //public const string SYSTEM_USER = "system";
    public const string EMPLOYEE = "employee";
    public const string CUSTOMER = "customer";
    public const string VENDOR = "vendor";
}

public static class SUPPLY_NATURE
{
    public const string SERVICE = "service";
    public const string GOODS = "goods";
}
