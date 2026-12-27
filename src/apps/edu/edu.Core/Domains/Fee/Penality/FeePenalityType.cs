using System;
using System.Linq;
using System.Collections.Generic;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class FeePenalityType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Code { get; set; }
        public virtual ICollection<FeePenalityTypeRule> Rules { get; set; } = new List<FeePenalityTypeRule>();
    }
}
