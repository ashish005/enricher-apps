using System;
using System.ComponentModel.DataAnnotations;
using Shared.Core;
namespace Edu.CoreEntities
{
    public class Vechiles : OrgEntityAudit
    {
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        [StringLength(100)]
        public string No { get; set; } = null!;
        public int? TransportId { get; set; }
        public DateOnly? InsuranceDueOn { get; set; }
        public DateOnly RoadTaxDueOn { get; set; }
    }
}
