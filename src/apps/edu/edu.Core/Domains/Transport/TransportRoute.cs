using System;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
namespace IMS.CoreEntities
{
    public class TransportRoute : OrgEntityAudit
    {
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        [StringLength(100)]
        public string OwnerName { get; set; } = null!;
        [StringLength(20)]
        public string OwnerContactNo { get; set; } = null!;
    }
}
