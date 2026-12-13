using System;
using System.Collections.Generic;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class StudyStreamType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MasterType { get; set; }
        public int CountryId { get; set; }
        //public virtual ICollection<Course> Courses {get; set; }
    }
}
