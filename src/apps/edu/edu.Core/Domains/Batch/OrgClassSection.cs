using System;
using System.Linq;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class OrgClassSection : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Code { get; set; }
        public int OrgClassId { get; set; }
        public virtual OrgClass OrgClass { get; set; } = null!;
        public bool? IsDemo { get; set; }
        public ICollection<FeeChallan> FeeChallans { get; protected set; } = new List<FeeChallan>();
        public ICollection<StudentBatch> StudentBatch { get; protected set; } = new List<StudentBatch>();
    }
}
