using Soenneker.Benzinga.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Benzinga.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class BenzingaOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IBenzingaOpenApiHttpClient _httpclient;

    public BenzingaOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IBenzingaOpenApiHttpClient>(true);
    }

    [Test]
    public void Default()
    {

    }
}
