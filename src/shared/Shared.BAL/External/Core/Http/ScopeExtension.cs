using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shared.BAL.Http;
using Shared.BAL.Http.Handlers;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        /// <summary>
        /// Registers reusable, production-grade authenticated HTTP clients with
        /// client-credentials token caching, Bearer token injection, and correlation ID propagation.
        /// Supports multiple OAuth providers via keyed <see cref="IAccessTokenProvider"/>
        /// registrations under each <c>TokenAuthentication:{name}</c> config section.
        /// </summary>
        public static IServiceCollection RegisterBALCoreHttpClients(this IServiceCollection services, IConfiguration configuration)
        {
            // Additional OAuth providers under TokenAuthentication:<name> sections.
            foreach (var child in configuration.GetSection(TokenAuthenticationOptions.SectionName).GetChildren())
            {
                var sectionName = $"{TokenAuthenticationOptions.SectionName}:{child.Key}";
                services
                    .AddOptions<TokenAuthenticationOptions>(sectionName)
                    .BindConfiguration(sectionName)
                    // Authority is environment-specific (lives in .env, not appsettings.json) and is
                    // validated at runtime by ClientCredentialsTokenProvider when the token is first requested.
                    .Validate(o => !string.IsNullOrWhiteSpace(o.Authority), $"{sectionName}:Authority is required.")
                    .Validate(o => !string.IsNullOrWhiteSpace(o.ClientId), $"{sectionName}:ClientId is required.")
                    .Validate(o => !string.IsNullOrWhiteSpace(o.ClientSecret), $"{sectionName}:ClientSecret is required.")
                    .Validate(o => !string.IsNullOrWhiteSpace(o.Scope), $"{sectionName}:Scope is required.")
                    .ValidateOnStart();
            }

            // Dedicated client for OIDC discovery + token requests (no Bearer handler).
            // services.AddHttpClient("TokenAuthentication:IdentityToken", client =>
            // {
            //     client.Timeout = TimeSpan.FromSeconds(15);
            // });

            // Token client factory (loose coupling: no hard-coded "IdentityToken" name in the provider).
            // IHttpClientFactory is built-in; each keyed token provider creates its own HttpClient.

            // Default token provider keyed as "IdentityToken".
            // services.AddKeyedSingleton<IAccessTokenProvider>("TokenAuthentication:IdentityToken", (sp, key) =>
            // {
            //     var options = sp.GetRequiredService<IOptions<TokenAuthenticationOptions>>().Value;
            //     return new IdentityTokenProvider(sp.GetRequiredService<IHttpClientFactory>(), Microsoft.Extensions.Options.Options.Create(options));
            // });

            // Default token provider keyed as "IdentityToken" (bound to TokenAuthentication section).
            // services.AddKeyedSingleton<IAccessTokenProvider>("IdentityToken", (sp, key) =>
            // {
            //     var options = sp.GetRequiredService<IOptions<TokenAuthenticationOptions>>().Value;
            //     return new IdentityTokenProvider(sp.GetRequiredService<IHttpClientFactory>(), Microsoft.Extensions.Options.Options.Create(options));
            // });

            // Additional token providers keyed by their section name (e.g. "Stripe", "Google").
            foreach (var child in configuration.GetSection(TokenAuthenticationOptions.SectionName).GetChildren())
            {
                var key = child.Key;
                var sectionName = $"{TokenAuthenticationOptions.SectionName}:{key}";
                services.AddKeyedSingleton<IAccessTokenProvider>(key, (sp, k) =>
                {
                    var optionsMonitor = sp.GetRequiredService<IOptionsMonitor<TokenAuthenticationOptions>>();
                    var options = optionsMonitor.Get(sectionName);
                    return new IdentityTokenProvider(sp.GetRequiredService<IHttpClientFactory>(), Microsoft.Extensions.Options.Options.Create(options));
                });
            }

            // Delegating handlers.
            services.AddTransient<CorrelationIdHandler>();
            return services;
        }

        /// <summary>
        /// Registers a downstream API service with its own named HttpClient and config section.
        /// One call per downstream API. Example:
        ///     services.RegisterDownstreamApi<IdentityHttpService, IdentityApiOptions>(configuration, "IdentityApi");
        /// This reads <c>IdentityApi__BaseUrl</c> from .env, registers a named HttpClient with the
        /// appropriate auth handler (Bearer / ApiKey / StaticBearer / None) and correlation ID
        /// propagation, and registers the service as scoped.
        /// </summary>
        public static IServiceCollection RegisterDownstreamApi<TService, TOptions>(this IServiceCollection services, IConfiguration configuration, string sectionName, string? clientName = null, bool requireAuth = true)
            where TService : class, IDownstreamApiService
            where TOptions : DownstreamApiOptions, new()
        {
            var name = clientName ?? typeof(TService).Name;

            // Register options for this downstream API's config section.
            services.AddOptions<TOptions>().BindConfiguration(sectionName).ValidateOnStart();

            // Register a named HttpClient for this API.
            var builder = services.AddHttpClient(name, (sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<TOptions>>().Value;
                if (!string.IsNullOrWhiteSpace(options.BaseUrl))
                {
                    client.BaseAddress = new Uri(options.BaseUrl);
                }
                // Clamp timeout to HttpClient.MaxTimeout (~24 days) to avoid ArgumentOutOfRangeException.
                var timeout = options.Timeout;
                var maxTimeout = TimeSpan.FromMilliseconds(int.MaxValue - 1);
                client.Timeout = timeout > maxTimeout ? maxTimeout : timeout;
            });

            // Correlation ID (outermost), then default headers, then auth (innermost so the
            // authorization header is not overwritten by default headers).
            builder.AddHttpMessageHandler<CorrelationIdHandler>();

            // Default headers applied to every request; caller-supplied headers take precedence.
            builder.AddHttpMessageHandler(sp =>
            {
                var options = sp.GetRequiredService<IOptions<TOptions>>().Value;
                return new DefaultHeadersHandler(options.DefaultHeaders);
            });

            // Auth handler. Skipped entirely when authentication is not required for this API.
            if (requireAuth)
            {
                builder.AddHttpMessageHandler(sp =>
                {
                    var options = sp.GetRequiredService<IOptions<TOptions>>().Value;
                    return options.AuthType switch
                    {
                        DownstreamApiAuthType.Bearer => new BearerTokenHandler(sp, options.TokenAuthSection ?? "IdentityToken"),
                        DownstreamApiAuthType.ApiKey => new ApiKeyHandler(options.AuthHeaderName ?? "Authorization", options.ApiKey ?? string.Empty),
                        DownstreamApiAuthType.StaticBearer => new StaticBearerHandler(options.ApiKey ?? string.Empty),
                        _ => throw new InvalidOperationException($"Unsupported downstream auth type '{options.AuthType}' for downstream client '{name}'.")
                    };
                });
            }

            // Register keyed IAuthenticatedHttpClient wrapping the named HttpClient.
            services.AddKeyedScoped<IAuthenticatedHttpClient>(name, (sp, key) =>
            {
                var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient((string)key!);
                return new AuthenticatedHttpClient(httpClient);
            });

            // Register the service, injecting the keyed IAuthenticatedHttpClient.
            services.AddScoped<TService>(sp =>
            {
                var client = sp.GetRequiredKeyedService<IAuthenticatedHttpClient>(name);
                return ActivatorUtilities.CreateInstance<TService>(sp, client);
            });

            return services;
        }
    }
}
