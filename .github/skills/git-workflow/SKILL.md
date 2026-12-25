---
name: "git-workflow"
description: "ServiceBusExplorer main-based contribution workflow"
domain: "version-control"
---

## Choose the base

See [fork branching rules](../../../.squad/BRANCHING.md) and the README's contribution instructions. Use one topic branch per change and conventional commit and PR titles.

- **Upstream product changes:** fetch Paolo's repository (`upstream`) and branch from `upstream/main`. Open the PR against Paolo's `main`. Push the topic branch to your fork if you do not have upstream branch permissions. Do not merge the fork's Squad configuration into an upstream contribution branch. Verify the diff against `upstream/main` before opening the PR.
- **Fork-only Squad or pilot work:** branch from the fork's `main` and open the PR against that same fork. Do not send fork-only files upstream.
- If a change depends on another open PR, use its branch as the base only when the stack is intentional and documented. Do not retarget an existing PR by assumption.

Use `feat/<slug>`, `fix/<slug>`, or `chore/<slug>` as appropriate. Do not commit directly to either repository's `main`.

## Worktrees and verification

Use a separate worktree for each simultaneous writer. Give each writer the repository root, exact base, worktree path and owned files. Stage only intended changes, review the staged diff, and run the relevant tests. Do not overwrite local or untracked Squad state when switching worktrees. Before any push, confirm the destination repository, branch, and PR base. Leave merging and branch cleanup to the applicable repository rules and maintainer instructions.
