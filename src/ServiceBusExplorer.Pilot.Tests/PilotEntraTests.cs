using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Identity.Client;
using Azure.Identity;
using Azure.Identity.Broker;
using ServiceBusExplorer.Helpers;
using Xunit;

namespace ServiceBusExplorer.Pilot.Tests;

public class PilotEntraTests
{
    [Fact]
    public void BrowserUsesOrganizationsWithoutAnOwner()
    {
        var options = DesktopEntraConnection.CredentialOptions("", false, IntPtr.Zero);
        Assert.IsType<InteractiveBrowserCredentialOptions>(options);
        Assert.Equal("organizations", options.TenantId);
        Assert.IsType<DesktopBrowserCredential>(DesktopEntraConnection.CreateCredential(options));
        Assert.Equal("sample-ns.servicebus.windows.net", DesktopEntraConnection.NamespaceHost("sample-ns"));
        foreach (var length in new[] { 6, 50 })
        {
            var name = new string('n', length - 1) + "9";
            Assert.Equal(name + ".servicebus.windows.net", DesktopEntraConnection.NamespaceHost(name));
        }
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("abcd1234-1234-1234-1234-123456789abc", false)]
    [InlineData("", true)]
    [InlineData("abcd1234-1234-1234-1234-123456789abc", true)]
    public async Task ProductionFactoryBuildsBothClientsWithTheSdkDefaults(string tenant, bool useBroker)
    {
        var defaults = new InteractiveBrowserCredentialOptions();
        // Construction only: the broker owner is synthetic and no token is requested.
        var options = DesktopEntraConnection.CredentialOptions(tenant, useBroker, useBroker ? new IntPtr(42) : IntPtr.Zero);
        Assert.Equal(useBroker, options is InteractiveBrowserCredentialBrokerOptions);
        Assert.Equal(tenant.Length == 0 ? "organizations" : tenant, options.TenantId);
        Assert.True(Guid.TryParse(options.ClientId, out var id));
        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal(defaults.ClientId, options.ClientId);
        Assert.Equal(defaults.AuthorityHost, options.AuthorityHost);
        Assert.Null(options.TokenCachePersistenceOptions);
        const string host = "sample-ns.servicebus.windows.net";
        await using var connection = DesktopEntraConnection.Create(host, options);
        Assert.Equal(host, connection.FullyQualifiedNamespace);
    }

    [Theory]
    [InlineData("sample-ns.servicebus.windows.net")]
    [InlineData("sample-ns/queue")]
    [InlineData(@"sample-ns\queue")]
    public void NamespaceHostExplainsHowToRemoveADomainOrPath(string value)
    {
        var error = Assert.Throws<DesktopEntraConnection.InputException>(() => DesktopEntraConnection.NamespaceHost(value));
        Assert.Equal("Enter the public Azure namespace name without a domain or path.", error.Message);
    }

    [Fact]
    public void NamespaceHostExplainsTheNameFormat()
    {
        foreach (var value in new[] { "short", new string('n', 51), "sample_ns", "1sample", "sample-" })
        {
            var error = Assert.Throws<DesktopEntraConnection.InputException>(() => DesktopEntraConnection.NamespaceHost(value));
            Assert.Equal("Use 6 to 50 letters, digits or hyphens. Start the namespace name with a letter and end with a letter or digit.", error.Message);
        }
    }

    [Fact]
    public void BrokerLoadFailureRecognizesWrappedNativeExceptions()
    {
        Assert.True(DesktopEntraConnection.IsBrokerLoadFailure(new TypeInitializationException("native", new BadImageFormatException())));
        Assert.True(DesktopEntraConnection.IsBrokerLoadFailure(new AuthenticationFailedException("auth", new EntryPointNotFoundException())));
        Assert.False(DesktopEntraConnection.IsBrokerLoadFailure(new AuthenticationFailedException("wam_runtime_init_failed")));
    }

    [Theory]
    [InlineData(MsalError.CannotInvokeBroker)]
    [InlineData(MsalError.PlatformNotSupported)]
    [InlineData(MsalError.InvalidOwnerWindowType)]
    public void BrokerUnavailableRequiresAnUnambiguousCode(string code)
    {
        var error = new MsalClientException(code, "private");
        Assert.True(DesktopEntraConnection.IsBrokerUnavailable(new AuthenticationFailedException("private", error)));
        Assert.False(DesktopEntraConnection.IsBrokerUnavailable(new OperationCanceledException("private", error)));
        Assert.False(DesktopEntraConnection.IsBrokerUnavailable(new MsalServiceException("access_denied", "private", error)));
        Assert.False(DesktopEntraConnection.IsBrokerUnavailable(new MsalClientException("other", code)));
    }

    [Theory]
    [InlineData("wrapper", true)]
    [InlineData("cancel", false)]
    [InlineData("denied", false)]
    public void BrokerUnavailableChecksAllAggregateCauses(string otherCause, bool expected)
    {
        var broker = new MsalClientException(MsalError.CannotInvokeBroker, "synthetic broker error");
        Exception other = otherCause switch
        {
            "cancel" => new OperationCanceledException(),
            "denied" => new MsalServiceException("access_denied", "synthetic sign-in denial"),
            _ => new InvalidOperationException("synthetic wrapper")
        };

        Assert.Equal(expected, DesktopEntraConnection.IsBrokerUnavailable(
            new AuthenticationFailedException("synthetic", new AggregateException(other, new AggregateException(broker)))));
        Assert.Equal(expected, DesktopEntraConnection.IsBrokerUnavailable(new AggregateException(broker, other)));
    }

    [Fact]
    public void BrokerUnavailableDoesNotMaskAnInnerMsalDenial()
    {
        var denied = new MsalServiceException("access_denied", "synthetic sign-in denial");
        var broker = new MsalClientException(MsalError.CannotInvokeBroker, "synthetic wrapper", denied);
        Assert.False(DesktopEntraConnection.IsBrokerUnavailable(broker));
    }

    [Fact]
    public async Task QueueDiscoveryUsesFrameworkApiAndSurfacesUnauthorizedAccess()
    {
        using var handler = new DeniedHandler();
        var options = DesktopEntraConnection.AdministrationOptions();
        options.Transport = new HttpClientTransport(handler);
        var client = new ServiceBusAdministrationClient("sample-ns.servicebus.windows.net",
            new OfflineCredential(), options);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(async () =>
        {
            await foreach (var _ in client.GetQueuesAsync(TestContext.Current.CancellationToken)) { }
        });
        Assert.Contains("api-version=2021-05", handler.Query);
    }

    private sealed class OfflineCredential : TokenCredential
    {
        public override AccessToken GetToken(TokenRequestContext context, CancellationToken cancellationToken) =>
            new("fixture", DateTimeOffset.UtcNow.AddHours(1));

        public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext context, CancellationToken cancellationToken) =>
            new(GetToken(context, cancellationToken));
    }

    private sealed class DeniedHandler : HttpMessageHandler
    {
        public string Query { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Query = request.RequestUri.Query;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent("<Error><Code>401</Code><Detail>private</Detail></Error>")
            });
        }
    }

    [Fact]
    public void BrokerRequiresAnOwnerAndPreservesTheTenant()
    {
        var tenant = Guid.NewGuid().ToString();
        Assert.Throws<DesktopEntraConnection.InputException>(() => DesktopEntraConnection.CredentialOptions(tenant, true, IntPtr.Zero));
        var options = DesktopEntraConnection.CredentialOptions(tenant, true, new IntPtr(42));
        Assert.IsType<InteractiveBrowserCredentialBrokerOptions>(options);
        Assert.Equal(tenant, options.TenantId);
        Assert.IsType<InteractiveBrowserCredential>(DesktopEntraConnection.CreateCredential(options));
    }
}
