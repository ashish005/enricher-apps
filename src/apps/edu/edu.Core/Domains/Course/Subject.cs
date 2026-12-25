using System;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class Subject : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public int CourseId { get; set; }
        public int CourseSectionId { get; set; }
        //public virtual CourseSection CourseSection { get; set; }
        public bool? IsDemo { get; set; }
    }
}
