using Shared.Infra.Http;
using Microsoft.Extensions.Logging;

public sealed class ExchangeRateOptions : DownstreamApiOptions
{
    public const string SectionName = "ExternalApis:ExchangeRate";
}

public sealed record ExchangeRateResponse(string Base, string Date, IDictionary<string, decimal> Rates);

public sealed class ExchangeRateHttpService : DownstreamServiceBase
{
    private readonly ILogger<ExchangeRateHttpService> _logger;
    public ExchangeRateHttpService(IAuthenticatedHttpClient client, ILogger<ExchangeRateHttpService> logger) : base(client)
    {
        _logger = logger;
    }

    public async Task<ExchangeRateResponse?> GetLatestAsync(string @base, CancellationToken ct = default)
    {
        var url = $"latest?base={Uri.EscapeDataString(@base)}";
        return await ExecuteAsync(() => Client.GetAsync<ExchangeRateResponse>(url, ct), "GetLatest", _logger, ct);
    }
}
