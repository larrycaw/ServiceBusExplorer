# Branching: keeping Squad out of upstream

Squad files (`.squad/`, `.codex/`, `.github/agents/`, `.github/skills/`, squad workflows,
`AGENTS.md` when it holds the squad block) live on the
fork's `main` only and must never reach `upstream` (paolosalvatori/ServiceBusExplorer).

- Cut upstream PR branches from `upstream/main`, not from fork `main`.
- Sync fork `main` with upstream:

  ```
  git fetch upstream && git rebase upstream/main
  ```

- Keep squad changes in separate commits that touch only squad paths.
- Before opening an upstream PR, run the guard (exit 1 lists offending files):

  ```
  pwsh .squad/scripts/check-no-squad-in-upstream.ps1
  ```

- Optional: `.squad/scripts/check-no-squad-in-upstream.ps1 -InstallHook` installs a local
  pre-push hook that checks each outgoing commit when pushing to `upstream` or any non-fork remote.
  It uses `pwsh` if available, otherwise Windows PowerShell, and does not replace an unrelated existing hook.
