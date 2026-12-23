using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Benzinga.HttpClients;

internal sealed class BenzingaRoutingHandler(Uri endpoint, string apiKey) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Uri uri = request.RequestUri ?? throw new InvalidOperationException("Missing Benzinga URI.");
        string[] segments = uri.AbsolutePath.Split('/', 3);
        if (segments.Length != 3)
            throw new InvalidOperationException("Missing Benzinga API prefix.");

        var target = new UriBuilder(endpoint)
        {
            Path = endpoint.AbsolutePath.TrimEnd('/') + "/" + segments[2],
            Query = uri.Query
        };

        switch (segments[1])
        {
            case "webhook-api":
                request.Headers.Add("Key", apiKey);
                break;
            case "fundamentals-v5":
            case "newsquantified-api":
                request.Headers.Add("Authorization", apiKey);
                break;
            case "analyst-reports-raw-text-api":
            case "calendar-api":
            case "data-api-proxy":
            case "delivery-api":
            case "earnings-call-transcripts-api":
            case "logo-api":
            case "news-api":
            case "press-releases-api":
            case "ticker-trends-api":
                string query = uri.Query.TrimStart('?');
                target.Query = (query.Length == 0 ? "" : query + "&") + "token=" + Uri.EscapeDataString(apiKey);
                break;
            default:
                throw new InvalidOperationException($"Unknown Benzinga API prefix '{segments[1]}'.");
        }

        request.RequestUri = target.Uri;
        return base.SendAsync(request, cancellationToken);
    }
}
