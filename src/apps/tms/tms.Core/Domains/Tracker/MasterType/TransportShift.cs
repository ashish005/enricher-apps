using Shared.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TMS.DomainEntities
{
    public class TransportShift : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        [StringLength(50)] public string? Code { get; set; }
        public TimeSpan StartFrom { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}