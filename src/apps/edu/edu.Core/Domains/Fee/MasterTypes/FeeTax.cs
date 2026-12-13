using System;
using Shared.Core.Domains;
namespace IMS.CoreEntities
{
    public class FeeTax : OrgEntityAudit
    {
        public int Id { get; set; }
        public int FeeTypeId { get; set; }
        public int TaxMapperId { get; set; }
        public int StudyModeTypeId { get; set; }
        public int StudyLevelTypeId { get; set; }
        public virtual StudyLevelType StudyLevelType { get; set; } = null!;
        public virtual FeeType FeeType { get; set; } = null!;
        public virtual TaxMapper TaxMapper { get; set; } = null!;
        public virtual StudyModeType StudyModeType { get; set; } = null!;
    }
}
