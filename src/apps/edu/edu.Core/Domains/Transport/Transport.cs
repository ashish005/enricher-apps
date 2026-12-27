using System;
using System.ComponentModel.DataAnnotations;
using Shared.Core;
namespace Edu.CoreEntities
{
    public class Transport : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        //public int? VendorId { get; set; }
        [StringLength(20)]
        public string ContactNo { get; set; } = null!;
    }
}
