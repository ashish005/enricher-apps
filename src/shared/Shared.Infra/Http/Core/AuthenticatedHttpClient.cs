using System.Net;
using System.Text;
using System.Text.Json;

namespace Shared.Infra.Http;

/// <summary>
/// High-level abstraction for making authenticated HTTP calls to downstream APIs.
/// The BearerTokenHandler injects a cached access token; the CorrelationIdHandler
/// propagates request tracing. Non-success responses throw DownstreamServiceException.
/// Transient failures (5xx, 429) are retried with exponential backoff.
/// </summary>
public interface IAuthenticatedHttpClient
{
    Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct = default);

    Task<T> GetAsync<T>(string requestUri, CancellationToken ct = default);

    Task<T> PostAsync<T>(string requestUri, object? body = null, CancellationToken ct = default);

    /// <summary>POST with extra per-request headers (e.g. Idempotency-Key).</summary>
    Task<T> PostAsync<T>(string requestUri, object? body, IDictionary<string, string>? headers, CancellationToken ct = default);

    Task<T> PutAsync<T>(string requestUri, object? body = null, CancellationToken ct = default);

    Task<T> PatchAsync<T>(string requestUri, object? body = null, CancellationToken ct = default);

    Task DeleteAsync(string requestUri, CancellationToken ct = default);

    Task<T> PostFormAsync<T>(string requestUri, IEnumerable<KeyValuePair<string, string>> formData, CancellationToken ct = default);
}

public sealed class AuthenticatedHttpClient : IAuthenticatedHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    private static readonly HttpStatusCode[] RetryableStatusCodes =
    {
        HttpStatusCode.InternalServerError, // 500
        HttpStatusCode.BadGateway,          // 502
        HttpStatusCode.ServiceUnavailable,  // 503
        HttpStatusCode.GatewayTimeout,      // 504
        (HttpStatusCode)429                 // Too Many Requests
    };

    public AuthenticatedHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };
    }

    public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct = default)
    {
        return _httpClient.SendAsync(request, ct);
    }

    public async Task<T> GetAsync<T>(string requestUri, CancellationToken ct = default)
    {
        var response = await SendWithRetryAsync(() => _httpClient.GetAsync(requestUri, ct), ct).ConfigureAwait(false);
        return await DeserializeAsync<T>(response, requestUri, ct, _jsonOptions).ConfigureAwait(false);
    }

    public Task<T> PostAsync<T>(string requestUri, object? body = null, CancellationToken ct = default)
        => PostAsync<T>(requestUri, body, null, ct);

    public async Task<T> PostAsync<T>(string requestUri, object? body, IDictionary<string, string>? headers, CancellationToken ct = default)
    {
        var response = await SendWithRetryAsync(() =>
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, requestUri) { Content = CreateJsonContent(body) };
            if (headers is not null)
                foreach (var header in headers)
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
            return _httpClient.SendAsync(request, ct);
        }, ct).ConfigureAwait(false);
        return await DeserializeAsync<T>(response, requestUri, ct, _jsonOptions).ConfigureAwait(false);
    }

    public async Task<T> PutAsync<T>(string requestUri, object? body = null, CancellationToken ct = default)
    {
        var content = CreateJsonContent(body);
        var response = await SendWithRetryAsync(() => _httpClient.PutAsync(requestUri, content, ct), ct).ConfigureAwait(false);
        return await DeserializeAsync<T>(response, requestUri, ct, _jsonOptions).ConfigureAwait(false);
    }

    public async Task<T> PatchAsync<T>(string requestUri, object? body = null, CancellationToken ct = default)
    {
        var content = CreateJsonContent(body);
        var response = await SendWithRetryAsync(() => _httpClient.PatchAsync(requestUri, content, ct), ct).ConfigureAwait(false);
        return await DeserializeAsync<T>(response, requestUri, ct, _jsonOptions).ConfigureAwait(false);
    }

    public async Task DeleteAsync(string requestUri, CancellationToken ct = default)
    {
        var response = await SendWithRetryAsync(() => _httpClient.DeleteAsync(requestUri, ct), ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    public async Task<T> PostFormAsync<T>(string requestUri, IEnumerable<KeyValuePair<string, string>> formData, CancellationToken ct = default)
    {
        var content = new FormUrlEncodedContent(formData);
        var response = await SendWithRetryAsync(() => _httpClient.PostAsync(requestUri, content, ct), ct).ConfigureAwait(false);
        return await DeserializeAsync<T>(response, requestUri, ct, _jsonOptions).ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> SendWithRetryAsync(Func<Task<HttpResponseMessage>> send, CancellationToken ct)
    {
        const int maxRetries = 2;
        var delay = TimeSpan.FromSeconds(1);

        for (int attempt = 0; ; attempt++)
        {
            try
            {
                var response = await send().ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    return response;
                }

                // Don't retry client errors (4xx) except 429.
                if ((int)response.StatusCode < 500 && response.StatusCode != (HttpStatusCode)429)
                {
                    var responseBody = await ReadBodyAsync(response);
                    await ReadAndDispose(response);
                    throw new DownstreamServiceException(response.StatusCode, response.RequestMessage?.RequestUri?.ToString() ?? string.Empty, responseBody);
                }

                // Retryable server error or 429.
                string? retryBody = null;
                if (attempt < maxRetries && RetryableStatusCodes.Contains(response.StatusCode))
                {
                    retryBody = await ReadBodyAsync(response);
                    await ReadAndDispose(response);
                    await Task.Delay(delay, ct).ConfigureAwait(false);
                    delay *= 2;
                    continue;
                }

                await ReadAndDispose(response);
                throw new DownstreamServiceException(response.StatusCode, response.RequestMessage?.RequestUri?.ToString() ?? string.Empty, retryBody);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (TaskCanceledException) when (ct.IsCancellationRequested)
            {
                throw new OperationCanceledException($"Request timed out after {_httpClient.Timeout.TotalSeconds}s.", ct);
            }
            catch (DownstreamServiceException)
            {
                throw;
            }
            catch (Exception) when (attempt < maxRetries)
            {
                await Task.Delay(delay, ct).ConfigureAwait(false);
                delay *= 2;
                continue;
            }
            catch (Exception ex)
            {
                throw new DownstreamServiceException(HttpStatusCode.InternalServerError, string.Empty, $"Request failed: {ex.Message}", ex);
            }
        }
    }

    private static async Task<T> DeserializeAsync<T>(HttpResponseMessage response, string requestUri, CancellationToken ct, JsonSerializerOptions jsonOptions)
    {
        var json = await ReadBodyAsync(response).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(json))
        {
            return default!;
        }

        return JsonSerializer.Deserialize<T>(json, jsonOptions) ?? default!;
    }

    private static StringContent? CreateJsonContent(object? body)
    {
        if (body is null)
        {
            return null;
        }

        var json = JsonSerializer.Serialize(body);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private static async Task<string> ReadBodyAsync(HttpResponseMessage response)
    {
        return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
    }

    private static async Task ReadAndDispose(HttpResponseMessage response)
    {
        try
        {
            await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        }
        catch
        {
            // Ignore read errors during cleanup.
        }
        response.Dispose();
    }
}
