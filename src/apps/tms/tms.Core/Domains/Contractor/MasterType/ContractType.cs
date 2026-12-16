using Shared.Core;
namespace TMS.DomainEntities;

public class ContractType : OrgEntityAudit
{
    public int Id { get; set; }
    public required string Name { get; set; } = null!;
}