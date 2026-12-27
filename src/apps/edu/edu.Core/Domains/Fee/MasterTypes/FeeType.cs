using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Shared.Core;
using IMS.Enums;
namespace Edu.CoreEntities;

public class FeeType : OrgEntityAudit
{
    public int Id { get; set; }
    public required string Name { get; set; }
        public string? Code { get; set; }
    public bool? IsRefundable { get; set; }
    [StringLength(200)] public string? ExternalAccountRef { get; set; }
    public int? SortOrder { get; set; }
    public decimal Amount { get; set; }
    public decimal TaxAmount { get; set; }
    public DepositDurationTypeEnum? DepositDurationType { get; set; }
    //public int? DefaultTaskId { get; set; } // OnEvent only
    public int? DefaultDay { get; set; }
    public int? DefaultMonth { get; set; }
    //public virtual OrgTask DefaultTask { get; set; } = null!;
    public FeeFrequencyTypeEnum FrequencyType { get; set; }
}
