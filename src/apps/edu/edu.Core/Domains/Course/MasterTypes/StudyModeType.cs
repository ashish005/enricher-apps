using System;
using System.Collections.Generic;
using Shared.Core;

namespace Edu.CoreEntities
{
    public class StudyModeType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Code { get; set; }
        public bool? IsDefault { get; set; }
        public int? SortOrder { get; set; }
    }
}
