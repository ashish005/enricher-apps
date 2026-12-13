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
        public string Name { get; set; }
        public int StudyModeTypeId { get; set; }
        public Guid? ClassTeacherId { get; set; }
        public virtual ICollection<OrgClassSection> ClassSections { get; set; }
        public bool? IsDemo { get; set; }
        public virtual StudyModeType StudyModeType { get; set; }
        public virtual Employee ClassTeacher { get; set; }
        public ICollection<FeeChallan> FeeChallans { get; protected set; }
        public ICollection<StudentBatch> StudentBatch { get; protected set; }
    }
}
