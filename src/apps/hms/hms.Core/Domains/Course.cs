namespace Hms.Core.Domains;
using Shared.Core.Domains;

public class Course : OrgBranchEntityAudit
{
    public Guid CourseId { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
}
