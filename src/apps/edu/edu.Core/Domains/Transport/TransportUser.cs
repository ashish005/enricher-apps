using System;
using System.ComponentModel.DataAnnotations;
using Shared.Core;
namespace Edu.CoreEntities
{
    public class TransportUser : OrgEntityAudit
    {
        public int Id { get; set; }
        public int VechileId { get; set; }
        public virtual Vechiles? Vechile { get; set; }
        [StringLength(200)]
        public string? ExternalSubject { get; set; }
    }
}
