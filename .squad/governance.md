# ServiceBusExplorer team governance

Use the routing table in `.squad/routing.md` to assign one accountable owner per deliverable. Lead resolves ownership disputes. Use the assigned specialist's charter for scope and the Review gates section of routing for the applicable design, change and Security reviews.

## Selecting a gate

The coordinator identifies the subject, requirements, revision or working diff, and reviewer before dispatch. Ordinary work has at most one blocking gate. High-risk work has a primary gate and may have one additional gate for a distinct risk. Count each selected support or Security gate toward the same limit. Independent Reviewer owns the design and change reviews specified in routing. If a required independent reviewer is unavailable, escalate to the coordinator.

Rai and Fact Checker act on explicit request, selection for a bounded gate permitted by routing, or focused re-review after a rejection. A requested review is advisory unless the coordinator selects it as a gate. A milestone, label or external reference does not trigger either reviewer. Apply their installed charters and support policies for evidence, verdicts and audit records.

## Independent revision

Reviewers stay read-only. APPROVE requires evidence that the stated requirements pass. REJECT identifies the evidence, violated requirement, affected scope and minimum condition for approval. The coordinator records the verdict and applies the reviewer lockout. Assign a qualified reviser other than the original author or rejecting reviewer. The rejecting reviewer supplies the finding and takes no implementation, advisory or pairing role in the revision. Require independent re-review of the revised work against the blocker, revision delta and regressions. Escalate if independent staffing is unavailable.

## Maintainer and merge authority

Maintainers decide public compatibility removals, risk acceptance and release promotion. A Squad verdict records the team's assessment. Merging requires compliance with the repository's applicable GitHub rules, required checks and review approvals. Use `docs/CODEOWNERS` for ownership and follow `.github/PR_REQUIREMENTS.md` when present.
