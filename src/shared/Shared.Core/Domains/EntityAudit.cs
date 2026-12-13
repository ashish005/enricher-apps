namespace Shared.Core.Domains;

public abstract class BaseEntityAudit
{
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    public bool IsLocked { get; set; } = false;
    public DateTimeOffset CreatedDate { get; set; }
    public Guid CreatedBy { get; set; }
}
public abstract class EntityAudit : BaseEntityAudit
{
    public DateTimeOffset? ModifiedDate { get; set; }
    public Guid? ModifiedBy { get; set; }
}

public abstract class OrgEntityAudit : EntityAudit
{
    public Guid OrgUnitId { get; set; }
}
public abstract class OrgBranchEntityAudit : OrgEntityAudit
{
    public Guid OrgBranchId { get; set; }
}

/// <summary>Org-tenant + country scoped master (Tier C). Country filter applied in BAL queries.</summary>
public abstract class OrgCountryEntityAudit : OrgEntityAudit
{
    public int CountryId { get; set; }
}
