namespace Shared.Core.Enums;

public enum AccountNatureEnum
{
    Asset = 1,
    Liability = 2,
    Equity = 3,
    Revenue = 4,
    Income = 5,
    Expense = 6
}

public enum BankAccountIdentifierType
{
    IBAN = 1,
    SWIFT_BIC = 2,
    ABA_ROUTING = 3,
    IFSC = 4,
    MICR = 5,
    SORT_CODE = 6,
    TRANSIT_NUMBER = 7,
    BSB = 8,
    CLABE = 9,
    OTHER = 99
}

public enum JournalEntryStatus
{
    Draft = 1,
    Posted = 2,
    Reversed = 3,
    Cancelled = 4
}

public enum JournalEntryType
{
    General = 1,
    Sales = 2,
    Purchase = 3,
    Receipt = 4,
    Payment = 5,
    Bank = 6,
    Cash = 7,
    Transfer = 8,
    Adjustment = 9,
    OpeningBalance = 10,
    Closing = 11,
    Reversal = 12
}

public enum TransactionSource
{
    Web = 1,
    Mobile = 2,
    Api = 3,
    Import = 4,
    BankFeed = 5,
    PaymentGateway = 6,
    Worker = 7,
    System = 8
}

public enum PaymentSystemCategoryEnum
{
    Cash = 1,
    Card = 2,
    Bank = 3,
    Wallet = 4,
    Digital = 5,
    Voucher = 6,
    Gateway = 7,
    Pos = 8,
    Api = 9,
    MobileMoney = 10,
    BuyNowPayLater = 11,
    Crypto = 12,
    Other = 99
}

public enum PaymentRailType { Generic = 1, Domestic = 2, Regional = 3, International = 4, CardNetwork = 5, Wallet = 6, MobileMoney = 7, DigitalAsset = 8 }

public enum PaymentProviderType { Bank = 1, PaymentGateway = 2, Acquirer = 3, Wallet = 4, MobileMoneyOperator = 5, PaymentProcessor = 6, OpenBankingProvider = 7, DigitalAssetProvider = 8 }

public static class VOUCHER_TYPE
{
    public const string PURCHASE = "purchase";
    public const string PURCHASE_RETURN = "purchase_return";
    public const string PAYMENT = "payment";
    public const string RECEIPT = "receipt";
    public const string SALE = "sale";
    public const string SALE_RETURN = "sale_return";
    public const string JOURNAL = "journal";
    public const string CONTRA = "contra";
    public const string QUOTATION = "quotation";
    public const string SALE_ORDER = "sale_order";
    public const string PURCHASE_ORDER = "purchase_order";
    public const string STOCK_TRANSFER = "stock_transfer";
    public const string DEBIT_NOTE = "debit_note";
    public const string CREDIT_NOTE = "credit_note";
}

public static class PAYMENT_SYSTEM_TYPE
{
    public const string POS = "pos";
    public const string DIGITAL = "digital";
    public const string CASH = "cash";
    public const string WALLET = "wallet";
    public const string BANK = "bank";
    public const string VOUCHER = "voucher";
    public const string API = "api";
}

public static class BANK_INSTRUMENT_TYPE
{
    public const string CHEQUE = "cheque";
    public const string BANK_TRANSFER = "bank_transfer";
    public const string DD = "dd";
}
