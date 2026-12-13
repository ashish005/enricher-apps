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
    /// <summary>Executed by enricher-ai-extension from the org account/banking (distinct from hosted-gateway Online).</summary>
    EnricherAiPay = 8,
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


public static class USER_TYPE
{
    //public const string SYSTEM_USER = "system";
    public const string EMPLOYEE = "employee";
    public const string CUSTOMER = "customer";
    public const string VENDOR = "vendor";
}
