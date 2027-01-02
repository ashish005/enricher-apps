using Shared.Infra.Http;
using Microsoft.Extensions.Logging;

public sealed class SlackOptions : DownstreamApiOptions
{
    public const string SectionName = "ExternalApis:Slack";
}

public sealed record SlackMessageResponse(bool Ok, string? Error, string? Channel, string? Ts);

public sealed class SlackHttpService : DownstreamServiceBase
{
    private readonly ILogger<SlackHttpService> _logger;
    public SlackHttpService(IAuthenticatedHttpClient client, ILogger<SlackHttpService> logger) : base(client)
    {
        _logger = logger;
    }

    public async Task<SlackMessageResponse?> PostMessageAsync(string channel, string text, CancellationToken ct = default)
    {
        return await ExecuteAsync(() => Client.PostAsync<SlackMessageResponse>("chat.postMessage", new { channel, text }, ct), "PostMessage", _logger, ct);
    }
}
