using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class OrgBatch : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Code { get; set; }
        public DateOnly StartDate { get; set; }
        public int OrgSessionId { get; set; }
        public int? StudyModeTypeId { get; set; }
        public virtual StudyModeType StudyModeType { get; set; } = null!;
        public virtual OrgSession OrgSession { get; set; } = null!;
        public ICollection<FeeChallan> FeeChallans { get; protected set; } = new List<FeeChallan>();
        public ICollection<StudentBatch> StudentBatch { get; protected set; } = new List<StudentBatch>();
        public bool? IsDemo { get; set; }
    }
}
