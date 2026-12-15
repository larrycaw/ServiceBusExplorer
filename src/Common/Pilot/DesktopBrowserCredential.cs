using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Identity;
using Microsoft.Identity.Client;
using Microsoft.Identity.Client.Extensibility;

namespace ServiceBusExplorer.Helpers
{
    /// <summary>One in-memory MSAL session per system-browser connection.</summary>
    internal sealed class DesktopBrowserCredential : TokenCredential
    {
        private readonly IPublicClientApplication client;
        private readonly string tenantId;
        private readonly Func<AcquireTokenInteractiveParameterBuilder, CancellationToken, Task<AuthenticationResult>> signIn;
        private readonly SemaphoreSlim gate = new(1, 1);
        private IAccount account;

        internal DesktopBrowserCredential(InteractiveBrowserCredentialOptions options,
            IMsalHttpClientFactory http = null,
            Func<AcquireTokenInteractiveParameterBuilder, CancellationToken, Task<AuthenticationResult>> signIn = null)
        {
            tenantId = options.TenantId;
            var builder = PublicClientApplicationBuilder.Create(options.ClientId)
                .WithAuthority(options.AuthorityHost.AbsoluteUri, tenantId)
                .WithRedirectUri(options.RedirectUri?.AbsoluteUri ?? "http://localhost");
            if (http != null) builder.WithHttpClientFactory(http);
            client = builder.Build();
            this.signIn = signIn ?? ((request, token) => request.ExecuteAsync(token));
        }

        public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            // The pilot uses async SDK operations; a system-browser sign-in cannot safely block the UI thread.
            throw new AuthenticationFailedException("Microsoft Entra sign-in requires asynchronous Service Bus operations.");
        }

        public override async ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(requestContext.TenantId) &&
                !string.Equals(requestContext.TenantId, tenantId, StringComparison.OrdinalIgnoreCase))
                throw new AuthenticationFailedException("The requested tenant differs from the connected tenant.");
            if (requestContext.IsProofOfPossessionEnabled)
                throw new AuthenticationFailedException("The Service Bus pilot supports bearer tokens only.");

            await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var result = await AcquireAsync(requestContext, cancellationToken).ConfigureAwait(false);
                if (result.Account?.HomeAccountId == null ||
                    (account != null && !account.HomeAccountId.Equals(result.Account.HomeAccountId)))
                    throw new AuthenticationFailedException("Reconnect to change the signed-in account.");
                account = result.Account;
                return new AccessToken(result.AccessToken, result.ExpiresOn, result.AuthenticationResultMetadata.RefreshOn);
            }
            catch (MsalException)
            {
                // The message viewer logs exception messages, which can include account details.
                cancellationToken.ThrowIfCancellationRequested();
                throw new AuthenticationFailedException("Microsoft Entra sign-in failed. Reconnect to try again.");
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                // Azure.Core treats cancellation without a cancelled request as a retryable timeout.
                throw new AuthenticationFailedException("Microsoft Entra sign-in was cancelled.");
            }
            finally
            {
                gate.Release();
            }
        }

        private async Task<AuthenticationResult> AcquireAsync(TokenRequestContext context, CancellationToken token)
        {
            // The REST client supports CAE and AMQP does not. Partition access tokens only,
            // leaving MSAL free to redeem the same account's refresh token for either mode.
            var partition = context.IsCaeEnabled ? "cae" : "standard";
            var claims = RequestClaims(context.IsCaeEnabled, context.Claims);
            if (account != null)
            {
                try
                {
                    var silent = client.AcquireTokenSilent(context.Scopes, account)
                        .WithCachePartitionKey("mode", partition);
                    // WithClaims bypasses the access-token cache. Only a service challenge
                    // requires that. Advertise CP1 on ordinary refreshes after the cache lookup.
                    if (!string.IsNullOrEmpty(context.Claims))
                    {
                        silent.WithClaims(claims);
                    }
                    else if (context.IsCaeEnabled)
                    {
                        silent.OnBeforeTokenRequest(data =>
                        {
                            data.BodyParameters["claims"] = claims;
                            return Task.CompletedTask;
                        });
                    }
                    return await silent.ExecuteAsync(token).ConfigureAwait(false);
                }
                catch (MsalUiRequiredException ex)
                {
                    if (!string.IsNullOrEmpty(ex.Claims)) claims = RequestClaims(context.IsCaeEnabled, ex.Claims);
                }
            }

            token.ThrowIfCancellationRequested();
            var request = client.AcquireTokenInteractive(context.Scopes)
                .WithUseEmbeddedWebView(false)
                .WithCachePartitionKey("mode", partition)
                .WithClaims(claims);
            if (account == null) request.WithPrompt(Prompt.SelectAccount);
            // NoPrompt omits the prompt parameter on this interactive browser request.
            // Entra can still require user interaction for the connected account.
            else request.WithAccount(account).WithPrompt(Prompt.NoPrompt);
            return await signIn(request, token).ConfigureAwait(false);
        }

        // WithClientCapabilities applies to the entire MSAL application. Advertise CP1 only
        // on CAE requests, including when Azure.Core forwards a claims challenge.
        private static string RequestClaims(bool cae, string claims)
        {
            if (string.IsNullOrEmpty(claims))
                return cae ? """{"access_token":{"xms_cc":{"values":["CP1"]}}}""" : claims;
            try
            {
                var root = JsonNode.Parse(claims) as JsonObject ?? throw new JsonException();
                var values = GetValidatedCapabilities(root);
                if (!cae) return claims;
                if (!values.Any(value => string.Equals(value.GetValue<string>(), "CP1", StringComparison.OrdinalIgnoreCase)))
                    values.Add("CP1");
                return root.ToJsonString();
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or ArgumentException)
            {
                throw new AuthenticationFailedException("Microsoft Entra returned an invalid claims challenge.");
            }
        }

        private static JsonArray GetValidatedCapabilities(JsonObject root)
        {
            var access = GetOrAdd(root, "access_token", new JsonObject()).AsObject();
            var capabilities = GetOrAdd(access, "xms_cc", new JsonObject()).AsObject();
            var values = GetOrAdd(capabilities, "values", new JsonArray()).AsArray();
            if (values.Any(value => value?.GetValueKind() != JsonValueKind.String))
                throw new JsonException();
            return values;

            static JsonNode GetOrAdd(JsonObject parent, string name, JsonNode fallback)
            {
                if (parent.TryGetPropertyValue(name, out var value)) return value ?? throw new JsonException();
                return parent[name] = fallback;
            }
        }
    }
}
