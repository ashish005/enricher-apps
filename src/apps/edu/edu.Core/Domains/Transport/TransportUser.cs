using System;
using Shared.Core.Domains;
namespace IMS.CoreEntities
{
    public class TransportUser : OrgEntityAudit
    {
        public int Id { get; set; }
        public int VechileId { get; set; }
        public Guid UserId { get; set; }
    }
}
