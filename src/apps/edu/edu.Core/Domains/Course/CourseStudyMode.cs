using System;
using System.Collections.Generic;
using Shared.Core.Domains;
using IMS.Enums;

namespace IMS.CoreEntities
{
    public class CourseStudyMode : OrgEntityAudit
    {
        public int Id { get; set; }
        public OrgStatusEnum Status { get; set; }
        public int CourseId { get; set; }
        public int StudyModeTypeId { get; set; }
        public virtual Course Course { get; set; } = null!;
        public virtual StudyModeType StudyModeType { get; set; } = null!;
        public bool? IsDemo { get; set; }
    }
}
