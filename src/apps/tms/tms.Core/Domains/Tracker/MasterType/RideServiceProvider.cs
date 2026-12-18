using Shared.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace TMS.DomainEntities
{
    public class RideServiceProvider : OrgEntityAudit
    {
        //Definitive OLA
        public int Id { get; set; }
        [StringLength(100)] public string Name { get; set; } = null!;
        [StringLength(50)] public string? Code { get; set; }
    }
}