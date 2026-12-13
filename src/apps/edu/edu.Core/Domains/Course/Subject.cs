using System;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class Subject : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public int CourseId { get; set; }
        public int CourseSectionId { get; set; }
        //public virtual CourseSection CourseSection { get; set; }
        public bool? IsDemo { get; set; }
    }
}
