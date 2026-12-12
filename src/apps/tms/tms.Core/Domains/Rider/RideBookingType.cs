using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities
{
    public class RideBookingType: OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
   }
}