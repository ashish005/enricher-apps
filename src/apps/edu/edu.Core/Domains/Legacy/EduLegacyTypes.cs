using Shared.Core;

namespace Edu.CoreEntities;

public class UserReservationCategoryType : OrgEntityAudit
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Code { get; set; }
}