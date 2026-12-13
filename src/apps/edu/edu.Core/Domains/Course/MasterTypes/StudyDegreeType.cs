using System;
using System.Collections.Generic;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class StudyDegreeType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MasterType { get; set; }
        public int CountryId { get; set; }
    }
}
