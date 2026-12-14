using Shared.Core.Domains;

namespace TMS.DomainEntities
{
    public class MetricUnitType : OrgEntityAudit
    {
        public int Id { get; set; }
        public required string Name { get; set; } = null!;
        public string? SortName { get; set; }
    }

}
