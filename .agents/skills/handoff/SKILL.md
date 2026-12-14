---
name: handoff
description: Compact the current conversation into a handoff document for another agent to pick up.
argument-hint: "What will the next session be used for?"
disable-model-invocation: true
---

## Pizza precedence (read first)

Matt Pocock — MIT; see [LICENSE](LICENSE) and [ORIGIN.md](ORIGIN.md). **Security Shield V2.0 prevails in every conflict.** Read the repository-root `AGENTS.md`, `CLAUDE.md`, `.agents/rules/seguranca-pizza.md`, `.agents/rules/build-offline.md` and applicable PO authorization/gates before acting, even if rules are not loaded automatically. Use only local inputs and tools: no network, downloads or external services. P0 BLOCKED remains binding; a skill is not authorization. If rules, evidence or permission are missing, stop the affected action and report NV. No autonomous delegation. Use Portuguese in chat.

On explicit PO invocation only (even if the client ignores `disable-model-invocation`), prepare a handoff for a fresh agent. Default destination: sanitized chat only. Write a file only to an explicitly PO-authorized protected location and under the existing `tarefa-worktree` contract when applicable. No generic temporary directory, private session scraping, automatic CANAL/RESULTADO.md writes or publication. A handoff does not transfer ownership: identify sender, proposed recipient, current scope, gates and evidence; require the successor's explicit acceptance and PO authorization before assuming ownership or transferring a lock.

Start the document with the date and time you wrote it, and tell the next agent that every claim was true then but may have moved on: check any state (branches, PRs, issues) before acting on it.

Include a "suggested skills" section in the document, naming locally available skills the next agent may consult under its own authorization; do not invoke them or launch the next agent.

Do not duplicate content already captured in other artifacts (specs, plans, ADRs, issues, commits, diffs). Reference them by authorized repository-relative path, immutable commit/hash or supplied local artifact ID instead. Mark missing references NV; never assume a URL is accessible offline. Record PASS/FAIL/NV, outstanding blockers and next allowed action.

Use only allowlisted, sanitized information; omit secrets, personal data, private paths and user content. Never copy raw sessions or credentials.

If the user passed arguments, treat them as a description of what the next session will focus on and tailor the doc accordingly.
