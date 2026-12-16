using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Core;
using Shared.Infra.Persistence.DbContext.Helper;

namespace Shared.Infra.Messaging;

public sealed record MessageRoutingContext(Type MessageType);
public sealed record MessageRouteDecision(MessageProvider Provider, string? Destination, int MaxAttempts);

public interface IMessageRouteResolver
{
    Task<MessageRouteDecision> ResolveAsync(MessageDirection Direction, MessageRoutingContext context, CancellationToken cancellationToken);
}

/// <summary>
/// Resolves the active MessageRoute row for a (direction, message type) pair, cached
/// briefly so publishes don't hit the database every time. Falls back to the
/// Background provider with the payload type name as destination when no route matches.
/// </summary>
public sealed class DatabaseMessageRouteResolver(
    CoreDbContext db,
    IMemoryCache cache,
    IOptions<MessagingOptions> options,
    ILogger<DatabaseMessageRouteResolver> logger) : IMessageRouteResolver
{
    private static readonly TimeSpan NegativeCacheDuration = TimeSpan.FromSeconds(10);

    public async Task<MessageRouteDecision> ResolveAsync(MessageDirection direction, MessageRoutingContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        var messageTypeName = context.MessageType.FullName ?? context.MessageType.Name;
        var cacheKey = $"msgroute:{(int)direction}:{messageTypeName}";

        if (cache.TryGetValue(cacheKey, out MessageRouteDecision? cached) && cached is not null)
            return cached;

        var now = DateTimeOffset.UtcNow;
        var route = await db.Set<MessageRoute>().AsNoTracking()
            .Where(r => r.MessageType == messageTypeName &&
                        r.Direction == direction &&
                        r.Enabled && !r.IsDeleted &&
                        (!r.EffectiveFrom.HasValue || r.EffectiveFrom <= now) &&
                        (!r.EffectiveTo.HasValue || r.EffectiveTo >= now))
            .OrderByDescending(r => r.Priority)
            .ThenByDescending(r => r.CreatedDate)
            .FirstOrDefaultAsync(cancellationToken);

        MessageRouteDecision decision;
        TimeSpan ttl;

        if (route is null)
        {
            decision = new MessageRouteDecision(
                MessageProvider.Background,
                messageTypeName,
                options.Value.DefaultMaxAttempts);
            ttl = NegativeCacheDuration;
            logger.LogDebug("No message route for {Direction}/{MessageType}; defaulting to Background", direction, messageTypeName);
        }
        else
        {
            decision = new MessageRouteDecision(route.Provider, route.Destination ?? messageTypeName, route.MaxAttempts);
            ttl = TimeSpan.FromSeconds(Math.Max(1, options.Value.RouteCacheSeconds));
        }

        cache.Set(cacheKey, decision, ttl);
        return decision;
    }
}
