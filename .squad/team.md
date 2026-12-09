# Squad Team

> ServiceBusExplorer

## Coordinator

| Name | Role | Notes |
|------|------|-------|
| Squad | Coordinator | Routes work, enforces handoffs and reviewer gates. |

## Members

| Name | Role | Charter | Status |
|------|------|---------|--------|
| Lead | Lead / Architect | `.squad/agents/lead/charter.md` | ✅ Active |
| Security | Security Engineer | `.squad/agents/security/charter.md` | ✅ Active |
| .NET Engineer | Backend Developer | `.squad/agents/net-engineer/charter.md` | ✅ Active |
| Tester | Test Engineer | `.squad/agents/tester/charter.md` | ✅ Active |
| Azure Engineer | Azure Messaging Engineer | `.squad/agents/azure-engineer/charter.md` | ✅ Active |
| WinForms Engineer | Windows Desktop Engineer | `.squad/agents/winforms-engineer/charter.md` | ✅ Active |
| DevOps Engineer | Build and Release Engineer | `.squad/agents/devops-engineer/charter.md` | ✅ Active |
| Independent Reviewer | Independent Architecture and Code Reviewer | `.squad/agents/independent-reviewer/charter.md` | ✅ Active |


## Built-in Support Agents

| Name | Role | Charter | Status |
|------|------|---------|--------|
| Scribe | Decision Merger | `.squad/agents/scribe/charter.md` | 📋 Silent |
| Ralph | Work Monitor | `.squad/agents/ralph/charter.md` | 🔄 Monitor |
| Rai | RAI Reviewer | `.squad/agents/rai/charter.md` | 🛡️ RAI |
| Fact Checker | Devil's Advocate & Verification Agent | `.squad/agents/fact-checker/charter.md` | 🔍 Verifier |

## Coding Agent

<!-- copilot-auto-assign: false -->

| Name | Role | Charter | Status |
|------|------|---------|--------|
| @copilot | Coding Agent | — | 🤖 Coding Agent |

### Capabilities

**🟢 Good fit — auto-route when enabled:**
- Bug fixes with clear reproduction steps
- Test coverage (adding missing tests, fixing flaky tests)
- Lint/format fixes and code style cleanup
- Dependency updates and version bumps
- Small isolated features with clear specs
- Boilerplate/scaffolding generation
- Documentation fixes and README updates

**🟡 Needs review — route to @copilot but flag for squad member PR review:**
- Medium features with clear specs and acceptance criteria
- Refactoring with existing test coverage
- API endpoint additions following established patterns
- Migration scripts with well-defined schemas

**🔴 Not suitable — route to squad member instead:**
- Architecture decisions and system design
- Multi-system integration requiring coordination
- Ambiguous requirements needing clarification
- Security-critical changes (auth, encryption, access control)
- Performance-critical paths requiring benchmarking
- Changes requiring cross-team discussion

## Project Context

- **Project:** ServiceBusExplorer
- **Stack:** C#, WinForms on .NET Framework 4.7.2, .NET Standard 2.0 libraries and Azure messaging SDKs. The opt-in pilot targets .NET 10 LTS (`net10.0-windows`); `net472` remains the default and rollback path. See [upstream #961](https://github.com/paolosalvatori/ServiceBusExplorer/issues/961).
- **Description:** Windows desktop tool for administering Azure Service Bus, Event Hubs, Notification Hubs, Relay, and Event Grid.
- **Created:** 2026-11-11
