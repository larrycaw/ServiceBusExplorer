---
updated_at: 2026-12-09
focus_area: ServiceBusExplorer modernization planning
active_issues: []
---

# Current focus

Prepare and validate the opt-in .NET 10 LTS Windows pilot against a named product revision. Track acceptance in [upstream #961](https://github.com/paolosalvatori/ServiceBusExplorer/issues/961); [upstream #944](https://github.com/paolosalvatori/ServiceBusExplorer/issues/944) is historical and does not provide .NET 10 validation. Lead owns the plan. Azure and WinForms own the messaging and desktop compatibility investigations. Keep `net472` as the default and rollback path until a working pilot is demonstrated and maintainers approve cutover.

## Previous focus

On 11 November 2026 the team was following up Event Hubs SDK review on PR #909. Upstream merged it in db59213. Its SDK compatibility decisions remain relevant.
