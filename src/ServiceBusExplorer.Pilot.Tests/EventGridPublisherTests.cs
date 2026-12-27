using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ServiceBusExplorer.Helpers;
using Xunit;

namespace ServiceBusExplorer.Pilot.Tests;

public class EventGridPublisherTests
{
    internal const string Endpoint = "https://pilot.westus-1.eventgrid.azure.net";
    internal static readonly string Key = Convert.ToBase64String("synthetic topic key for tests 00"u8);
    internal const string Data = """{"private":[1,true,null,{"name":"café"}]}""";
    private const string Source = "/pilot/orders";
    private const string Type = "Order.Created";

    private static PilotEventGridPublisher Publisher()
    {
        Assert.True(PilotEventGridPublisher.TryCreate(Endpoint + "/", "orders", Key, out var publisher, out var error), error);
        return publisher;
    }

    [Fact]
    public void RejectsHttpForAnOtherwiseValidNamespaceBeforeCreatingAPublisher()
    {
        var secure = new Uri(Endpoint);
        Assert.True(PilotEventGridPublisher.TryCreate(secure.AbsoluteUri, "orders", Key, out _, out var error), error);

        var insecure = new UriBuilder(secure) { Scheme = Uri.UriSchemeHttp, Port = -1 }.Uri;
        Assert.True(insecure.IsDefaultPort);
        Assert.False(PilotEventGridPublisher.TryCreate(insecure.AbsoluteUri, "orders", Key, out var publisher, out error));
        Assert.Null(publisher);
        Assert.Contains("HTTPS", error);
        Assert.DoesNotContain(insecure.Host, error);
        Assert.DoesNotContain(Key, error);
    }

    [Theory]
    [InlineData("https://private@pilot.westus-1.eventgrid.azure.net")]
    [InlineData("https://pilot.westus-1.eventgrid.azure.net.invalid")]
    [InlineData("https://sub.pilot.westus-1.eventgrid.azure.net")]
    [InlineData(Endpoint + ":443")]
    [InlineData(Endpoint + "/private/..")]
    [InlineData(Endpoint + "/?private")]
    [InlineData(Endpoint + "#private")]
    [InlineData(Endpoint + "\n")]
    [InlineData(Endpoint, "orders%2Fprivate")]
    [InlineData(Endpoint, "../private")]
    [InlineData(Endpoint, "orders", " ")]
    [InlineData(Endpoint, "orders", "SharedAccessKey=private")]
    [InlineData(Endpoint, "orders", "private\r\nHeader: value")]
    public void RejectsUnsafeTargetsAndCredentialsWithoutEchoingInput(string endpoint, string topic = "orders", string key = null)
    {
        Assert.False(PilotEventGridPublisher.TryCreate(endpoint, topic, key ?? Key, out var publisher, out var error));
        Assert.Null(publisher);
        Assert.False(string.IsNullOrWhiteSpace(error));
        Assert.DoesNotContain("private", error);
        Assert.DoesNotContain(Key, error);
    }

    [Theory]
    [InlineData("", Type, Data)]
    [InlineData("bad source", Type, Data)]
    [InlineData(" https://example.org/ ", Type, Data)]
    [InlineData(Source, " ", Data)]
    [InlineData(Source, Type, """{"a":"\uD800"}""")]
    [InlineData(Source, Type, """{"private":1,}""")]
    [InlineData(Source, Type, """{"private":1,"private":2}""")]
    [InlineData(Source, Type, "[{}]")]
    [InlineData(Source, Type, "null")]
    [InlineData(Source, Type, "{}{}")]
    [InlineData(Source, Type, null)]
    public async Task InvalidCloudEventNeverReachesTransport(string source, string type, string data)
    {
        // The text fits in 1 MiB of characters but the UTF-8 event does not.
        data ??= "{\"private\":\"" + new string('é', 524288) + "\"}";
        var transport = new Transport();
        var result = await Publisher().PublishAsync(transport, source, type, data, TestContext.Current.CancellationToken);
        Assert.False(result.Attempted);
        Assert.True(transport.Disposed);
        Assert.Equal(0, transport.Count);
        Assert.False(string.IsNullOrWhiteSpace(result.Message));
        Assert.DoesNotContain("private", result.Message);
    }

    [Fact]
    public async Task EachExplicitPublishSendsOneStructuredCloudEventAndReportsItsFreshId()
    {
        var publisher = Publisher();
        string previousId = null;
        for (int i = 0; i < 2; i++)
        {
            var transport = new Transport();
            var result = await publisher.PublishAsync(transport, Source, Type, Data, TestContext.Current.CancellationToken);
            Assert.True(result.Attempted);
            Assert.True(transport.Disposed);
            Assert.Equal(1, transport.Count);
            Assert.Equal(HttpMethod.Post, transport.Method);
            Assert.Equal(Endpoint + "/topics/orders:publish?api-version=2024-06-01", transport.Url);
            Assert.Equal("SharedAccessKey " + Key, transport.Authorization);
            Assert.Equal("application/cloudevents+json", transport.MediaType);
            var body = transport.Event;
            Assert.Equal("1.0", body.GetProperty("specversion").GetString());
            Assert.Equal(Source, body.GetProperty("source").GetString());
            Assert.Equal(Type, body.GetProperty("type").GetString());
            Assert.True(JsonElement.DeepEquals(JsonSerializer.Deserialize<JsonElement>(Data), body.GetProperty("data")));
            var id = body.GetProperty("id").GetString();
            Assert.True(Guid.TryParse(id, out _));
            Assert.NotEqual(previousId, id);
            previousId = id;
            Assert.Contains(id, result.Message);
            Assert.Contains("accepted", result.Message, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("receipt", result.Message, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(Key, result.Message);
            Assert.DoesNotContain("private", result.Message);
        }
    }

    [Theory]
    [InlineData(307)]
    [InlineData(403)]
    [InlineData(429)]
    [InlineData(503)]
    public async Task NoRedirectOrRetryAndOnlySafeGuidanceOnFailure(int status)
    {
        var transport = new Transport((HttpStatusCode)status);
        var result = await Publisher().PublishAsync(transport, Source, Type, Data, TestContext.Current.CancellationToken);
        Assert.True(result.Attempted);
        Assert.Equal(1, transport.Count);
        Assert.Contains("HTTP " + status, result.Message);
        Assert.Contains(transport.Event.GetProperty("id").GetString(), result.Message);
        Assert.Contains("subscription", result.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Key, result.Message);
        Assert.DoesNotContain("private", result.Message);
    }

    [Fact]
    public async Task TransportExceptionDoesNotEchoDetailsOrReplayAnUnconfirmedEvent()
    {
        var transport = new Transport(failure: new HttpRequestException("private network details " + Key));
        var result = await Publisher().PublishAsync(transport, Source, Type, Data, TestContext.Current.CancellationToken);
        Assert.True(result.Attempted);
        Assert.Equal(1, transport.Count);
        Assert.Contains(transport.Event.GetProperty("id").GetString(), result.Message);
        Assert.Contains("unconfirmed", result.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("network", result.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Key, result.Message);
        Assert.DoesNotContain("private", result.Message);
    }

    [Fact]
    public async Task CancellationBeforeAndDuringSendDistinguishesUncertainOutcome()
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        var publisher = Publisher();
        var pending = new Transport(pause: true);
        var send = publisher.PublishAsync(pending, Source, Type, Data, stop.Token);
        await pending.Started.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        stop.Cancel();
        var outcome = await send.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        Assert.True(pending.Canceled);
        Assert.True(pending.Disposed);
        Assert.True(outcome.Attempted);
        Assert.Contains("canceled", outcome.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(pending.Event.GetProperty("id").GetString(), outcome.Message);
        Assert.Contains("subscription", outcome.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, pending.Count);

        var before = new Transport();
        Assert.False((await publisher.PublishAsync(before, Source, Type, Data, stop.Token)).Attempted);
        Assert.Equal(0, before.Count);
        Assert.True(before.Disposed);
    }

    [Fact]
    public async Task PublishTimeoutStopsThePendingRequestWithoutCancelingTheCallerOrRetrying()
    {
        var clock = new PublishClock();
        var caller = TestContext.Current.CancellationToken;
        var pending = new Transport(pause: true);
        var send = Publisher().PublishAsync(pending, Source, Type, Data, caller, clock);
        await pending.Started.Task.WaitAsync(TimeSpan.FromSeconds(5), caller);
        Assert.Equal(TimeSpan.FromSeconds(30), clock.DueTime);
        Assert.False(send.IsCompleted);
        clock.Fire();

        var outcome = await send.WaitAsync(TimeSpan.FromSeconds(5), caller);
        Assert.False(caller.IsCancellationRequested);
        Assert.True(pending.Canceled);
        Assert.Equal(1, pending.Count);
        Assert.True(outcome.Attempted);
        Assert.Contains("unconfirmed", outcome.Message);
        Assert.Contains("timed out", outcome.Message);
        Assert.Contains(pending.Event.GetProperty("id").GetString(), outcome.Message);
        Assert.Contains("Check the subscription", outcome.Message);
        Assert.DoesNotContain(Key, outcome.Message);
        Assert.DoesNotContain("private", outcome.Message);
    }

    private sealed class PublishClock : TimeProvider
    {
        internal TimeSpan DueTime { get; private set; }
        internal Action Fire { get; private set; }

        public override ITimer CreateTimer(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period)
        {
            DueTime = dueTime;
            Fire = () => callback(state);
            return base.CreateTimer(callback, state, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        }
    }

    internal sealed class Transport(HttpStatusCode status = HttpStatusCode.OK, bool pause = false,
        Exception failure = null) : HttpMessageHandler
    {
        internal readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal int Count;
        internal bool Canceled;
        internal HttpMethod Method;
        internal string Url, Authorization, MediaType;
        internal JsonElement Event;
        internal bool Disposed { get; private set; }

        protected override void Dispose(bool disposing)
        {
            if (disposing) Disposed = true;
            base.Dispose(disposing);
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Count++;
            Method = request.Method;
            Url = request.RequestUri.AbsoluteUri;
            Authorization = request.Headers.Authorization?.ToString();
            MediaType = request.Content.Headers.ContentType.MediaType;
            Event = JsonSerializer.Deserialize<JsonElement>(await request.Content.ReadAsStringAsync(cancellationToken));
            Started.TrySetResult();
            if (failure != null) throw failure;
            if (pause)
            {
                try { await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken); }
                finally { Canceled = cancellationToken.IsCancellationRequested; }
            }
            var response = new HttpResponseMessage(status)
            {
                ReasonPhrase = "private reason",
                Content = new StringContent(status == HttpStatusCode.OK ? "{}" : "private response " + Key)
            };
            if (status == HttpStatusCode.TemporaryRedirect)
                response.Headers.Location = new Uri("https://private.invalid/");
            return response;
        }
    }
}
