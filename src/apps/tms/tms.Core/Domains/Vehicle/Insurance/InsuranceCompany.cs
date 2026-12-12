using Shared.Core.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace TMS.DomainEntities
{
    public class InsuranceCompany: OrgEntityAudit
    {
        public int Id { get; set; }  
        [StringLength(100)]
        public string Name { get; set; } = null!;
        public int CountryId { get; set; }
   }
}