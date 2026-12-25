using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Identity;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Identity.Client;
using Microsoft.Identity.Client.Extensibility;
using ServiceBusExplorer.Helpers;
using Xunit;

namespace ServiceBusExplorer.Pilot.Tests;

public sealed class DesktopBrowserCredentialTests
{
    private const string Tenant = "abcd1234-1234-1234-1234-123456789abc";
    private const string SelectedOrganization = "107acc12-2345-4567-89ab-9876543210fe";
    private const string Scope = "https://servicebus.azure.net/.default";
    private static readonly TokenRequestContext Discovery = new([Scope], isCaeEnabled: true);
    private static readonly TokenRequestContext Messaging = new([Scope]);

    [Fact]
    public async Task SynchronousTokenRequestFailsFastInsteadOfOpeningTheBrowser()
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        entra.WaitForLogin = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously).Task;
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);

        var request = Task.Run(() => Record.Exception(() => credential.GetToken(Discovery, cancellation.Token)));
        var completed = await Task.WhenAny(request, Task.Delay(TimeSpan.FromSeconds(1), TestContext.Current.CancellationToken));
        if (completed != request) cancellation.Cancel();
        var error = await request.WaitAsync(TimeSpan.FromSeconds(2), TestContext.Current.CancellationToken);

        Assert.Equal("Microsoft Entra sign-in requires asynchronous Service Bus operations.",
            Assert.IsType<AuthenticationFailedException>(error).Message);
        Assert.Empty(entra.BrowserRequests);
    }

    [Theory]
    [InlineData("", "organizations", SelectedOrganization)]
    [InlineData(Tenant, Tenant, Tenant)]
    [InlineData(SelectedOrganization, SelectedOrganization, SelectedOrganization)]
    [InlineData("ABCD1234123412341234123456789ABC", Tenant, Tenant)]
    public async Task FirstPeekSilentlyGetsASeparateTokenForTheSelectedAccount(
        string tenant, string expectedAuthorityTenant, string expectedIssuedTenant)
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(tenant);

        var discovery = await credential.GetTokenAsync(Discovery, TestContext.Current.CancellationToken);
        Assert.Equal(discovery.Token, (await credential.GetTokenAsync(Discovery, TestContext.Current.CancellationToken)).Token);
        var peek = await credential.GetTokenAsync(Messaging, TestContext.Current.CancellationToken);
        var next = await credential.GetTokenAsync(Messaging, TestContext.Current.CancellationToken);

        var login = Assert.Single(entra.BrowserRequests);
        var defaults = new InteractiveBrowserCredentialOptions();
        Assert.Equal(defaults.ClientId, login["client_id"]);
        Assert.Equal(defaults.AuthorityHost.GetLeftPart(UriPartial.Authority), entra.LoginAuthority);
        Assert.Equal("select_account", login["prompt"]);
        Assert.Equal(expectedAuthorityTenant, entra.LoginTenant);
        Assert.Equal(expectedIssuedTenant, entra.SignInTenant);
        Assert.Equal(new[] { expectedAuthorityTenant, expectedIssuedTenant }, entra.TokenTenants);
        AssertCae(login);
        Assert.Equal("token-1", discovery.Token);
        Assert.Equal("token-2", peek.Token);
        Assert.Equal(peek.Token, next.Token);
        Assert.Collection(entra.TokenRequests,
            first =>
            {
                Assert.Equal("authorization_code", first["grant_type"]);
                AssertCae(first);
            },
            second =>
            {
                Assert.Equal("refresh_token", second["grant_type"]);
                Assert.Null(second["claims"]);
            });
    }

    [Fact]
    public async Task DiscoveryAfterMessagingAdvertisesCaeOnRefreshAndReusesTheToken()
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        var messaging = await credential.GetTokenAsync(Messaging, TestContext.Current.CancellationToken);
        var discovery = await credential.GetTokenAsync(Discovery, TestContext.Current.CancellationToken);

        Assert.NotEqual(messaging.Token, discovery.Token);
        Assert.Equal(discovery.Token, (await credential.GetTokenAsync(Discovery, TestContext.Current.CancellationToken)).Token);
        Assert.Single(entra.BrowserRequests);
        Assert.Equal(2, entra.TokenRequests.Count);
        Assert.Equal("refresh_token", entra.TokenRequests.Last()["grant_type"]);
        AssertCae(entra.TokenRequests.Last());
    }

    [Fact]
    public async Task AdministrationRetriesAClaimsChallengeWithoutReplacingTheMessagingToken()
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        using var service = new QueueEndpoint();
        using var http = new HttpClient(service);
        var admin = new ServiceBusAdministrationClient("offline.invalid", credential,
            new ServiceBusAdministrationClientOptions { Transport = new HttpClientTransport(http) });
        await foreach (var _ in admin.GetQueuesAsync(TestContext.Current.CancellationToken)) { }
        var peek = await credential.GetTokenAsync(Messaging, TestContext.Current.CancellationToken);

        await foreach (var _ in admin.GetQueuesAsync(TestContext.Current.CancellationToken)) { }
        var again = await credential.GetTokenAsync(Messaging, TestContext.Current.CancellationToken);

        Assert.Single(entra.BrowserRequests);
        Assert.Equal(new[] { "token-1", "token-1", "token-3" }, service.Tokens);
        Assert.Equal(peek.Token, again.Token);
        var request = entra.TokenRequests.Last();
        AssertCae(request);
        Assert.Equal("c1", JsonNode.Parse(request["claims"])["access_token"]["acrs"]["values"][0].GetValue<string>());
    }

    [Fact]
    public async Task EntraCanRequireInteractionForTheSameAccountWithoutForcingAnotherAccountPicker()
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        await credential.GetTokenAsync(Discovery, TestContext.Current.CancellationToken);
        entra.RefreshError = "interaction_required";

        const string claims = """{"access_token":{"acrs":{"values":["c1"]}}}""";
        await credential.GetTokenAsync(new TokenRequestContext([Scope], claims: claims, isCaeEnabled: true), TestContext.Current.CancellationToken);

        Assert.Equal(2, entra.BrowserRequests.Count);
        var challenge = entra.BrowserRequests.Last();
        Assert.Null(challenge["prompt"]);
        Assert.Equal("user@example.invalid", challenge["login_hint"]);
        AssertCae(challenge);
        Assert.Equal("c1", JsonNode.Parse(challenge["claims"])["access_token"]["acrs"]["values"][0].GetValue<string>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ProviderClaimsReachOneInteractiveRetryForTheSameAccount(bool denyRetry)
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        await credential.GetTokenAsync(Messaging, TestContext.Current.CancellationToken);
        entra.RefreshError = "interaction_required";
        entra.RefreshClaims = """{"access_token":{"acrs":{"values":["c2"]},"xms_cc":{"values":["other"]}}}""";
        entra.DenyAuthorizationCode = denyRetry;

        var retry = credential.GetTokenAsync(Discovery, TestContext.Current.CancellationToken).AsTask();
        if (denyRetry)
            await Assert.ThrowsAsync<AuthenticationFailedException>(() => retry);
        else
            Assert.Equal("token-3", (await retry).Token);

        Assert.Equal(2, entra.BrowserRequests.Count);
        var login = entra.BrowserRequests.Last();
        Assert.Equal(Tenant, entra.LoginTenant);
        Assert.Equal("user@example.invalid", login["login_hint"]);
        Assert.Null(login["prompt"]);
        var access = JsonNode.Parse(login["claims"])["access_token"];
        Assert.Equal("c2", access["acrs"]["values"][0].GetValue<string>());
        Assert.Equal(new[] { "other", "CP1" }, access["xms_cc"]["values"].AsArray().Select(node => node.GetValue<string>()));
        Assert.Equal(new[] { "authorization_code", "refresh_token", "authorization_code" },
            entra.TokenRequests.Select(request => request["grant_type"]));
    }

    [Fact]
    public async Task NonCaeSignInPreservesValidChallengeWithoutAddingCapabilities()
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        const string claims = """{"access_token":{"acrs":{"values":["c1"]},"xms_cc":{"values":["other"]}}}""";
        var request = new TokenRequestContext([Scope], claims: claims, isCaeEnabled: false);

        await credential.GetTokenAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(claims, Assert.Single(entra.BrowserRequests)["claims"]);
        Assert.Equal(claims, Assert.Single(entra.TokenRequests)["claims"]);
    }

    [Theory]
    [InlineData(true, "[null]")]
    [InlineData(true, "[true]")]
    [InlineData(true, "[1]")]
    [InlineData(false, "[1]")]
    [InlineData(true, "[{}]")]
    [InlineData(true, "[\"CP1\",false]")]
    [InlineData(true, "null")]
    public async Task MalformedCapabilitiesFailBeforeOpeningTheBrowser(bool cae, string values)
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        var claims = "{\"access_token\":{\"xms_cc\":{\"values\":" + values + "}}}";
        var request = new TokenRequestContext([Scope], claims: claims, isCaeEnabled: cae);
        var error = await Assert.ThrowsAsync<AuthenticationFailedException>(() => credential.GetTokenAsync(request, TestContext.Current.CancellationToken).AsTask());
        Assert.Equal("Microsoft Entra returned an invalid claims challenge.", error.Message);
        Assert.Empty(entra.BrowserRequests);
        Assert.Empty(entra.TokenRequests);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MalformedProviderClaimsStopBeforeInteractiveRetry(bool cae)
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        await credential.GetTokenAsync(cae ? Messaging : Discovery, TestContext.Current.CancellationToken);
        entra.RefreshError = "interaction_required";
        entra.RefreshClaims = """{"access_token":{"xms_cc":{"values":["CP1",{"private":true}]}}}""";

        var error = await Assert.ThrowsAsync<AuthenticationFailedException>(() =>
            credential.GetTokenAsync(cae ? Discovery : Messaging, TestContext.Current.CancellationToken).AsTask());
        Assert.Equal("Microsoft Entra returned an invalid claims challenge.", error.Message);
        Assert.Single(entra.BrowserRequests);
        Assert.Equal(2, entra.TokenRequests.Count);
    }

    [Fact]
    public async Task DenialDoesNotOpenAnotherBrowserOrExposeTheIdentityProviderMessage()
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect("");
        await credential.GetTokenAsync(Discovery, TestContext.Current.CancellationToken);
        entra.RefreshError = "access_denied";

        var error = await Assert.ThrowsAsync<AuthenticationFailedException>(() => credential.GetTokenAsync(Messaging, TestContext.Current.CancellationToken).AsTask());

        Assert.Single(entra.BrowserRequests);
        Assert.DoesNotContain("private", error.ToString());
    }

    [Fact]
    public async Task ReauthenticationCannotSilentlyChangeAccounts()
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        await credential.GetTokenAsync(Discovery, TestContext.Current.CancellationToken);
        entra.RefreshError = "interaction_required";
        entra.User = Guid.NewGuid().ToString();

        var error = await Assert.ThrowsAsync<AuthenticationFailedException>(() => credential.GetTokenAsync(Messaging, TestContext.Current.CancellationToken).AsTask());

        Assert.Equal("Reconnect to change the signed-in account.", error.Message);
        Assert.Equal(2, entra.BrowserRequests.Count);
    }

    [Fact]
    public async Task InvalidChallengeFailsWithoutOpeningTheBrowser()
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        var invalid = new TokenRequestContext([Scope], claims: """{"access_token":"private"}""", isCaeEnabled: true);

        var error = await Assert.ThrowsAsync<AuthenticationFailedException>(() => credential.GetTokenAsync(invalid, TestContext.Current.CancellationToken).AsTask());

        Assert.DoesNotContain("private", error.ToString());
        Assert.Empty(entra.BrowserRequests);
        Assert.Empty(entra.TokenRequests);
    }

    [Fact]
    public async Task ConcurrentRequestsWaitForTheFirstSignInAndRespectCancellation()
    {
        using var entra = new OfflineEntra();
        var credential = entra.Connect(Tenant);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        entra.WaitForLogin = release.Task;
        var testCancellation = TestContext.Current.CancellationToken;
        var timeout = TimeSpan.FromSeconds(5);
        var connect = credential.GetTokenAsync(Discovery, testCancellation).AsTask();
        var peek = credential.GetTokenAsync(Messaging, testCancellation).AsTask();
        using var cancel = new CancellationTokenSource();
        try
        {
            var abandoned = credential.GetTokenAsync(Messaging, cancel.Token).AsTask();
            cancel.Cancel();
            // Keep the first sign-in blocked until the canceled waiter has exited.
            var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => abandoned.WaitAsync(timeout, testCancellation));
            Assert.True(abandoned.IsCanceled);
            Assert.Equal(cancel.Token, error.CancellationToken);
        }
        finally
        {
            release.TrySetResult();
        }

        await connect.WaitAsync(timeout, testCancellation);
        Assert.Equal("token-2", (await peek.WaitAsync(timeout, testCancellation)).Token);
        Assert.Single(entra.BrowserRequests);
        Assert.Equal(2, entra.TokenRequests.Count);
    }

    [Fact]
    public async Task ConnectionsHaveIndependentSignInsAndRejectTenantOverrides()
    {
        using var entra = new OfflineEntra();
        var first = entra.Connect(Tenant);
        var second = entra.Connect(Tenant);
        await first.GetTokenAsync(Discovery, TestContext.Current.CancellationToken);
        await second.GetTokenAsync(Discovery, TestContext.Current.CancellationToken);
        var otherTenant = new TokenRequestContext([Scope], tenantId: Guid.NewGuid().ToString());

        await Assert.ThrowsAsync<AuthenticationFailedException>(() => first.GetTokenAsync(otherTenant, TestContext.Current.CancellationToken).AsTask());

        Assert.Equal(2, entra.BrowserRequests.Count);
        Assert.All(entra.TokenRequests, request => Assert.Equal("authorization_code", request["grant_type"]));
    }

    private static void AssertCae(NameValueCollection request) =>
        Assert.Equal("CP1", JsonNode.Parse(request["claims"])["access_token"]["xms_cc"]["values"][0].GetValue<string>());

    private sealed class QueueEndpoint : HttpMessageHandler
    {
        internal readonly List<string> Tokens = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Tokens.Add(request.Headers.Authorization.Parameter);
            if (Tokens.Count == 2)
            {
                const string claims = """{"access_token":{"acrs":{"values":["c1"]}}}""";
                var challenge = Convert.ToBase64String(Encoding.UTF8.GetBytes(claims));
                var response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                response.Headers.WwwAuthenticate.ParseAdd($"Bearer error=\"insufficient_claims\", claims=\"{challenge}\"");
                return Task.FromResult(response);
            }
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""<feed xmlns="http://www.w3.org/2005/Atom"><title>Queues</title></feed>""",
                    Encoding.UTF8, "application/atom+xml")
            });
        }
    }

    // Exercise MSAL's real silent acquisition and in-memory token cache. Only the browser
    // redirect and identity provider are simulated. No user account or network is needed.
    private sealed class OfflineEntra : HttpMessageHandler, IMsalHttpClientFactory, ICustomWebUi
    {
        // MSAL throttles interaction-required responses across clients in the same process.
        internal string User = Guid.NewGuid().ToString();
        private readonly HttpClient client;
        internal readonly List<NameValueCollection> BrowserRequests = [];
        internal readonly List<NameValueCollection> TokenRequests = [];
        internal string LoginAuthority;
        internal string LoginTenant;
        internal string SignInTenant;
        internal readonly List<string> TokenTenants = [];
        internal string RefreshError;
        internal string RefreshClaims;
        internal bool DenyAuthorizationCode;
        internal Task WaitForLogin = Task.CompletedTask;

        public OfflineEntra() => client = new HttpClient(this, disposeHandler: false);

        internal DesktopBrowserCredential Connect(string tenant)
        {
            var options = DesktopEntraConnection.CredentialOptions(tenant, false, IntPtr.Zero);
            return new DesktopBrowserCredential(options, this, async (request, token) =>
            {
                var result = await request.WithCustomWebUi(this).ExecuteAsync(token);
                SignInTenant = result.TenantId;
                return result;
            });
        }

        public HttpClient GetHttpClient() => client;

        public async Task<Uri> AcquireAuthorizationCodeAsync(Uri authorizationUri, Uri redirectUri, CancellationToken cancellationToken)
        {
            var request = HttpUtility.ParseQueryString(authorizationUri.Query);
            LoginAuthority = authorizationUri.GetLeftPart(UriPartial.Authority);
            LoginTenant = authorizationUri.Segments[1].TrimEnd('/');
            BrowserRequests.Add(request);
            await WaitForLogin.WaitAsync(cancellationToken);
            return new Uri(redirectUri, "?code=offline&state=" + Uri.EscapeDataString(request["state"]));
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.EndsWith("/oauth2/v2.0/token", request.RequestUri.AbsolutePath);
            var form = HttpUtility.ParseQueryString(await request.Content.ReadAsStringAsync(cancellationToken));
            var authorityTenant = request.RequestUri.Segments[1].TrimEnd('/');
            TokenTenants.Add(authorityTenant);
            TokenRequests.Add(form);
            if (RefreshError != null && (form["grant_type"] == "refresh_token" || DenyAuthorizationCode))
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(JsonSerializer.Serialize(new { error = RefreshError, error_description = "private", claims = RefreshClaims }),
                        Encoding.UTF8, "application/json")
                };
            }
            // The organizations authority lets a user choose a directory. MSAL then
            // redeems the refresh token at the concrete tenant for this test account.
            var issuedTenant = authorityTenant == "organizations" ? SelectedOrganization : authorityTenant;
            var id = Encode(new { tid = issuedTenant, oid = User, preferred_username = "user@example.invalid" });
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(new
                {
                    token_type = "Bearer", expires_in = 3600, scope = Scope,
                    access_token = "token-" + TokenRequests.Count, refresh_token = "offline-" + User,
                    id_token = $"e30.{id}.offline", client_info = Encode(new { uid = User, utid = issuedTenant })
                }), Encoding.UTF8, "application/json")
            };
        }

        private static string Encode(object value) => System.Buffers.Text.Base64Url.EncodeToString(JsonSerializer.SerializeToUtf8Bytes(value));

        protected override void Dispose(bool disposing)
        {
            if (disposing) client.Dispose();
            base.Dispose(disposing);
        }
    }
}
