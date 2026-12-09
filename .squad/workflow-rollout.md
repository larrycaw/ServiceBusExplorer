# Squad workflow rollout

The five issue-management workflows are off unless the repository Actions variable `SQUAD_WORKFLOW_REPOSITORY` matches the current repository's exact `owner/name`. The team configuration does not require these workflows. Do not set this variable in the upstream repository.

Before enabling automation in the fork, use a disposable repository with Issues enabled and the candidate files on its default branch:

1. Leave the variable unset, apply a `squad` label to a disposable issue, and verify that the workflow is skipped and does not modify the issue.
2. Set the variable to the disposable repository's own `owner/name`. Leave Copilot auto-assignment off and do not supply its token.
3. Manually run **Sync Squad Labels**, then apply `squad` to a new issue whose title clearly matches the runtime compatibility route. Check that it receives `squad:net-engineer`, gets `go:needs-research` only if it had no verdict, and receives one triage comment. Check that no Copilot assignment is made.
4. On a disposable issue, replace one `go:` verdict with another and verify only the newly applied verdict remains. Check that `go:yes` gets `release:backlog` when no release target exists.
5. Remove the variable after the smoke test. Do not enable it on the fork until the results have been reviewed. Test Copilot assignment separately if it is ever enabled. Ralph smart triage remains inactive while its optional script is absent.
