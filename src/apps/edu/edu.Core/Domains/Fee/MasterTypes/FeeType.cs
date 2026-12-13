using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations.Schema;

using Shared.Core.Domains;
using IMS.Services;
using IMS.Enums;
namespace IMS.CoreEntities
{
    public class FeeType : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public int CountryId { get; set; }
        public bool? IsRefundable { get; set; }
        [ForeignKey("Account")]
        public Guid AccountId { get; set; }
        public int? SortOrder { get; set; }
        public decimal Amount { get; set; }
        public int? DefaultFrequencyTypeId { get; set; }
        public DepositDurationTypeEnum? DepositDurationType { get; set; }
        public int VoucherTypeId { get; set; }
        public int? DefaultTaskId { get; set; } // OnEvent only
        public int? DefaultDay { get; set; }
        public int? DefaultMonth { get; set; }
        public virtual VoucherType VoucherType { get; set; } = null!;
        public virtual Account Account { get; set; } = null!;
        public virtual OrgTask DefaultTask { get; set; } = null!;
        public virtual FrequencyType DefaultFrequencyType { get; set; } = null!;
    }
}
