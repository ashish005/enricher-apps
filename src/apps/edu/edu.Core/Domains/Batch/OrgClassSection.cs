using System;
using System.Linq;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class OrgClassSection : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int OrgClassId { get; set; }
        public virtual OrgClass OrgClass { get; set; }
        public bool? IsDemo { get; set; }
        public ICollection<FeeChallan> FeeChallans { get; protected set; }
        public ICollection<StudentBatch> StudentBatch { get; protected set; }
    }
}