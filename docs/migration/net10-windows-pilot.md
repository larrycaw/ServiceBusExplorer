# .NET 10 Windows desktop pilot

The opt-in pilot for [fork issue #19](https://github.com/larrycaw/ServiceBusExplorer/issues/19) is a manual, framework-dependent Windows x64 build. The existing solution, release workflows and rollback package use .NET Framework 4.7.2.

## Build on Windows x64

Use the .NET 10 SDK and the x64 .NET 10 Desktop Runtime. Run these commands from the repository root.

```powershell
dotnet build src/ServiceBusExplorer/ServiceBusExplorer.Pilot.csproj -c Release
Push-Location src/ServiceBusExplorer.Pilot.Tests
dotnet test --project ServiceBusExplorer.Pilot.Tests.csproj -c Release
Pop-Location
```

Start `src/ServiceBusExplorer/bin/Pilot/Release/net10.0-windows/win-x64/ServiceBusExplorer.exe`. The pilot app and its Common library use separate `bin/Pilot` and `obj/Pilot` directories. The production Framework app still builds to `src/ServiceBusExplorer/bin/Release/ServiceBusExplorer.exe`.

## Connect with Microsoft Entra

Choose **File → Connect with Microsoft Entra → System browser**. Enter the public Azure namespace name without its domain and, optionally, the tenant ID. Select a work or school account that can list queues and read messages.

To verify sign-in, open **Peek message** on a non-session queue, then peek again. Both reads should use the account selected at connection without another account picker. The pilot keeps the sign-in in memory for that connection. Queue discovery still supports Continuous Access Evaluation (CAE), so Entra can require further verification when policy or session state changes.

## Queue workflow

1. Choose **File → Connect** and enter a Service Bus namespace connection string with a SAS key name and key. The SAS policy needs **Manage** for queue discovery and validation and **Send** and **Listen** for messaging.
2. Select a queue with sessions disabled. Open **Peek message** from the queue menu to view the first available message without settling it.
3. Choose **Compose message** to open an empty editor bound to that queue. Enter the body and select **Send**.
4. Choose **Open queue listener** and select **Start**. The listener receives in PeekLock mode and explicitly completes each successfully processed delivery. Use a disposable test queue for this check since completed deliveries are removed.

The pilot checks the queue's session setting before each operation, but Azure Service Bus opens messaging links by queue name. The check and the operation are not atomic. If you plan to delete and recreate a queue under the same name, stop the listener and disconnect the pilot first. After the replacement is ready, reconnect and select the queue again.

Enter credentials in the connection dialog for each process. Theme selections under **View → Theme** also last for the process. Use the Framework executable for saved connections and the full explorer.

## Peek a topic subscription

1. Choose **File → Connect** and enter a namespace SAS connection string. Discovery and validation require **Manage**. Peek requires **Listen**.
2. Expand **Topics**, then expand a topic to list its non-session subscriptions. The pilot loads each list on demand. The dashboard still shows queues.
3. Right-click a subscription and choose **Peek message**, or double-click it. Check the topic and subscription in the viewer title. The viewer shows the first available message without locking or consuming it. If there are no messages, the pilot writes a log entry.

![The inventory subscription selected under the orders topic](../img/pilot-subscriptions.png)

![Read-only message from orders/Subscriptions/inventory](../img/pilot-subscription-peek.png)

To switch topics, select the subscription under the new topic, even if it has the same name. To switch namespaces, close open message and listener windows, reconnect and expand **Topics** again. The pilot checks the selected subscription before each Peek. As with queues, avoid deleting and recreating an entity under the same name during an operation.

## Listen on a disposable non-session subscription

Completion removes a message from its subscription. Use a disposable nonproduction subscription. The namespace SAS policy needs **Manage** to validate the subscription and **Listen** to receive and complete its deliveries.

Right-click the subscription, choose **Open subscription listener**, verify the topic/subscription in the title, and click **Start**. The listener holds up to two deliveries in PeekLock with automatic completion and lock renewal disabled. Identify the row by sequence number and message ID, using the horizontal scrollbar for long IDs. **Complete selected** applies only to that locked delivery. Review the reported outcome. If completion is unconfirmed, independently Peek before deciding whether to try again.

Closing stops new work and drains accepted completions within their lock deadlines. Lock expiry stops reception to avoid repeated redelivery. Close and reopen the listener to start a new run deliberately.

### Verify the subscription listener on Windows

1. Prepare disposable topics A and B with a non-session subscription named shared on each. Seed each with a distinguishable message. Independently Peek both and record the message IDs, bodies and sequence numbers. Keep other consumers off the fixtures.
2. Select B/shared, directly right-click A/shared, open its listener, check its title, and select B/shared again in the tree. Start the listener and verify A's row. Allow the lock to expire or close without completing. Independently Peek both and confirm both messages remain.
3. Reopen A/shared, start, select its recorded delivery, and click **Complete selected** once. Close. Independently Peek both subscriptions from the beginning and verify A's message is gone and B's original ID/body remains. Capture cursor-free evidence without credentials and remove the disposable fixtures.

## Inspect an Event Hub

1. Choose **File → Inspect Event Hub (SAS)**. This read-only check retrieves the hub description without consuming events.
2. In **Namespace SAS key connection string**, enter a public Azure Event Hubs namespace connection string with an `sb://<namespace>.servicebus.windows.net/` endpoint, `SharedAccessKeyName` and `SharedAccessKey`. The pilot rejects entity-scoped strings containing `EntityPath` and pre-issued SAS tokens (`SharedAccessSignature`).
3. In **Event Hub name**, enter one hub name, such as `orders`. Omit the namespace, URL and partition path. Select **OK** and check the log for the hub, partition count and status.

For the positive check, use a dedicated test namespace policy with **Manage**. This right also grants Send and Listen. Avoid the namespace root key and keep credentials out of logs and screenshots. See Microsoft's [Event Hubs SAS rights](https://learn.microsoft.com/en-us/azure/event-hubs/authorize-access-shared-access-signature) and [Get Event Hub request](https://learn.microsoft.com/en-us/rest/api/eventhub/get-event-hub).

### Pending live checks on Windows

- [ ] Inspect a known nonproduction hub and compare its name, partition count and status with Azure.
- [ ] Repeat with a validly formatted namespace key that lacks access. Confirm HTTP 401 or 403 with safe guidance and no credential or response details.

## Event Hub checkpoint compatibility

**Checkpoint selection.** The pilot and Framework offer a matching legacy short name only when that partition has no exact-host checkpoint or the legacy sequence number is strictly newer. A short name cannot identify the cloud. Choose **Yes** only if the displayed legacy checkpoint belongs to that namespace: the reader resumes and saves using that identity. **No** uses the exact-host checkpoint (or the earliest event if none exists); **Cancel** starts no reader and changes no checkpoint. An explicit Framework UTC starting time bypasses legacy selection. If a relevant saved checkpoint changes during confirmation, reading or final persistence, the stale advance is rejected. Restart the reader to select the current checkpoint; it is never silently switched or retried under a different identity.

**File → Read next Event Hub event from checkpoint** then opens a preview. **Keep checkpoint** is the default. Only choose **Advance checkpoint** to save a new restart position.

**Rollback compatibility.** New entries use the full namespace host. The released 6.5.0 Framework build understands exact-host and newer legacy checkpoints; earlier Framework builds that look up only the short name may miss full-host entries and replay events. Compatibility of the 6.5.0 release with this candidate still requires live verification. Before switching binaries, stop both readers, back up the checkpoint file and record the last processed position for each partition. Do not create short-name aliases across clouds. Resume only after verifying that the destination build reads the intended position.

- [ ] On Windows with a disposable hub, verify Yes, No, Cancel, Keep, Advance and restart, including a competing edit before and after staging. Check the Framework listener with file persistence enabled and disabled.
- [ ] Verify checkpoint continuity on a disposable hub when rolling back from the exact pilot candidate to the released 6.5.0 Framework binary and returning to the pilot. Pre-6.5.0 rollback remains outside this verified path.

## Publish one Event Grid event

Choose **File → Publish Event Grid event**. This action is independent of the current Service Bus connection. It supports [public Azure Event Grid namespace topics](https://learn.microsoft.com/en-us/rest/api/eventgrid/namespace/publish-cloud-event/publish-cloud-event?view=rest-eventgrid-namespace-2024-06-01) with local key authentication enabled.

1. Enter the topic access key in the masked field, the namespace HTTPS endpoint (for example, `https://example.westus-1.eventgrid.azure.net/`) and the topic name (`orders`). Use the bare Base64 topic key. Leave out credentials, ports, paths, queries and fragments from the endpoint. The pilot keeps the key in memory for this action.
2. Choose **OK** and check the destination in the editor. Enter a source URI reference such as `/pilot/orders`, a type such as `Pilot.OrderCreated` and a JSON object such as `{"run":"replace-with-a-unique-marker","items":[1,2]}`. Enter only the data object. The pilot supplies the CloudEvent envelope, timestamp and a fresh ID. The complete event must fit in 1 MiB.
3. Choose **Publish** once. Check the log for the event ID. Acceptance confirms the publisher request only. After cancellation during transmission, timeout or any unconfirmed result, check the subscription for that ID before deciding whether to publish again. The pilot sends no automatic retry. A new publish creates a new ID and could duplicate the business event.

### Pending live check on Windows

- [ ] Record the exact commit and start both Release executables in a disposable profile. In a dedicated nonproduction namespace, prepare a new topic and an unfiltered **Queue** (pull) subscription **before publishing**. Keep other consumers off the subscription. In the Framework app choose **File → Connect to Event Grid** with an identity allowed to browse the namespace and list topic keys. Expand the topic and confirm the subscription is present.
- [ ] In the pilot, cancel before publishing and verify no event arrives. Repeat with malformed JSON and check that the editor keeps the draft. Correct it with a unique marker, publish once and record the acceptance result and ID. Keep keys, headers and sensitive data out of evidence.
- [ ] In Framework, right-click that subscription, choose **Receive Events** and inspect the received JSON. Match the ID, source, type and complete data object, including the marker. Record receipt separately. If nothing matches within two minutes, record the missing receipt and investigate routing before any resend.
- [ ] Try a well-formed incorrect key and check for safe access guidance. Test cancel during a delayed send and reconcile any unconfirmed ID independently. Close the pilot, check Framework settings and remove only the disposable resources created for this check.

## Verify against Framework

From the repository root, build and run the release-default solution with matching version values.

```powershell
$env:FILE_VERSION = '1.2.3'
dotnet restore src/ServiceBusExplorer.slnx
dotnet build src/ServiceBusExplorer.slnx -c Release --no-restore -p:FileVersion=1.2.3 -p:InformationalVersion=1.2.3
dotnet test src/ServiceBusExplorer.slnx -c Release --no-build --no-restore --logger 'trx;LogFileName=net472.trx' --results-directory TestResults
```

For settings verification, seed a disposable Windows profile with a saved Framework namespace and a theme. Record the file paths and hashes, run the pilot, enter test credentials and change the theme, then close the pilot. Compare the file paths and hashes and reopen the saved settings with the checksum-verified Framework application.

For live Azure verification, use the same namespace and disposable queue in both apps. Confirm queue discovery excludes a session-enabled queue. Peek a uniquely identified delivery in the pilot and confirm it remains available in Framework. Send a fresh message from the pilot composer, check the body and ID, and verify that the pilot listener completes the delivery and a subsequent Peek no longer finds that ID. The pilot regression suite uses mocked SDK clients for these messaging operations.

## Verify subscription Peek against live Azure

Use a disposable topic in a nonproduction namespace with two non-session subscriptions. Seed distinct test messages with a separate client so that each subscription has a different message ID and body. Independently Peek each subscription and record its ID, sequence number and body. In the pilot, open each subscription in turn and compare the viewer title and message to those records. Use a fresh independent receiver for each subscription to Peek again from the beginning. Check that the same messages remain and that their delivery counts have not changed. Remove only the fixtures you created.
