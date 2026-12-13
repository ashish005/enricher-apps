using System;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
namespace IMS.CoreEntities
{
    public class TransportUser : OrgEntityAudit
    {
        public int Id { get; set; }
        public int VechileId { get; set; }
        [StringLength(200)]
        public string? ExternalSubject { get; set; }
    }
}
