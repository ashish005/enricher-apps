using System;
using System.Collections.Generic;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class CourseSection : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public int CourseId { get; set; }
        public bool? LateralEntryAllowed { get; set; }
        //public virtual Course Course { get; set; }
        public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
        public bool? IsDemo { get; set; }
    }
}
