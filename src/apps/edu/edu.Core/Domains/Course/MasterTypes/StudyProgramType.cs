using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class StudyProgramType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int StudyLevelId { get; set; }
        public int CountryId { get; set; }
        public virtual StudyLevelType StudyLevel { get; set; } = null!;
        //public virtual ICollection<Course> Courses {get; set; }
    }
}
