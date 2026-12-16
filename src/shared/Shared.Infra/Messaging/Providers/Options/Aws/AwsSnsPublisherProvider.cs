using System.Runtime.CompilerServices;
using Amazon;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Amazon.SQS;
using Amazon.SQS.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Core;
using Shared.Infra.Messaging;

namespace Shared.Infra.Messaging.Providers.Aws;

/// <summary>SNS publisher: destination is the topic ARN.</summary>
public sealed class SnsPublisherProvider : IMessagePublisherProvider, IAsyncDisposable
{
    private readonly IAmazonSimpleNotificationService _sns;
    private readonly ILogger<SnsPublisherProvider> _logger;

    public SnsPublisherProvider(IOptions<MessagingOptions> options, ILogger<SnsPublisherProvider> logger)
    {
        var aws = options.Value.Aws;
        _sns = new AmazonSimpleNotificationServiceClient(RegionEndpoint.GetBySystemName(aws.Region));
        _logger = logger;
    }

    public MessageProvider Provider => MessageProvider.AwsSnsSqs;

    public async Task PublishAsync(string destination, string serializedEnvelope, CancellationToken ct = default)
    {
        var response = await _sns.PublishAsync(new PublishRequest
        {
            TopicArn = destination,
            Message = serializedEnvelope,
        }, ct);
        _logger.LogDebug("Published to SNS topic {TopicArn} (message {MessageId})", destination, response.MessageId);
    }

    public ValueTask DisposeAsync()
    {
        _sns.Dispose();
        return ValueTask.CompletedTask;
    }
}