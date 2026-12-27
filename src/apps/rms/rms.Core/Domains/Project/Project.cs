using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace RMS.DomainEntities
{
    public class Project : OrgBranchEntityAudit
    {
        public Guid Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        [StringLength(40)]
        public string? ShortName { get; set; }
        [StringLength(20)]
        public string? Code { get; set; }
        [StringLength(300)]
        public string? Description { get; set; }

        public Guid? CustomerId { get; set; }

        public Guid? ManagerId { get; set; }
        public int? BillingTypeId { get; set; }
        public int ProjectTypeId { get; set; }
        public int DivisionId { get; set; }
        public string? TimeZoneId { get; set; }
        [StringLength(3)]
        public string? CurrencyCode { get; set; }
        public decimal ExpectedCost { get; set; }
        public decimal ApprovedAmount { get; set; }
        public decimal AdvanceAmount { get; set; }
        public DateTimeOffset? ExpectedStartDate { get; set; }
        public int? ExpectedDurationDays { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public bool HasMultiModule { get; set; }
        public bool HasWorkFlow { get; set; }
        public int? OrgWorkflowId { get; set; }

        /// <summary>External reference to the accounting voucher in enricher-ai-extension.</summary>
        [StringLength(100)]
        public string? ExternalVoucherRef { get; set; }

        /// <summary>External reference to the invoice in enricher-ai-extension.</summary>
        [StringLength(100)]
        public string? ExternalInvoiceId { get; set; }

        /// <summary>External reference to the payment in enricher-ai-extension.</summary>
        [StringLength(100)]
        public string? ExternalPaymentRef { get; set; }

        public virtual OrgWorkflow? OrgWorkflow { get; set; }

        public virtual Customer? Customer { get; set; }
        public virtual Employee? Manager { get; set; }
        public virtual ProjectType ProjectType { get; set; } = null!;
        public virtual ProjectDivision Division { get; set; } = null!;
        public virtual ProjectBillingType? BillingType { get; set; }
        public ICollection<ProjectModule> Modules { get; set; } = new List<ProjectModule>();

        public object UserAuditInfo =>
            new
            {
                CreatedBy = CreatedBy,
                CreatedDate = CreatedDate,
                ModifiedBy = ModifiedBy,
                ModifiedDate = ModifiedDate
            };

        public decimal ApprovedBudget => Modules?.Sum(r => r.ApprovedCost ?? 0m) ?? ApprovedAmount;

        public object GetGridRow() => new
        {
            Id,
            Name,
            ShortName,
            Code,
            Description,
            CustomerId,
            ManagerId,
            BillingTypeId,
            ProjectTypeId,
            DivisionId,
            TimeZoneId,
            CurrencyCode,
            ExpectedCost,
            ApprovedAmount,
            AdvanceAmount,
            ExpectedStartDate,
            ExpectedDurationDays,
            StartDate,
            EndDate,
            HasMultiModule,
            HasWorkFlow,
            OrgWorkflowId,
            ExternalVoucherRef,
            ExternalInvoiceId,
            ExternalPaymentRef,
            ProjectType = ProjectType?.Name,
            Division = Division?.Name,
            BillingType = BillingType?.Name,
            Customer = Customer?.Name,
            Manager = Manager?.Name,
            Workflow = OrgWorkflow?.Name,
            UserAuditInfo
        };
    }
}
