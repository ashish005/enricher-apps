using Shared.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TMS.DomainEntities
{
    public class FuelType : OrgEntityAudit
    {
        //Regular Gasoline, Premium Gasoline, Diesel, Electricity, Midgrade Gasoline, Natural Gas, Hydrogen, Petrol
        public int Id { get; set; }
        [StringLength(50)] public string Name { get; set; } = null!;
        [StringLength(50)] public string? Code { get; set; }
    }
}