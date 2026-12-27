using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class OrgSession : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        [StringLength(100)]
        public required string Name { get; set; } = null!;
        [StringLength(20)]
        public string? Code { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public List<OrgBatch> OrgBatch { get; protected set; } = new List<OrgBatch>();
    }
}
