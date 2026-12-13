using System;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
namespace IMS.CoreEntities
{
    public class Vechiles : OrgEntityAudit
    {
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        [StringLength(100)]
        public string No { get; set; } = null!;
        public int? TransportId { get; set; }
        public DateTime InsuranceDueOn { get; set; }
        public DateTime RoadTaxDueOn { get; set; }
    }
}
