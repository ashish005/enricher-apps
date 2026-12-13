using System;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
namespace IMS.CoreEntities
{
    public class TransportRouteSchedule : OrgEntityAudit
    {
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        public int VechileId { get; set; }
        public int RouteId { get; set; }
        // [DataType(DataType.Time)]
        public TimeSpan StartTime { get; set; }
        public Guid? ExecutiveId { get; set; }
    }
}
