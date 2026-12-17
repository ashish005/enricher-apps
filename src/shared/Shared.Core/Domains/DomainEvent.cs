namespace Shared.Core;

/// <summary>
/// Base for all domain events. Entities raise events in their domain methods;
/// the persistence interceptor serializes them to the transactional outbox so
/// downstream consumers (payments, notifications, finance, other services) are
/// eventually consistent without distributed transactions.
/// </summary>
public abstract record DomainEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.UtcNow;
}
