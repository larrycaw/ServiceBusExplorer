---
name: implement-dotnet10-migration
description: Plan, pilot, and validate the ServiceBusExplorer WinForms migration from .NET Framework 4.7.2 (net472) to .NET 10 LTS (net10.0-windows), including runtime dependencies, extension compatibility, and release cutover.
domain: project-conventions
confidence: medium
source: manual
---

## Scope

Use when the work changes the desktop runtime target or establishes parity for that change. Use the Azure SDK migration docs for standalone SDK upgrades. The pilot targets `net10.0-windows` per [upstream #961](https://github.com/paolosalvatori/ServiceBusExplorer/issues/961). The .NET 11 prototype in [upstream #944](https://github.com/paolosalvatori/ServiceBusExplorer/issues/944) is reference material only; rerun validation on the exact .NET 10 candidate. Keep `net472` as the default and rollback path until a working pilot is demonstrated and maintainers approve cutover. Standalone SDK removal remains tracked separately in upstream #727. For a planning request, return the proposed pilot and evidence gaps. For implementation, keep the Framework baseline runnable for comparison and rollback.

For the concrete build, shared-form, queue workflow, and rollback patterns demonstrated by the fork pilot, use the [net10-windows-migration skill](../../../.github/skills/net10-windows-migration/SKILL.md).

## 1. Reproduce the Framework baseline

- Record the base commit and Windows SDK/runtime versions. Read `src/ServiceBusExplorer.slnx`, `src/Directory.Packages.props`, the project files, and `.github/workflows/build-test.yml` at that commit. Recheck the graph on each base because Azure SDK migration stages differ across branches.
- When available, use Graphifyy to explore project dependencies and trace call paths across the repository. Use a graph for the selected revision and confirm migration-relevant findings in the project files and source.
- On Windows, reproduce the CI Release restore, build, and test steps from `src`. Use the same release version for `-p:InformationalVersion`, `-p:FileVersion`, and the `FILE_VERSION` test environment variable. Run tests with `--no-build --no-restore` after building. Record the discovered test count, pass/fail/skip counts, and existing failures. Use `TESTING.md` for historical context.
- Build the pilot in a separate worktree or isolate intermediate, build, and publish outputs by target and runtime identifier. The app project currently disables the target framework and runtime suffixes on its build output.

## 2. Prove runtime compatibility in a Windows pilot

- Start with the smallest runnable app slice that exercises the dependency in question. Inspect the WinForms app, `Common`, `NotificationHubs`, and the tests together because the current app and test projects reference Framework-targeted projects. Check existing `netstandard2.0` libraries and their resolved dependencies before changing their targets. Review Framework assembly references, binding redirects, and configuration loading using the actual call sites.
- Exercise the real FastColoredTextBox editor, chart control, property grid, and designer resources. Load and invoke a representative external inspector through the normal configuration path. Record whether existing binaries work, need rebuilding, or require a contract change. Exercise WCF Relay through its normal app entry point if the pilot changes its dependencies or runtime behavior.
- Round-trip affected settings, checkpoint files, or message files using disposable copies. Verify that the Framework build can still read them after rolling back.
- For affected messaging and sign-in paths, use `docs/sdk-migration-decisions.md` and `docs/service-bus-sdk-migration.md` for the expected behavior. Read related files under `docs/migration/` when present on the selected branch. Where applicable, verify SAS-only Event Hubs administration, session browsing without acquiring session locks, message replay, and brokered sign-in. Record whether each check ran offline, against an emulator, or against a live service. Mark credential-dependent checks pending when they cannot run.

## 3. Verify the package and hand off the evidence

- For a release candidate, verify the published ZIP on clean Windows under the proposed runtime deployment model. Check launch, runtime prerequisites, version metadata, and rollback to the Framework package. Check Chocolatey and WinGet when the artifact layout or runtime prerequisites change. The current packaging inputs are in `.github/workflows/publish.yml` and `.github/workflows/winget-submission.yml`.
- Report the baseline and candidate revisions, SDK, target framework and runtime identifier, commands and test results, and the status of each affected workflow. Flag regressions and pending checks before recommending cutover. Record any proposed changes to supported features, extension contracts, or persisted data for maintainer review.
