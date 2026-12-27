using System;
using System.Collections.Generic;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class StudyStreamType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Code { get; set; }
        public string MasterType { get; set; } = null!;
        //public virtual ICollection<Course> Courses {get; set; }
    }
}
