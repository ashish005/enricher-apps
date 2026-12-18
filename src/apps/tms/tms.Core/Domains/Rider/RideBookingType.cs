using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core;

namespace TMS.DomainEntities
{
    public class RideBookingType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        [StringLength(50)] public string? Code { get; set; }
    }
}