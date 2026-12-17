using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace Shared.Core;

public abstract class BaseEntityAudit
{
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    public bool IsLocked { get; set; } = false;
    public DateTimeOffset CreatedDate { get; set; }
    public Guid CreatedBy { get; set; }

    /// <summary>Domain events raised by this entity during the current unit of work.</summary>
    private readonly List<DomainEvent> _domainEvents = [];

    /// <summary>Read-only view of pending domain events.</summary>
    public IReadOnlyList<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>Registers a domain event to be published when the unit of work commits.</summary>
    public void AddDomainEvent(DomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }

    /// <summary>Clears pending domain events after they have been persisted to the outbox.</summary>
    public void ClearDomainEvents() => _domainEvents.Clear();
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
