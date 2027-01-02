using Shared.Infra.Http;
using Microsoft.Extensions.Logging;

public sealed class CurrencyConversionOptions : DownstreamApiOptions
{
    public const string SectionName = "ExternalApis:CurrencyConversion";
}

public sealed record ConversionResponse(decimal Result, string From, string To, decimal Amount);

public sealed class CurrencyConversionHttpService : DownstreamServiceBase
{
    private readonly ILogger<CurrencyConversionHttpService> _logger;
    public CurrencyConversionHttpService(IAuthenticatedHttpClient client, ILogger<CurrencyConversionHttpService> logger) : base(client)
    {
        _logger = logger;
    }

    public async Task<ConversionResponse?> ConvertAsync(decimal amount, string from, string to, CancellationToken ct = default)
    {
        var url = $"convert?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}&amount={amount}";
        return await ExecuteAsync(() => Client.GetAsync<ConversionResponse>(url, ct), "Convert", _logger, ct);
    }
}
