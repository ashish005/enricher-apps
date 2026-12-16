using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core.Entities;
using Shared.Core.Enums;

namespace Shared.Infra.Services;

public interface IOutboxMessageWriter
{
    void AddOutBoxMessage<T>(T message, string destination, MessagePriority priority = MessagePriority.Normal) where T : class;
}

public sealed class OutboxMessageWriter(IServiceScopeFactory scopeFactory, ILogger<OutboxMessageWriter> logger)
    : IOutboxMessageWriter
{
    public void AddOutBoxMessage<T>(T message, string destination, MessagePriority priority = MessagePriority.Normal) where T : class
    {
        var json = System.Text.Json.JsonSerializer.Serialize(message);
        var messageType = typeof(T).FullName ?? typeof(T).Name;

        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DbContext>();

        var outboxMessage = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            MessageType = messageType,
            Destination = destination,
            Payload = json,
            Priority = priority,
            Status = Shared.Core.Entities.OutboxStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Set<OutboxMessage>().Add(outboxMessage);
        db.SaveChanges();

        logger.LogDebug("Added outbox message {MessageId} of type {MessageType} to {Destination}",
            outboxMessage.Id, messageType, destination);
    }
}