using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Benzinga.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for Benzinga.
/// </summary>
public interface IBenzingaOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Benzinga client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
