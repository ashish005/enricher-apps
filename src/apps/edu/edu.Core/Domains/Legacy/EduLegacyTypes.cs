using Shared.Core.Domains;

namespace IMS.CoreEntities;

public class UserReservationCategoryType : OrgEntityAudit
{
    public int Id { get; set; }
    public string? Name { get; set; }
}