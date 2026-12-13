using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class OrgBatch : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public int OrgSessionId { get; set; }
        public int? StudyModeTypeId { get; set; }
        public virtual StudyModeType StudyModeType { get; set; }
        public virtual OrgSession OrgSession { get; set; }
        public ICollection<FeeChallan> FeeChallans { get; protected set; }
        public ICollection<StudentBatch> StudentBatch { get; protected set; }
        public bool? IsDemo { get; set; }
    }
}