# Squad workflow rollout

The Squad workflows are off unless the repository Actions variable `SQUAD_WORKFLOW_REPOSITORY` matches the current repository's exact `owner/name`. The team configuration does not require these workflows. Do not set this variable in the upstream repository.

Before enabling automation in the fork, use a disposable repository with Issues enabled and the candidate files on its default branch:

1. Leave the variable unset, apply a `squad` label to a disposable issue, and verify that the workflow is skipped and does not modify the issue.
2. Set the variable to the disposable repository's own `owner/name`. Leave Copilot auto-assignment off and do not supply its token.
3. Manually run **Sync Squad Labels**, then apply `squad` to a new issue whose title clearly matches the runtime compatibility route. Check that it receives `squad:net-engineer`, gets `go:needs-research` only if it had no verdict, and receives one triage comment. Check that no Copilot assignment is made.
4. On a disposable issue, replace one `go:` verdict with another and verify only the newly applied verdict remains. Check that `go:yes` gets `release:backlog` when no release target exists.
5. Remove the variable after the smoke test. Do not enable it on the fork until the results have been reviewed. Test Copilot assignment separately if it is ever enabled. Ralph is manual and read-only; it does not apply its suggestions.

## Ralph smart-triage preview

The fork vendors the [Squad v2.0.0 script](https://github.com/github/squad/blob/v2.0.0/.squad-templates/ralph-triage.js) unchanged, with its MIT license beside it. To validate live, use a sandbox repository with Issues enabled and set the Actions variable to that sandbox's exact `owner/name`. Keep Copilot auto-assignment off.

Put an open disposable issue with the plain `squad` label and no named Squad member label in the sandbox. If the ordinary Squad Triage workflow is also installed there, disable it for this fixture so it does not route the issue first. Run **Squad Heartbeat (Ralph)** manually. A runtime-compatibility test issue should show `squad:net-engineer` in the run summary, without changing the issue. Repeat with a named member already on the issue; Ralph should not suggest it again. The preview never writes to GitHub issues or dispatches an agent.
