using System;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ServiceBusExplorer.Helpers;
using Xunit;

namespace ServiceBusExplorer.Pilot.Tests;

public class EventHubAdminTests
{
    private const string Endpoint = "sb://sample-ns.servicebus.windows.net";
    internal static readonly string TestKey = Convert.ToBase64String("event hubs synthetic test key 00"u8);
    private static readonly string Key = ";SharedAccessKeyName=owner;SharedAccessKey=" + TestKey;
    private static readonly string Sas = "Endpoint=" + Endpoint + "/" + Key;

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.FromUnixTimeSeconds(1699999700);
    }

    [Theory]
    [InlineData("orders", "fG%2Bnh66i7%2FrM0l93WREM3EfJk%2Fc%2FsQDkRus3vMXuKFY%3D")]
    [InlineData("OrdersEU", "9mPoo5l4rypYswirHKFXW%2BT1RnUCV2HZJ%2Fw4A%2BroThY%3D")]
    public async Task SignsTheEscapedHubWithKeyTextAndFiveMinuteExpiry(string hub, string signature)
    {
        var fixture = new Fixture(body: ActiveHub.Replace("orders", hub), expectedHub: hub, expectedSignature: signature);
        using var http = new HttpClient(fixture);
        Assert.Equal($"sample-ns.servicebus.windows.net/{hub}: 2 partitions; status Active.",
            await PilotEventHubAdministration.InspectAsync(http, Sas, hub, TestContext.Current.CancellationToken, new FixedClock()));
        Assert.Equal(1, fixture.RequestCount);
    }

    [Theory]
    [InlineData("../outside")]
    [InlineData("a/b")]
    [InlineData("../private-hub")]
    public async Task RejectsHubPathsBeforeSending(string path)
    {
        Assert.Throws<ArgumentException>(() => PilotEventHubAdministration.HubUri(Sas, path));
        await AssertInvalidInputAsync(Sas, path);
    }

    [Theory]
    [InlineData("", "orders")]
    [InlineData("", "other")]
    [InlineData(":5671", "orders")]
    public async Task RejectsEntityScopedKeysForValidHubBeforeSending(string port, string entity)
    {
        var scoped = "Endpoint=" + Endpoint + port + "/" + Key + ";EntityPath=" + entity;
        Assert.Throws<ArgumentException>(() => PilotEventHubAdministration.HubUri(scoped, "orders"));
        await AssertInvalidInputAsync(scoped, "orders");
    }

    [Theory]
    [InlineData("")]
    [InlineData(":5671")]
    public async Task ReadsOnlyTheNamedHubWithSas(string port)
    {
        var fixture = new Fixture();
        using var http = new HttpClient(fixture);
        var connection = "Endpoint=" + Endpoint + port + "/" + Key;
        Assert.Equal("sample-ns.servicebus.windows.net/orders: 2 partitions; status Active.",
            await PilotEventHubAdministration.InspectAsync(http, connection, "orders", TestContext.Current.CancellationToken));
        Assert.Equal(1, fixture.RequestCount);
    }

    [Theory]
    [InlineData(Endpoint + ":5670/")]
    [InlineData(Endpoint + ":5672/")]
    [InlineData(Endpoint + ":443/")]
    [InlineData(Endpoint + ":15671/")]
    [InlineData(Endpoint + ".invalid:5671/")]
    [InlineData("sb://localhost:5671/")]
    [InlineData("sb://user@sample-ns.servicebus.windows.net:5671/")]
    [InlineData("https://sample-ns.servicebus.windows.net:5671/")]
    [InlineData(Endpoint + ":5671/other")]
    [InlineData(Endpoint + ":5671/?query")]
    [InlineData(Endpoint + ":5671/#fragment")]
    public Task RejectsUnsupportedEndpointsBeforeSending(string endpoint) =>
        AssertInvalidInputAsync("Endpoint=" + endpoint + Key, "orders");

    [Fact]
    public Task InvalidInputReturnsSafeGuidanceBeforeSending() =>
        AssertInvalidInputAsync("private malformed input", "orders");

    private static async Task AssertInvalidInputAsync(string connection, string hub)
    {
        var fixture = new Fixture();
        using var http = new HttpClient(fixture);
        Assert.Equal("Invalid Event Hub input. Enter a public namespace SAS key connection string and a single Event Hub name.",
            await PilotEventHubAdministration.InspectAsync(http, connection, hub, TestContext.Current.CancellationToken));
        Assert.Equal(0, fixture.RequestCount);
    }

    [Theory]
    [InlineData(401, "Access denied. Check the SAS policy and its permissions for this hub.")]
    [InlineData(403, "Access denied. Check the SAS policy and its permissions for this hub.")]
    [InlineData(404, "Event Hub not found. Check the namespace and hub name.")]
    [InlineData(503, "The Event Hub service could not complete the inspection.")]
    public async Task InspectionReportsOnlyStatusAndSafeGuidance(int status, string guidance)
    {
        using var http = new HttpClient(new Fixture((HttpStatusCode)status));
        Assert.Equal($"HTTP {status}. {guidance}", await PilotEventHubAdministration.InspectAsync(http, Sas, "orders", TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(true, "Event Hub inspection timed out. Check your connection and try again.")]
    [InlineData(false, "Could not reach the Event Hub. Check the namespace, network and proxy settings before trying again.")]
    public async Task TransportFailureReturnsFixedGuidanceWithoutRetry(bool timeout, string expected)
    {
        Exception failure = timeout
            ? new TaskCanceledException("private timeout", new TimeoutException(Sas))
            : new HttpRequestException("private network error " + Sas);
        var fixture = new Fixture(failure: failure);
        using var http = new HttpClient(fixture);
        Assert.Equal(expected, await PilotEventHubAdministration.InspectAsync(http, Sas, "orders", TestContext.Current.CancellationToken));
        Assert.Equal(1, fixture.RequestCount);
    }

    [Fact]
    public async Task InspectionPreservesCallerCancellation()
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var fixture = new Fixture(failure: new TaskCanceledException("private cancellation"));
        using var http = new HttpClient(fixture);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            PilotEventHubAdministration.InspectAsync(http, Sas, "orders", TestContext.Current.CancellationToken));
        stop.Cancel();
        var cancelled = await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            PilotEventHubAdministration.InspectAsync(http, Sas, "orders", stop.Token));
        Assert.Equal(stop.Token, cancelled.CancellationToken);
        Assert.Equal(1, fixture.RequestCount);
    }

    private const string Entry = "<entry xmlns='http://www.w3.org/2005/Atom'><title>orders</title><content>";
    private const string Description = "<EventHubDescription xmlns='http://schemas.microsoft.com/netservices/2010/10/servicebus/connect'>";
    private const string Partitions = "<PartitionCount>2</PartitionCount>";
    private const string End = "</EventHubDescription></content></entry>";

    [Fact]
    public async Task NonXmlSuccessReturnsFixedGuidance()
    {
        using var http = new HttpClient(new Fixture(body: "private response " + Sas));
        Assert.Equal("The Event Hub response was not valid XML. Check the namespace endpoint.",
            await PilotEventHubAdministration.InspectAsync(http, Sas, "orders", TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(Entry + "</content></entry>")]
    [InlineData(Entry + Description + End)]
    [InlineData(Entry + Description + "<PartitionCount>private</PartitionCount>" + End)]
    [InlineData(Entry + Description + "<PartitionCount>0</PartitionCount>" + End)]
    [InlineData(Entry + Description + "<PartitionCount>-1</PartitionCount>" + End)]
    [InlineData("<entry xmlns='http://www.w3.org/2005/Atom'><title>other</title><content>" + Description + Partitions + End)]
    public async Task InvalidDescriptionOrDifferentHubReturnsFixedGuidance(string body)
    {
        using var http = new HttpClient(new Fixture(body: body));
        Assert.Equal("The response did not contain a valid description for the requested Event Hub. Check the namespace and hub name.",
            await PilotEventHubAdministration.InspectAsync(http, Sas, "orders", TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("")]
    [InlineData("<Status> </Status>")]
    [InlineData("<Status>private status</Status>")]
    public async Task MissingOrUnexpectedStatusIsUnavailable(string status)
    {
        using var http = new HttpClient(new Fixture(body: Entry + Description + Partitions + status + End));
        Assert.Equal("sample-ns.servicebus.windows.net/orders: 2 partitions; status unavailable.",
            await PilotEventHubAdministration.InspectAsync(http, Sas, "orders", TestContext.Current.CancellationToken));
    }

    private const string ActiveHub = Entry + Description + Partitions + "<Status>Active</Status>" + End;

    internal sealed class Fixture(HttpStatusCode status = HttpStatusCode.OK, string body = ActiveHub,
        string expectedHub = "orders", string expectedSignature = null, Exception failure = null) : HttpMessageHandler
    {
        internal int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal(443, request.RequestUri.Port);
            Assert.Equal($"https://sample-ns.servicebus.windows.net/{expectedHub}?api-version=2014-01", request.RequestUri.AbsoluteUri);
            Assert.Equal("SharedAccessSignature", request.Headers.Authorization.Scheme);
            var resource = "https%3A%2F%2Fsample-ns.servicebus.windows.net%2F" + expectedHub;
            var fields = request.Headers.Authorization.Parameter.Split('&');
            Assert.Equal(4, fields.Length);
            Assert.Equal("sr=" + resource, fields[0]);
            Assert.Matches(@"^se=[0-9]+$", fields[2]);
            Assert.Equal("skn=owner", fields[3]);
            if (expectedSignature != null)
            {
                // Independent test vector verified against Azure.Messaging.EventHubs 5.12.2.
                Assert.Equal("se=1700000000", fields[2]);
                Assert.Equal("sig=" + expectedSignature, fields[1]);
            }
            else
            {
                // The menu uses the real clock. Check the signature against the transmitted expiry.
                var bytes = Encoding.UTF8.GetBytes(resource + "\n" + fields[2][3..]);
                var digest = HMACSHA256.HashData(Encoding.UTF8.GetBytes(TestKey), bytes);
                Assert.Equal("sig=" + WebUtility.UrlEncode(Convert.ToBase64String(digest)), fields[1]);
            }
            if (failure != null) return Task.FromException<HttpResponseMessage>(failure);
            return Task.FromResult(new HttpResponseMessage(status)
            {
                ReasonPhrase = "private reason",
                Content = new StringContent(status == HttpStatusCode.OK ? body : Sas)
            });
        }
    }
}
