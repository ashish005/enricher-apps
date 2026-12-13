using System;
using System.Linq;
using System.Collections.Generic;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class FeePenalityType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public virtual ICollection<FeePenalityTypeRule> Rules { get; set; } = new List<FeePenalityTypeRule>();
    }
}
