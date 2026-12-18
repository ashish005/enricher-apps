using Shared.Core;
using System.ComponentModel.DataAnnotations;

namespace TMS.DomainEntities
{
    public class MetricUnitType : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        [StringLength(50)] public string? Code { get; set; }
        public string? SortName { get; set; }
    }

}
