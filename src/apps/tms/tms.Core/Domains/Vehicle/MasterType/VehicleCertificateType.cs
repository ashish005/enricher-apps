using Shared.Core.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TMS.DomainEntities
{
    public class VehicleCertificateType: OrgEntityAudit
    {
        //Pollution, Fitness
        public int Id { get; set; }  
        [StringLength(50)]
        public string Name { get; set; }
        public string AuthorityName { get; set; }
        public bool IsDocumentRequired { get; set; }
   }
}