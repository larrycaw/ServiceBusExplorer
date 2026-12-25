# Engineering ceremonies

## Design review

| Field | Value |
|-------|-------|
| **Trigger** | auto |
| **When** | before |
| **Condition** | A change spans multiple owners and alters a shared contract, support boundary or distribution format |
| **Facilitator** | Lead |
| **Participants** | Accountable domain owners, Tester and Independent Reviewer |
| **Enabled** | yes |

Identify affected users, inputs and persisted formats. Agree the ownership split, test fixtures, compatibility experiment and rollback condition. The independent reviewer evaluates the proposal. Send accepted durable decisions to Scribe through the state backend.

## Retrospective

| Field | Value |
|-------|-------|
| **Trigger** | manual |
| **When** | after |
| **Condition** | A repeated build or release failure, failed rollback or recurring reviewer rejection warrants a process change |
| **Facilitator** | Lead |
| **Participants** | Owners involved in the failure and its verification |
| **Enabled** | yes |

Compare the revisions and failed checks. Identify one change to ownership, testing or release procedure and its verification owner. Record accepted decisions via the decision inbox. Issue creation follows the task's authorization.
