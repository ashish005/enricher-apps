using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class OrgClass : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int StudyModeTypeId { get; set; }
        //public Guid? ClassTeacherId { get; set; }
        public virtual ICollection<OrgClassSection> ClassSections { get; set; } = new List<OrgClassSection>();
        public bool? IsDemo { get; set; }
        public virtual StudyModeType StudyModeType { get; set; } = null!;
        //public virtual Employee ClassTeacher { get; set; } = null!;
        public ICollection<FeeChallan> FeeChallans { get; protected set; } = new List<FeeChallan>();
        public ICollection<StudentBatch> StudentBatch { get; protected set; } = new List<StudentBatch>();
    }
}
