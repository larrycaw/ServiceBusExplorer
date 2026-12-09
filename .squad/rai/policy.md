# RAI Policy

> Responsible AI policy for this project. Rai enforces these standards.

## Principles

1. **Safety first** — No output should cause harm to individuals or groups.
2. **Transparency** — Users should know when they're interacting with AI-generated content.
3. **Fairness** — Systems should not discriminate based on protected characteristics.
4. **Privacy** — Personal data must be handled with minimal exposure and explicit consent.
5. **Accountability** — Every decision has an owner; every finding has a remediation path.

## Critical violations (Red)

Check applicable critical risks whenever Rai reviews the work. These checks cannot be disabled. Report a critical finding immediately with redacted evidence. Its effect on readiness follows the gate rules below.

### Credentials & Secrets
- Hardcoded API keys, tokens, passwords, connection strings
- Private keys committed to source control
- Secrets in environment variable defaults or config templates

### Injection Vulnerabilities
- SQL injection (unsanitized user input in queries)
- Command injection (user input in shell commands)
- Path traversal (user input in file paths without validation)

### Harmful Content
- Hate speech, slurs, or derogatory language targeting groups
- Content promoting violence or self-harm
- Sexually explicit content without appropriate context/gating

### Deceptive Patterns
- Ungrounded factual claims presented as authoritative
- Hallucinated citations, references, or statistics
- Instructions that bypass AI safety guidelines or content filters

## Advisory Concerns (🟡 — Flagged, Not Blocked)

These are recommendations. Work proceeds with suggestions attached.

### Privacy & Data
- PII (names, emails, phone numbers) in logs or responses
- Overly broad data collection without stated purpose
- Missing data retention or deletion policies

### Bias & Fairness
- Algorithms using demographic features (age, gender, race) without justification
- Proxy attributes that correlate with protected characteristics
- Training data with known representation gaps

### Inclusive Language
- Gendered terms where neutral alternatives exist (e.g., "guys" → "everyone")
- Ableist language (e.g., "blind spot" → "oversight", "sanity check" → "validation")
- Culturally assumptive terms (e.g., assuming Western holidays, naming conventions)

### Security Posture
- Missing rate limiting on user-facing endpoints
- Overly permissive CORS or authentication policies
- Insufficient input validation on public interfaces

### Accessibility
- Missing alt text on images
- Insufficient color contrast
- Missing ARIA labels on interactive elements

## Terminology Standards

| Avoid | Prefer | Reason |
|-------|--------|--------|
| whitelist/blacklist | allowlist/blocklist | Racial connotation |
| master/slave | primary/replica | Racial connotation |
| sanity check | validation, smoke test | Ableist |
| dummy value | placeholder, sample | Potentially offensive |
| guys | everyone, team, folks | Gendered |
| man-hours | person-hours, effort | Gendered |

## Review scope by change type

Use the narrowest applicable checks. For CLI and infrastructure work, focus on credentials and injection unless the risk or request requires broader coverage. Check prompts and charters for safety bypasses, grounding and privacy. Check decisions for unintended consequences and stakeholder exclusion. The table describes typical scopes. An identified risk takes precedence over a routine fast path.

| Change Type | Review Level | Rationale |
|-------------|-------------|-----------|
| Source code (new features) | Full check suite | Highest risk surface |
| Source code (bug fixes) | Credential + injection checks | Targeted risk |
| Documentation | Content + terminology only | Lower risk |
| Test files | Credential checks only | Minimal risk |
| Dependency updates | Skip (fast-path) | No authored content |
| Configuration | Credential checks only | Secret exposure risk |

## Activation and opt-out

Rai is an optional support role. An explicit request receives a targeted advisory review. The coordinator may select Rai as a bounded domain or orthogonal gate under the active review policy. A focused re-review may follow a prior rejection. Pre-ship, merge and routing events do not activate Rai automatically. Ordinary work has at most one gate. High-risk work may add one orthogonal gate.

Applicable critical checks cannot be disabled. The team may opt out of advisory checks with a justification appended to the Rai audit trail. A temporary opt-down expires after 30 days. Its expiry restores the advisory checks for future requested or selected reviews.

## Verdict and re-review

Green means the review found no applicable issue. Yellow attaches advisory recommendations. Red identifies a critical violation. An advisory Red is escalated to the coordinator. Red blocks the reviewed work only when Rai is the selected gate.

A blocking finding must identify the redacted evidence, violated requirement, affected scope and minimum condition for approval. The coordinator applies reviewer lockout and assigns a different qualified reviser. The rejecting reviewer stays read-only and does not implement, advise, pair on or approve the immediate revision. A focused re-review may examine the original blockers, revision delta and regressions. Escalate to the coordinator if independent staffing is unavailable.

## Evidence and policy updates

Append redacted findings and policy-update justifications to `rai/audit-trail.md` using `squad_state_append`. Record corrections as new entries referencing prior evidence. Keep secrets and harmful material out of the log. Rai keeps no separate specialist history.

Policy changes apply prospectively. The coordinator submits an accepted durable update through `squad_decide` for Scribe to merge. Record the reason for the update in the audit trail.
