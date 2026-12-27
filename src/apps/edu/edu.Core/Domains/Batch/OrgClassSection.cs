using System;
using System.Linq;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class OrgClassSection : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        [StringLength(100)]
        public required string Name { get; set; } = null!;
        [StringLength(20)]
        public string? Code { get; set; }
        public int OrgClassId { get; set; }
        public virtual OrgClass OrgClass { get; set; } = null!;
        public bool? IsDemo { get; set; }
        public ICollection<FeeChallan> FeeChallans { get; protected set; } = new List<FeeChallan>();
        public ICollection<StudentBatch> StudentBatch { get; protected set; } = new List<StudentBatch>();
    }
}
