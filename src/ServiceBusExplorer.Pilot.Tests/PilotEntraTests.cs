using System;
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
    [InlineData("")]
    [InlineData("abcd1234-1234-1234-1234-123456789abc")]
    public async System.Threading.Tasks.Task BrowserFactoryBuildsBothClientsWithTheSdkDefaults(string tenant)
    {
        var defaults = new InteractiveBrowserCredentialOptions();
        var options = DesktopEntraConnection.CredentialOptions(tenant, false, IntPtr.Zero);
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
