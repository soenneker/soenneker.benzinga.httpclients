using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Dtos.HttpClientOptions;
using Soenneker.Extensions.Configuration;
using Soenneker.Benzinga.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Abstract;

namespace Soenneker.Benzinga.HttpClients;

public sealed class BenzingaOpenApiHttpClient : IBenzingaOpenApiHttpClient
{
    private readonly IHttpClientCache _httpClientCache;
    private readonly IConfiguration _config;

    private const string _prodBaseUrl = "https://api.benzinga.com";

    public BenzingaOpenApiHttpClient(IHttpClientCache httpClientCache, IConfiguration config)
    {
        _httpClientCache = httpClientCache;
        _config = config;
    }

    public ValueTask<HttpClient> Get(CancellationToken cancellationToken = default)
    {
        return _httpClientCache.Get(nameof(BenzingaOpenApiHttpClient), (config: _config, baseUrl: _config["Benzinga:ClientBaseUrl"] ?? _prodBaseUrl), static state =>
        {
            var endpoint = new Uri(state.baseUrl);
            return new HttpClientOptions
            {
                BaseAddress = endpoint,
                DelegatingHandlerFactories = [() => new BenzingaRoutingHandler(endpoint, state.config.GetStringStrict("Benzinga:ApiKey"))]
            };
        }, cancellationToken);
    }

    public void Dispose()
    {
        _httpClientCache.RemoveSync(nameof(BenzingaOpenApiHttpClient));
    }

    public ValueTask DisposeAsync()
    {
        return _httpClientCache.Remove(nameof(BenzingaOpenApiHttpClient));
    }
}
