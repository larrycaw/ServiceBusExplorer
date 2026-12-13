using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ServiceBusExplorer.Helpers;
using Xunit;

namespace ServiceBusExplorer.Pilot.Tests;

public class EventHubAdminTests
{
    private const string Sas = "Endpoint=sb://sample-ns.servicebus.windows.net/;SharedAccessKeyName=owner;SharedAccessKey=test";

    [Theory]
    [InlineData("../outside")]
    [InlineData("a/b")]
    public void RejectsPathsAndScopedKeys(string path)
    {
        Assert.Throws<ArgumentException>(() => PilotEventHubAdministration.HubUri(Sas, path));
        Assert.Throws<ArgumentException>(() => PilotEventHubAdministration.HubUri(Sas + ";EntityPath=other", "hub"));
    }

    [Fact]
    public async Task ReadsOnlyTheNamedHubWithSas()
    {
        using var http = new HttpClient(new Fixture());
        Assert.Equal("sample-ns.servicebus.windows.net/orders: 2 partitions; status Active.",
            await PilotEventHubAdministration.InspectAsync(http, Sas, "orders", default));
    }

    private sealed class Fixture : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("https://sample-ns.servicebus.windows.net/orders?api-version=2014-01", request.RequestUri.AbsoluteUri);
            Assert.Equal("SharedAccessSignature", request.Headers.Authorization.Scheme);
            Assert.Contains("skn=owner", request.Headers.Authorization.Parameter);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(
                "<entry xmlns='http://www.w3.org/2005/Atom'><title>orders</title><content><EventHubDescription xmlns='http://schemas.microsoft.com/netservices/2010/10/servicebus/connect'><PartitionCount>2</PartitionCount><Status>Active</Status></EventHubDescription></content></entry>") });
        }
    }
}
