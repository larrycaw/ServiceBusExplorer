using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Identity;
using Azure.Identity.Broker;
using Azure.Messaging.ServiceBus;
using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Identity.Client;

namespace ServiceBusExplorer.Helpers
{
    internal static class DesktopEntraConnection
    {
        // These application-authored validation messages are safe to show before connection creation.
        internal sealed class InputException(string guidance) : ArgumentException(guidance) { }

        internal static string NamespaceHost(string name)
        {
            name = name?.Trim();
            if (name != null && (name.Contains('.') || name.Contains('/') || name.Contains('\\')))
                throw new InputException("Enter the public Azure namespace name without a domain or path.");
            if (string.IsNullOrEmpty(name) || Uri.CheckHostName(name) != UriHostNameType.Dns ||
                !System.Text.RegularExpressions.Regex.IsMatch(name, @"\A[a-zA-Z][a-zA-Z0-9-]{4,48}[a-zA-Z0-9]\z",
                    System.Text.RegularExpressions.RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)))
                throw new InputException("Use 6 to 50 letters, digits or hyphens. Start the namespace name with a letter and end with a letter or digit.");
            return name + ".servicebus.windows.net";
        }

        internal static InteractiveBrowserCredentialOptions CredentialOptions(string tenant, bool useBroker, IntPtr owner)
        {
            var tenantId = "organizations";
            if (!string.IsNullOrWhiteSpace(tenant))
            {
                if (!Guid.TryParse(tenant, out var parsed)) throw new InputException("Enter a tenant GUID or leave it blank.");
                tenantId = parsed.ToString("D");
            }
            if (useBroker && owner == IntPtr.Zero) throw new InputException("Windows broker sign-in requires an owner window.");
            InteractiveBrowserCredentialOptions options = useBroker
                ? new InteractiveBrowserCredentialBrokerOptions(owner) : new InteractiveBrowserCredentialOptions();
            options.TenantId = tenantId;
            return options;
        }

        internal static bool IsBrokerLoadFailure(Exception error)
        {
            for (var cause = error; cause != null; cause = cause.InnerException)
            {
                if (cause is DllNotFoundException or BadImageFormatException or EntryPointNotFoundException ||
                    cause is Microsoft.Identity.Client.MsalClientException { ErrorCode: "wam_runtime_init_failed" })
                    return true;
            }
            return false;
        }

        internal static bool IsBrokerUnavailable(Exception error)
        {
            if (error == null) return false;
            var unavailable = false;
            var pending = new Stack<Exception>();
            pending.Push(error);
            while (pending.Count > 0)
            {
                var cause = pending.Pop();
                if (cause is OperationCanceledException) return false;
                if (cause is AggregateException aggregate)
                {
                    foreach (var inner in aggregate.InnerExceptions) pending.Push(inner);
                }
                else if (cause.InnerException != null)
                {
                    pending.Push(cause.InnerException);
                }

                // Only report unavailability if no cause indicates a different MSAL failure.
                if (cause is not MsalException msal) continue;
                if (msal.ErrorCode is not (MsalError.CannotInvokeBroker or MsalError.PlatformNotSupported or MsalError.InvalidOwnerWindowType))
                    return false;
                unavailable = true;
            }
            return unavailable;
        }

        internal sealed class DiscoveryTimeoutException : TimeoutException
        {
            internal DiscoveryTimeoutException() : base("Microsoft Entra sign-in or queue discovery timed out. Connect again to retry.") { }
        }

        internal static async Task<IReadOnlyList<string>> DiscoverQueuesAsync(
            DesktopServiceBusConnection candidate, TimeSpan timeout, CancellationToken token)
        {
            using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
            deadline.CancelAfter(timeout);
            try { return await candidate.GetQueuesAsync(deadline.Token); }
            catch (OperationCanceledException) when (deadline.IsCancellationRequested && !token.IsCancellationRequested)
            {
                throw new DiscoveryTimeoutException();
            }
        }

        internal static TokenCredential CreateCredential(InteractiveBrowserCredentialOptions options) =>
            options is InteractiveBrowserCredentialBrokerOptions
                ? new InteractiveBrowserCredential(options)
                : new DesktopBrowserCredential(options);

        // Match ServiceBusHelper2 and Framework queue management across sign-in methods.
        internal static ServiceBusAdministrationClientOptions AdministrationOptions() =>
            new(ServiceBusAdministrationClientOptions.ServiceVersion.V2021_05);

        internal static DesktopServiceBusConnection Create(string host, InteractiveBrowserCredentialOptions options)
        {
            var credential = CreateCredential(options);
            return new DesktopServiceBusConnection(new ServiceBusClient(host, credential), new ServiceBusAdministrationClient(host, credential, AdministrationOptions()));
        }
    }
}
