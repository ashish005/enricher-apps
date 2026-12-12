using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
namespace TMS.DomainEntities
{
    public class VehicleInspectionHead: OrgEntityAudit
    {
        public int Id { get; set; }
        [StringLength(50)]
        public string Name { get; set; } = null!;
        public bool CertificateRequired { get; set; }
   }
}