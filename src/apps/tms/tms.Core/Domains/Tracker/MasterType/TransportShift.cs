using Shared.Core.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TMS.DomainEntities
{
    public class TransportShift: OrgEntityAudit
    {
        public int Id { get; set; } 
        public string Name { get; set; } = null!;
        public TimeSpan StartFrom { get; set; }
        public TimeSpan EndTime { get; set; }
   }
}