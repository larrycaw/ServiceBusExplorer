# ServiceBusExplorer work routing

Squad assigns one accountable owner to each deliverable. The secondary member contributes evidence or consults on the boundary. Lead resolves ambiguous ownership. Direct requests and `squad:<member>` issue labels route to the named member. Lead handles `squad` triage.

## Routing Table

| Work Type | Route To | Examples |
|-----------|----------|----------|
| Independent change review | Independent Reviewer | independent review, reviewer, re-review, verdict, reviewer lockout, independent assessment |
| Architecture | Lead | architecture, roadmap, cutover decision, migration sequencing, supported feature set, architectural proposal |
| Runtime compatibility | .NET Engineer | target framework, shared library, runtime, .NET 10, net10.0-windows, retarget, plugin contract, plug-in contract, persisted settings, assembly binding |
| Azure messaging | Azure Engineer | Service Bus, session lock, session locks, Event Hubs, EventGridPublisherClient, Notification Hubs, Azure Relay, dead-letter, settlement, checkpoint |
| WinForms | WinForms Engineer | designer, WinForms, RESX, DPI, accessibility, keyboard navigation, high contrast, property grid |
| Identity security | Security | Entra, WAM, SAS scope, credential lifecycle, authorization, redaction, dependency trust, secrets |
| Test verification | Tester | unit tests, regression test, flaky test, test matrix, baseline comparison, parity fixtures, emulator tests |
| Release engineering | DevOps Engineer | CI pipeline, CI packaging, packaging, rollback rehearsal, rollback, reproducible build, release artifact, installer, WinGet, Chocolatey, NuGet |
| Ownership triage | Lead | triage, unassigned issue, assign ownership, route ticket |

The named member owns the work. For architecture and messaging, consult .NET Engineer on runtime contracts. For runtime changes, consult WinForms Engineer on desktop impact. Tester contributes verification for desktop and release work. Azure Engineer advises Security on service behavior. Use the review gates below for independent assessment.

Free-text routing uses keywords. The coordinator checks the requested deliverable against the charter when a request spans roles. Unmatched chat requests return to the coordinator. Ralph sends unmatched or tied issues to Lead.

## Dispatch and reasoning

Use the balanced model profile and the specialist charter's effort. Pass a supported effort on dispatch when the host exposes it. Routine triage uses a low-effort override even when Lead owns it. Scribe and Ralph use low effort. Tester and DevOps Engineer use medium by default and high for the cases in their charters. Record the effective choice or a host limitation when it matters to cost or review quality. A read-only status question usually needs only the coordinator.

## Parallel work

Independent discovery may share a read-only checkout. Before concurrent edits the coordinator assigns each writer an exclusive Git worktree and branch, a base SHA, owned paths or contracts, and test evidence to return. Example from the configured checkout, substituting the task's reviewed base and a unique task name:

```text
git worktree list --porcelain
git worktree add -b squad/<task> ../sbe-<task> <base-sha>
git -C ../sbe-<task> status --short --branch
git -C ../sbe-<task> rev-parse HEAD
```

Dispatch with separate TEAM_ROOT and WORKTREE_PATH. Resolve Squad state in the configured checkout, confirm the bridge's team directory, and use the assigned worktree for product changes. The coordinator serializes work on a shared contract, dependency graph, routing or casting registry. Workers return the branch, revision, changed paths and verification results. Integration and review use those revisions. Clean up only an owned worktree after verifying its path, clean status and retained commits. Work needing the same mutable external profile, emulator or namespace gets its own fixture or runs serially.

## Review gates

Apply the team review policy in [.squad/governance.md](governance.md) to these gates.
- **Design.** Lead owns proposals that change supported behavior, public extension contracts or runtime support. Independent Reviewer verifies the design, compatibility evidence and rollback plan before implementation.
- **Changes.** Route code, tests, build/release logic and material Squad configuration to Independent Reviewer before calling the change ready. Give the reviewer the base, candidate revision or identified working diff, requirements, applicable decisions and test results. Authors and revisers may supply evidence. The reviewer stays read-only.
- **High risk.** Add a focused Security review for credential scope, untrusted payloads or release integrity when Security is independent of authorship. If Security authored the change, the independent gate covers that scope and calls for evidence. Maintainers decide public compatibility removals, release promotion and risk acceptance.
- **Verdict.** APPROVE requires all stated requirements to pass. REJECT identifies the concrete gap. Apply Squad's reviewer lockout, assign a different qualified reviser and return the new revision for independent re-review. Record the subject and verdict using the supported lockout/decision mechanism as applicable. The coordinator escalates when an independent qualified reviewer or reviser is unavailable.
- **Durable knowledge.** Use the verified `squad_state` backend. Scribe merges accepted inbox decisions, verifies the canonical entry and removes only processed inbox items. Historical observations belong with their date and revision. Ralph handles monitoring on request. Rai and Fact Checker are optional support roles. Product guidance lives in the ServiceBusExplorer migration skill.
