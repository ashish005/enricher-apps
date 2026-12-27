using Shared.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RMS.DomainEntities
{
    public class ProjectBillingType: OrgEntityAudit
    {
        // Contract ,InVoice ,Subscription BAsed, Service Based
        public int Id { get; set; }  
        [StringLength(50)]
        public string? Code { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        [StringLength(40)]
        public string? MasterType{ get; set; }
        [StringLength(300)]
        public string? Description{ get; set; }
   }
}