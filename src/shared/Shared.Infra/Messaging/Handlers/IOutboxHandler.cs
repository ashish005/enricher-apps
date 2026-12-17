using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Services;

namespace Shared.Infra.Messaging.Handlers;

/// <summary>
/// Non-generic outbox handler contract used by the processor for dispatch.
/// Handlers are matched to outbox rows by <see cref="PayloadType"/>.
/// </summary>
public interface IOutboxHandler
{
    /// <summary>The payload CLR type this handler accepts (drives envelope deserialization).</summary>
    Type PayloadType { get; }

    Task HandleAsync(IServiceProvider services, object payload, OutboxMessage message, CancellationToken ct);
}

/// <summary>
/// Interface for handling a specific outbox payload type.
/// </summary>
/// <typeparam name="TPayload">The payload type this handler processes.</typeparam>
public interface IOutboxHandler<TPayload> : IOutboxHandler where TPayload : class
{
    /// <summary>Process the payload. Implement tenant context setup and business logic.</summary>
    Task HandleAsync(IServiceProvider services, TPayload payload, OutboxMessage message, CancellationToken ct);
}

/// <summary>
/// Strongly-typed handler base for convenience.
/// </summary>
/// <typeparam name="TPayload">The payload type this handler processes.</typeparam>
public abstract class OutboxHandlerBase<TPayload> : IOutboxHandler<TPayload> where TPayload : class
{
    public abstract Task HandleAsync(IServiceProvider services, TPayload payload, OutboxMessage message, CancellationToken ct);

    public virtual Type PayloadType => typeof(TPayload);

    Task IOutboxHandler.HandleAsync(IServiceProvider services, object payload, OutboxMessage message, CancellationToken ct)
        => HandleAsync(services, (TPayload)payload, message, ct);
}
