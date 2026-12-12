using Shared.Core.Domains;

namespace TMS.DomainEntities
{
    public static class USER_ROLE
    {
        public const string DRIVER = "DRIVER";
        public const string CONTRACTOR = "CONTRACTOR";
    }

    public static class USER_TYPE
    {
        public const string EMPLOYEE = "EMPLOYEE";
        public const string VENDOR = "VENDOR";
    }

    public static class ACCOUNT_GROUP_TYPE
    {
        public const string CASH_ACCOUNT = "CASH_ACCOUNT";
        public const string DIGITAL = "DIGITAL";
        public const string DIRECT_EXPENSE = "DIRECT_EXPENSE";
        public const string DIRECT_INCOME = "DIRECT_INCOME";
        public const string BANK_ACCOUNT = "BANK_ACCOUNT";
    }

    public static class PAYMENT_SYSTEM_TYPE
    {
        public const string CASH = "CASH";
        public const string DIGITAL = "DIGITAL";
        public const string BANK = "BANK";
    }

    public static class VOUCHER_TYPE
    {
        public const string RECEIPT = "RECEIPT";
        public const string PAYMENT = "PAYMENT";
        public const string JOURNAL = "JOURNAL";
    }

    public class User : OrgBranchEntityAudit
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public int UserTypeId { get; set; }
        public string Name { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool IsDemo { get; set; }
        public virtual Account Account { get; set; } = null!;
        public virtual UserType UserType { get; set; } = null!;
        public virtual ICollection<UserRoleMapper> UserRoleMapper { get; set; } = new List<UserRoleMapper>();
        public virtual ProfileDocument Profile { get; set; } = null!;
    }

    public class UserType : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public required string MasterType { get; set; } = null!;
        public int AccountGroupId { get; set; }
    }

    public class UserRole : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public required string MasterType { get; set; } = null!;
        public int UserTypeId { get; set; }
        public virtual UserType UserType { get; set; } = null!;
    }

    public class UserRoleMapper : OrgEntityAudit
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public int RoleId { get; set; }
        public virtual User User { get; set; } = null!;
        public virtual UserRole Role { get; set; } = null!;
    }

    public class ProfileDocument : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public int? DocumentId { get; set; }
    }

    public class Account : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public required string Name { get; set; } = null!;
        public int AccountGroupId { get; set; }
        public decimal OpeningBalance { get; set; }
        public DateTime OpeningBalanceDate { get; set; }
        public int CreditDaysSale { get; set; }
        public int CreditDaysPurchase { get; set; }
        public bool BillByBill { get; set; }
        public decimal CreditLimit { get; set; }
        public virtual AccountGroup AccountGroup { get; set; } = null!;
    }

    public class AccountGroup : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public required string MasterType { get; set; } = null!;
        public int CountryId { get; set; }
    }

    public class Party : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public required string Name { get; set; } = null!;
    }

    public class TrxnMode : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
    }

    public class PaymentMode : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public int SystemTypeId { get; set; }
    }

    public class PaymentSystemType : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public required string MasterType { get; set; } = null!;
    }

    public class VoucherType : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public required string MasterType { get; set; } = null!;
        public virtual VoucherConfig Config { get; set; } = null!;
    }

    public class VoucherConfig : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
    }

    public class Journal : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
    }

    public class Employee : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public required string Name { get; set; } = null!;
    }

    public class MetricUnitType : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public string? SortName { get; set; }
    }

    public class AccountTransaction : OrgEntityAudit
    {
        public int Id { get; set; }
        public DateTime PostDate { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; } = null!;
        public int CurrencyId { get; set; }
        public decimal CurrencyRate { get; set; }
        public virtual ICollection<AccountTransactionValue> Values { get; set; } = new List<AccountTransactionValue>();
    }

    public class AccountTransactionValue : OrgEntityAudit
    {
        public int Id { get; set; }
        public int? AccountTransactionId { get; set; }
        public Guid AccountId { get; set; }
        public int AccountGroupId { get; set; }
        public DateTime Date { get; set; }
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public virtual AccountTransaction AccountTransaction { get; set; } = null!;
    }

    public class Receipt : OrgEntityAudit
    {
        public int Id { get; set; }
        public int? TrxnModeId { get; set; }
        public Guid? PartyId { get; set; }
        public Guid UserId { get; set; }
        public string VoucherNo { get; set; } = null!;
        public DateTime VoucherDate { get; set; }
        public int? VoucherTypeId { get; set; }
        public decimal NetAmount { get; set; }
        public string? Remark { get; set; }
        public int? TransactionId { get; set; }
        public virtual TrxnMode TrxnMode { get; set; } = null!;
        public virtual Party Party { get; set; } = null!;
        public virtual AccountTransaction Transaction { get; set; } = null!;
    }

    public class Payment : OrgEntityAudit
    {
        public int Id { get; set; }
        public int? TrxnModeId { get; set; }
        public Guid? PartyId { get; set; }
        public Guid UserId { get; set; }
        public string VoucherNo { get; set; } = null!;
        public DateTime VoucherDate { get; set; }
        public int? VoucherTypeId { get; set; }
        public decimal NetAmount { get; set; }
        public string? Remark { get; set; }
        public int? TransactionId { get; set; }
        public virtual TrxnMode TrxnMode { get; set; } = null!;
        public virtual Party Party { get; set; } = null!;
        public virtual User User { get; set; } = null!;
        public virtual AccountTransaction Transaction { get; set; } = null!;
    }

    public class OrgBranch : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int CurrMapperId { get; set; }
    }

    public class UserGroup : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public virtual ICollection<UserGroupRule> Rules { get; set; } = new List<UserGroupRule>();
    }

    public class UserGroupRule : OrgEntityAudit
    {
        public int Id { get; set; }
        public int? UserGroupId { get; set; }
        public int? UserFilterTypeId { get; set; }
        public virtual UserGroup UserGroup { get; set; } = null!;
        public virtual UserFilterType UserFilterType { get; set; } = null!;
    }

    public class UserFilterType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int? UserTypeId { get; set; }
        public virtual UserType UserType { get; set; } = null!;
    }

    public class OrgWorkflow : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string MasterType { get; set; } = null!;
        public int SortOrder { get; set; }
        public int? ParentId { get; set; }
        public virtual OrgWorkflow Parent { get; set; } = null!;
        public virtual ICollection<OrgWorkflow> Children { get; set; } = new List<OrgWorkflow>();
        public virtual ICollection<OrgWorkflowPhase> Phases { get; set; } = new List<OrgWorkflowPhase>();
    }

    public class OrgWorkflowPhase : OrgEntityAudit
    {
        public int Id { get; set; }
        public int OrgWorkflowId { get; set; }
        public string Name { get; set; } = null!;
        public int SortOrder { get; set; }
        public bool IsDefault { get; set; }
        public string Color { get; set; } = null!;
        public virtual OrgWorkflow OrgWorkflow { get; set; } = null!;
        public virtual ICollection<OrgWorkflowPhaseStep> Steps { get; set; } = new List<OrgWorkflowPhaseStep>();
    }

    public class OrgWorkflowPhaseStep : OrgEntityAudit
    {
        public int Id { get; set; }
        public int OrgWorkflowPhaseId { get; set; }
        public string Name { get; set; } = null!;
        public int SortOrder { get; set; }
        public string AssignedToRole { get; set; } = null!;
        public bool CanAutoGenerateTask { get; set; }
        public virtual OrgWorkflowPhase OrgWorkflowPhase { get; set; } = null!;
        public virtual ICollection<OrgWorkflowPhaseStepTask> Tasks { get; set; } = new List<OrgWorkflowPhaseStepTask>();
    }

    public class OrgWorkflowPhaseStepTask : OrgEntityAudit
    {
        public int Id { get; set; }
        public int OrgWorkflowPhaseStepId { get; set; }
        public string Name { get; set; } = null!;
        public string MasterType { get; set; } = null!;
        public virtual OrgWorkflowPhaseStep OrgWorkflowPhaseStep { get; set; } = null!;
    }
}
