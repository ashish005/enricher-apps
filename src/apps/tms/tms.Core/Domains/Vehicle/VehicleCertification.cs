using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Shared.Core.Domains;
namespace TMS.DomainEntities
{
    public class VehicleCertification: OrgEntityAudit
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public int CertificateTypeId { get; set; }
        public int? CertificateDocumentId { get; set; }
        public DateOnly ValidityFrom { get; set; }
        public DateOnly ValidityTill { get; set; }
        public virtual Vehicle Vehicle { get; set; } = null!;
        public virtual VehicleCertificateType CertificateType { get; set; } = null!;
        
   }
}
