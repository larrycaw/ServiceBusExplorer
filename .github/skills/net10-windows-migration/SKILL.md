---
name: net10-windows-migration
description: Extend or validate the ServiceBusExplorer WinForms .NET 10 LTS (net10.0-windows) pilot while preserving the net472 release, shared designers, and rollback path.
---

# .NET 10 Windows migration

Use this skill when implementing or reviewing a Windows desktop migration slice. [Fork issue #19](https://github.com/larrycaw/ServiceBusExplorer/issues/19) tracks the pilot and records the acceptance gates; [paolosalvatori/ServiceBusExplorer#961](https://github.com/paolosalvatori/ServiceBusExplorer/issues/961) tracks upstream cutover. The [queue pilot PR](https://github.com/larrycaw/ServiceBusExplorer/pull/24) demonstrates the first slice. Read the [pilot runbook at the reviewed revision](https://github.com/larrycaw/ServiceBusExplorer/blob/73165673f39031f3c876986bf5eb1ecdaf311784/docs/migration/net10-windows-pilot.md) and check which pilot files are present on your branch before editing. For broader dependency, extension, and release planning, use the [migration planning skill](../../../.squad/skills/implement-dotnet10-migration/SKILL.md).

## Keep the pilot opt-in

- Build the smallest runnable slice as framework-dependent `net10.0-windows` on Windows x64 (`win-x64`). Leave `src/ServiceBusExplorer.slnx`, release workflows, and default packages on `net472` until maintainers approve cutover. Do not count the earlier .NET 11 prototype as validation for .NET 10.
- Follow the sibling `ServiceBusExplorer.Pilot.csproj` and `Common.Pilot.csproj` pattern. They import the existing project definitions; `src/Directory.Build.props` sets `IsDesktopPilot` early and gives them separate `obj/Pilot` and `bin/Pilot` roots. Exclude both `obj` and `bin` from input globs, and keep Framework assembly/version checks scoped to projects in the release solution instead of globbing for every `.csproj` under `src`.
- Use the app and Common `Pilot/Compile.props` allowlists for shared source and resources. Keep Framework-only references, binding redirects, `App.config`, and unsupported feature code out of the pilot; exclude pilot-only source from Framework. Use the modern `Azure.Messaging.ServiceBus` client for the queue slice and keep package versions in `src/Directory.Packages.props`.
- Share WinForms layouts, designer files, and resources. Put target-specific event wiring and workflow code in partials such as `MainForm.Pilot.cs`; avoid copying forms. Use typed resource values instead of binary-serialized editor colors and hide runtime-only properties from designer serialization. Exercise the real FastColoredTextBox editor and chart controls, including layout and scaling, rather than replacing them with test stubs.

## Preserve the queue pilot contract

- Accept namespace SAS key name/key only, not entity-scoped strings or SAS tokens. Keep credentials and theme selection in memory. Require **Manage** for queue discovery and validation, plus **Send** and **Listen** for messaging. Filter session queues out of discovery and revalidate the selected queue before opening a data link; fail closed when it is missing, session-enabled, or cannot be verified.
- Keep **Peek** read-only and non-destructive. **Compose message** starts empty and sends a fresh message to the queue bound when the window opened. The listener receives in **PeekLock** and explicitly completes successfully processed deliveries; never substitute `ReceiveAndDelete` for this slice.
- Preserve the [review regressions](https://github.com/larrycaw/ServiceBusExplorer/pull/24#pullrequestreview-6272018330): dashboard clicks must retarget actions even when the tree is filtered; switching namespaces must clear old rows before fetching new statistics; a filtered listener must reflect matching arrivals and Clear; composer formatting must not erase typed text (the pilot disables Autoindent); normal shutdown must not dispose the client during send validation or transmission, and must refuse new sends once shutdown starts.

## Verify the exact candidate

Run from the repository root on Windows x64 with the .NET 10 SDK and x64 .NET 10 Desktop Runtime. Use the same version for both Framework build properties and `FILE_VERSION`:

```powershell
$version = '1.2.3'
$env:FILE_VERSION = $version
dotnet restore src/ServiceBusExplorer.slnx
dotnet build src/ServiceBusExplorer.slnx -c Release --no-restore "-p:FileVersion=$version" "-p:InformationalVersion=$version"
dotnet test src/ServiceBusExplorer.slnx -c Release --no-build --no-restore
dotnet build src/ServiceBusExplorer/ServiceBusExplorer.Pilot.csproj -c Release
Push-Location src/ServiceBusExplorer.Pilot.Tests
dotnet test --project ServiceBusExplorer.Pilot.Tests.csproj -c Release
Pop-Location
```

1. **Build and test both lanes.** Verify that writing pilot output to `src/ServiceBusExplorer/bin/Pilot/Release/net10.0-windows/win-x64/ServiceBusExplorer.exe` leaves `src/ServiceBusExplorer/bin/Release/ServiceBusExplorer.exe` intact. Use mocked SDK clients and the desktop test harness in `PilotQueueTests.cs` for the queue and UI contracts. Record the commit, SDK/runtime, commands, test counts, and baseline failures. Cross-compilation does not prove Windows runtime behavior, and mocked tests do not prove live Azure behavior. The PR reported a Framework listener window ownership failure on its unchanged baseline; its review-fix commit reported cross-compilation, not a new Windows test run.
2. **Compare on a disposable live queue.** In both apps, use the same namespace and non-session test queue. Verify that pilot discovery hides session queues. Peek a uniquely identified message in the pilot and confirm that Framework still sees it. Send a fresh message, verify its ID and body, then confirm the pilot listener completes it and a later Peek cannot find that ID. Do not run the settling listener against a production queue.
3. **Prove designer and rollback behavior.** Save and reopen a shared form in Visual Studio, rebuild both targets, and check controls/resources in both themes at normal and high DPI. Capture a credential-free screenshot. In a disposable Windows profile, seed a saved Framework connection and theme, record paths and hashes, change connection/theme in the pilot, and confirm that the files are unchanged. Reopen the saved settings with the checksum-verified Framework ZIP. For slices that write exports or checkpoints, verify that Framework can reopen those files too.

The queue pilot is not a cutover candidate by itself. Track live Azure, designer round-trip, and independent review separately from build results. Before recommending cutover, use the acceptance gates recorded in the fork issue to verify the remaining sign-in, messaging, Event Hubs, Notification Hubs, Event Grid, Relay, and add-in requirements, plus supported Windows versions/architectures, package prerequisites, and clean install/rollback on one exact candidate. Keep any unrun or credential-gated checks explicitly pending.
