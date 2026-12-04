<!-- squad:begin:codex (managed by Squad; do not edit between markers) -->
## Squad

This project uses Squad. To run the Squad coordinator in OpenAI Codex, use the `squad` custom agent defined in `.codex/agents/squad.toml` with the team defined in `.squad/team.md`. Shared state is served by the `squad_state` MCP server in `.codex/config.toml`.
<!-- squad:end:codex -->

## graphify

Squad agents use Graphify for code and architecture questions. Use the repository-wide `.graphify/graph.json` for cross-domain questions. For a focused question, use an existing domain or worktree graph if it covers the files and revision you are investigating.

Rules:
- Start with `graphify query "<question>"` (or `graphify path "<A>" "<B>"` / `graphify explain "<concept>"`). Pass `--graph "<path-to-graph.json>"` when using a domain or worktree graph. Then verify the relevant findings in source.
- If the selected graph has a `wiki/index.md` beside it, use that index to navigate its documentation.
- In Codex, the reliable explicit skill invocation is `$graphify ...`; do not rely on `/graphify ...`
- `$graphify ...` is a Codex skill trigger, not a Bash subcommand like `graphify .`
- A successful TypeScript-backed Codex build should leave `.graphify/.graphify_runtime.json` with `runtime: typescript`
- If .graphify/graph.json is missing but graphify-out/graph.json exists, run `graphify migrate-state --dry-run` first; if tracked legacy artifacts are reported, ask before using the recommended `git mv -f graphify-out .graphify` and commit message
- Check freshness for the selected graph. Warn before relying on semantic results if `needs_update` exists, `branch.json` has `stale: true`, or recorded branch or revision metadata disagrees with the checkout being investigated. Use the Graphify skill with `--update` when the task requires current graph results.
- If the user asks to build, update, query, path, or explain the graph, use the installed `graphify` skill instead of ad-hoc file traversal
- Before proposing or committing .graphify artifacts, run `graphify portable-check .graphify`; commit-safe graph artifacts must use repo-relative paths, and never commit .graphify/branch.json, .graphify/worktree.json, .graphify/needs_update, or .graphify/cache/. If a repo already tracks any of them, first add them to .gitignore, then propose `git rm --cached .graphify/branch.json .graphify/worktree.json .graphify/needs_update` and `git rm -r --cached .graphify/cache`; never mutate git state without asking
- Before deep graph traversal, prefer `graphify summary --graph .graphify/graph.json` for compact first-hop orientation
- For review impact on changed files, use `graphify review-delta --graph .graphify/graph.json` instead of generic traversal
- Read `.graphify/GRAPH_REPORT.md` only for broad architecture review or when `query` / `path` / `explain` do not surface enough context
- After modifying code files in this session, run `npx graphify hook-rebuild` to keep the graph current
