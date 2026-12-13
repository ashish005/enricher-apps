using System;
using System.Collections.Generic;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    public class StudyModeType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public bool? IsDefault { get; set; }
        public int? SortOrder { get; set; }
    }
}
