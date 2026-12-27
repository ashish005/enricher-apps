using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class StudyProgramType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Code { get; set; }
        public int StudyLevelId { get; set; }
        public virtual StudyLevelType StudyLevel { get; set; } = null!;
        //public virtual ICollection<Course> Courses {get; set; }
    }
}
