# .NET 10 Windows desktop pilot

The first pilot for [fork issue #19](https://github.com/larrycaw/ServiceBusExplorer/issues/19) is a manual, framework-dependent Windows x64 build. The existing solution, release workflows and rollback package use .NET Framework 4.7.2.

## Build on Windows x64

Use the .NET 10 SDK and the x64 .NET 10 Desktop Runtime. Run these commands from the repository root.

```powershell
dotnet build src/ServiceBusExplorer/ServiceBusExplorer.Pilot.csproj -c Release
dotnet test src/ServiceBusExplorer.Pilot.Tests -c Release
```

Start `src/ServiceBusExplorer/bin/Pilot/Release/net10.0-windows/win-x64/ServiceBusExplorer.exe`. The pilot app and its Common library use separate `bin/Pilot` and `obj/Pilot` directories. The production Framework app still builds to `src/ServiceBusExplorer/bin/Release/ServiceBusExplorer.exe`.

## Queue workflow

1. Choose **File → Connect** and enter a Service Bus namespace connection string with a SAS key name and key. The SAS policy needs **Manage** for queue discovery and validation and **Send** and **Listen** for messaging.
2. Select a queue with sessions disabled. Open **Peek message** from the queue menu to view the first available message without settling it.
3. Choose **Compose message** to open an empty editor bound to that queue. Enter the body and select **Send**.
4. Choose **Open queue listener** and select **Start**. The listener receives in PeekLock mode and explicitly completes each successfully processed delivery. Use a disposable test queue for this check since completed deliveries are removed.

The pilot checks the queue's session setting before each operation, but Azure Service Bus opens messaging links by queue name. The check and the operation are not atomic. If you plan to delete and recreate a queue under the same name, stop the listener and disconnect the pilot first. After the replacement is ready, reconnect and select the queue again.

Enter credentials in the connection dialog for each process. Theme selections under **View → Theme** also last for the process. Use the Framework executable for saved connections and the full explorer.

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
