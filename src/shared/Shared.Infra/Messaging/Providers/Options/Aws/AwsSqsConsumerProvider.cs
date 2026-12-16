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
/// <summary>
/// SQS consumer: destination is the queue URL. Visibility timeout provides the lease;
/// Acknowledge deletes the message, Abandon resets visibility for immediate redelivery.
/// </summary>
public sealed class SqsConsumerProvider : IMessageConsumerProvider, IAsyncDisposable
{
    private readonly AmazonSQSClient _sqs;
    private readonly AwsMessagingOptions _aws;
    private readonly ILogger<SqsConsumerProvider> _logger;

    public SqsConsumerProvider(IOptions<MessagingOptions> options, ILogger<SqsConsumerProvider> logger)
    {
        _aws = options.Value.Aws;
        _sqs = new AmazonSQSClient(RegionEndpoint.GetBySystemName(_aws.Region));
        _logger = logger;
    }

    public MessageProvider Provider => MessageProvider.AwsSnsSqs;

    public async IAsyncEnumerable<ConsumedMessage> ConsumeAsync(
        string destination, [EnumeratorCancellation] CancellationToken ct = default)
    {
        _logger.LogInformation("SQS consumer polling {QueueUrl}", destination);

        while (!ct.IsCancellationRequested)
        {
            ReceiveMessageResponse response;
            try
            {
                response = await _sqs.ReceiveMessageAsync(new ReceiveMessageRequest
                {
                    QueueUrl = destination,
                    MaxNumberOfMessages = _aws.MaxNumberOfMessages,
                    WaitTimeSeconds = _aws.WaitTimeSeconds,
                    VisibilityTimeout = _aws.VisibilityTimeoutSeconds,
                }, ct);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "SQS receive failed on {QueueUrl}; retrying", destination);
                await Task.Delay(TimeSpan.FromSeconds(2), ct);
                continue;
            }

            foreach (var sqsMessage in response.Messages)
            {
                yield return new ConsumedMessage
                {
                    Destination = destination,
                    SerializedEnvelope = sqsMessage.Body,
                    AcknowledgeAsync = async c =>
                    {
                        try { await _sqs.DeleteMessageAsync(destination, sqsMessage.ReceiptHandle, c); }
                        catch (Exception ex) { _logger.LogWarning(ex, "SQS delete failed for message {MessageId}", sqsMessage.MessageId); }
                    },
                    AbandonAsync = async c =>
                    {
                        try
                        {
                            await _sqs.ChangeMessageVisibilityAsync(destination, sqsMessage.ReceiptHandle, 0, c);
                        }
                        catch (Exception ex) { _logger.LogWarning(ex, "SQS visibility reset failed for message {MessageId}", sqsMessage.MessageId); }
                    },
                };
            }
        }
    }

    public ValueTask DisposeAsync()
    {
        _sqs.Dispose();
        return ValueTask.CompletedTask;
    }
}
