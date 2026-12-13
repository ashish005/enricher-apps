using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class StudyLevelType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string MasterType { get; set; } = null!;
        public int CountryId { get; set; }
        //public int? ParentId {get; set; }
        public int? SortOrder { get; set; }
        // public StudyLevelType Parent{get; set; }
        // public string ParentName => Parent?.Name;
        public virtual ICollection<StudyProgramType> ProgramTypes { get; set; } = new List<StudyProgramType>();
    }
}
