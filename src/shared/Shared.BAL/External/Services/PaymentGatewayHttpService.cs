using System.Net;
using Shared.Infra.Http;
using Microsoft.Extensions.Logging;

public sealed class PaymentGatewayOptions : DownstreamApiOptions
{
    public const string SectionName = "ExternalApis:PaymentGateway";
}

public sealed record CreatePaymentIntentRequest(decimal Amount, string Currency, string? CustomerId = null, string? IdempotencyKey = null);
public sealed record CreatePaymentIntentResponse(string PaymentIntentId, string Status, string? ClientSecret);

public sealed class PaymentGatewayHttpService : DownstreamServiceBase
{
    private readonly ILogger<PaymentGatewayHttpService> _logger;
    public PaymentGatewayHttpService(IAuthenticatedHttpClient client, ILogger<PaymentGatewayHttpService> logger) : base(client)
    {
        _logger = logger;
    }

    public async Task<CreatePaymentIntentResponse?> CreatePaymentIntentAsync(CreatePaymentIntentRequest req, CancellationToken ct = default)
    {
        var body = new
        {
            amount = (long)(req.Amount * 100m),
            currency = req.Currency,
            customer = req.CustomerId
        };

        return await ExecuteAsync(() => Client.PostAsync<CreatePaymentIntentResponse>("v1/payment_intents", body, ct), "CreatePaymentIntent", _logger, ct);
    }
}
