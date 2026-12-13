using System;
using System.ComponentModel.DataAnnotations;
using BAS.CoreEntities;
namespace IMS.CoreEntities
{
    public class Vechiles : OrgEntityAudit
    {
        public int Id {get; set; }
        [StringLength(100)]
        public string Name {get; set; }
        [StringLength(100)]
        public string No {get; set; }
        public int? TransportId {get; set; }
        public DateTime InsuranceDueOn {get; set; }
        public DateTime RoadTaxDueOn {get; set; }
    }
}
