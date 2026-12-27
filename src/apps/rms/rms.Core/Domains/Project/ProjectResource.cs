using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core;
namespace RMS.DomainEntities
{
    public class ProjectResource : OrgBranchEntityAudit
    {
        public Guid Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        [StringLength(300)]
        public string? Description { get; set; }
        public Guid ModuleId { get; set; }
        public Guid? VendorExecutiveId { get; set; }
        public Guid? EmpExecutiveId { get; set; }
        public int ResourceTypeId { get; set; }
        public int? BillingTypeId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public decimal? EstimatedCost { get; set; }
        public DateTimeOffset? EstimatedStartDate { get; set; }
        public decimal? ApprovedCost { get; set; }
        public DateTimeOffset? ActualStartDate { get; set; }
        [StringLength(300)]
        public string? StatusRemark { get; set; }
        public Guid? AuditedById { get; set; }
        public DateTimeOffset AuditedDate { get; set; }
        [StringLength(300)]
        public string? AuditerRemark { get; set; }
        public virtual ProjectModule Module { get; set; } = null!;
        public virtual ProjectResourceType ResourceType { get; set; } = null!;
        public virtual ProjectBillingType? BillingType { get; set; }
        public virtual Employee? EmpExecutive { get; set; }
        public virtual ProjectAuditor? AuditedBy { get; set; }
        public virtual ICollection<ProjectTransaction> ProjectTransactions { get; set; } = new List<ProjectTransaction>();
        public object GetGridRow()
        {
            return new
            {
                Id = Id,
                Name = Name,
                Description = Description,

                ProjectId = Module?.ProjectId,
                ModuleId = ModuleId,

                VendorExecutiveId = VendorExecutiveId,
                EmpExecutiveId = EmpExecutiveId,

                ResourceTypeId = ResourceTypeId,
                BillingTypeId = BillingTypeId,
                PurchaseOrderId = PurchaseOrderId,

                EstimatedCost = EstimatedCost,
                EstimatedStartDate = EstimatedStartDate,

                ApprovedCost = ApprovedCost,
                ActualStartDate = ActualStartDate,
                StatusRemark = StatusRemark,

                AuditedById = AuditedById,
                AuditedDate = AuditedDate,
                AuditerRemark = AuditerRemark,

                Project = Module?.Project?.Name,
                ProjectModule = Module?.Name,
                EmpExecutive = EmpExecutive?.Name,
                //PurchaseOrder = PurchaseOrder?.Name,
                ResourceType = ResourceType?.Name,
                BillingType = BillingType?.Name
            };
        }
    }
}