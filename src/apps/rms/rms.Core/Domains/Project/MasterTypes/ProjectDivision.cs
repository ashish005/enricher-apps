using Shared.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RMS.DomainEntities
{
    public class ProjectDivision: OrgEntityAudit
    {
        // Education ,Road
        public int Id { get; set; }  
        [StringLength(50)]
        public string? Code { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        [StringLength(40)]
        public string? MasterType { get; set; }
   }
}