# Origem — diagnosing-bugs

Matt Pocock — MIT, copyright 2026. Repositório `mattpocock/skills`, revisão `dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf`, diretório `skills/engineering/diagnosing-bugs`. Materiais: SKILL.md e scripts/hitl-loop.template.sh (adaptado para HITL.md). [LICENSE](LICENSE). Proveniência apenas; não requer rede. Texto técnico upstream preservado em inglês. Não importados `agents/openai.yaml` (metadados específicos de fornecedor) nem script executável; descoberta NV. R2 proposta, não homologada.

## Original → adaptado → motivo

Registro histórico de auditoria, não instruções operacionais. Os blocos Original podem conter ações proibidas. Não os execute. A skill e seus materiais adaptados são a proposta operacional; Security Shield V2.0 e autorização do PO prevalecem.

G = PO R2: offline, P0 BLOCKED, autorização e sem delegação; AGENTS.md, Bloco de Precedência; CLAUDE.md §§1–5; .agents/rules/seguranca-pizza.md e build-offline.md.

### 1. SKILL.md
Motivo: G.

Original:

~~~text
No Pizza precedence
~~~

Adaptado:

~~~text
Shared short Shield/PO/offline block; local credits and license
~~~

### 2. SKILL.md
Motivo: G.

Original:

~~~text
**Redact every secret first**: write `<REDACTED>` in its place. Build loops against env vars, so the credential stays in the environment rather than in what you show. Captured artifacts carry auth headers: quote only the lines that carry the signal.
~~~

Adaptado:

~~~text
**Minimize before capture**: use synthetic inputs and allowlisted diagnostic fields. Redact every secret before display; never capture auth headers, filenames, paths, clipboard, document content or credential values. Do not rely on redaction after collecting private data. Report the smallest safe signal and use only PO-authorized protected destinations.
~~~

### 3. SKILL.md
Motivo: G.

Original:

~~~text
**Be aggressive. Be creative. Refuse to give up.**
~~~

Adaptado:

~~~text
Be creative within authorized scope and resource limits. Stop at a gate, unavailable dependency or unsafe action; P0 BLOCKED permits only explicitly authorized documentary or synthetic work.
~~~

### 4. SKILL.md
Motivo: G.

Original:

~~~text
**Curl / HTTP script** against a running dev server.
~~~

Adaptado:

~~~text
**Local IPC or in-process harness** against an already available isolated test service; no network dependency.
~~~

### 5. SKILL.md
Motivo: G.

Original:

~~~text
**Headless browser script** (Playwright / Puppeteer) that drives the UI and asserts on DOM/console/network.
~~~

Adaptado:

~~~text
**UI harness** using an already installed offline tool, synthetic UI state and allowlisted observations; no browser downloads, external network or private captures.
~~~

### 6. SKILL.md
Motivo: G.

Original:

~~~text
**Replay a captured trace.** Save a real network request / payload / event log to disk; replay it through the code path in isolation.
~~~

Adaptado:

~~~text
**Replay a synthetic trace.** Construct an equivalent minimal fixture without real payloads or secrets; replay it through the isolated code path.
~~~

### 7. SKILL.md
Motivo: G.

Original:

~~~text
**Bisection harness.** If the bug appeared between two known states (commit, dataset, version), automate "boot at state X, check, repeat" so you can `git bisect run` it.
~~~

Adaptado:

~~~text
**Bisection harness.** If the bug appeared between known states, compare authorized, already available isolated snapshots. A Git bisection that changes checkout requires separate PO authorization and a disposable isolated worktree; never run it in an existing worktree or fetch missing commits. No git gc/prune, repair, fetch or maintenance in diagnosis.
~~~

### 8. SKILL.md
Motivo: G.

Original:

~~~text
**HITL bash script.** Last resort. If a human must click, drive _them_ with `scripts/hitl-loop.template.sh` so the loop is still structured. Captured output feeds back to you.
~~~

Adaptado:

~~~text
**Human-in-the-loop (HITL).** Last resort. Use the local [HITL.md](HITL.md) checklist for structured manual observations; no script installation or execution required.
~~~

### 9. SKILL.md
Motivo: G.

Original:

~~~text
Loop the trigger 100×, parallelise, add stress, narrow timing windows, inject sleeps.
~~~

Adaptado:

~~~text
Repeat the trigger within approved time, memory, process and disk budgets; narrow timing windows and use authorized stress or injected sleeps only in isolated synthetic tests.
~~~

### 10. SKILL.md
Motivo: G.

Original:

~~~text
Ask the user for: (a) access to whatever environment reproduces it, (b) a redacted captured artifact (HAR file, log dump, core dump, screen recording with timestamps), or (c) permission to add temporary production instrumentation.
~~~

Adaptado:

~~~text
Ask the PO for: (a) an authorized isolated reproducer, (b) a synthetic or allowlisted diagnostic artifact, or (c) authorization for temporary instrumentation in an isolated test environment. Do not request raw private traces or production instrumentation.
~~~

### 11. SKILL.md
Motivo: G.

Original:

~~~text
(a script path, a test invocation, a curl)
~~~

Adaptado:

~~~text
(a local harness or test invocation; for HITL, a repeatable manual protocol)
~~~

### 12. SKILL.md
Motivo: G.

Original:

~~~text
a human in the loop only via `scripts/hitl-loop.template.sh`.
~~~

Adaptado:

~~~text
a human in the loop only via the structured [HITL.md](HITL.md) protocol.
~~~

### 13. SKILL.md
Motivo: G.

Original:

~~~text
Generate **3–5 ranked hypotheses** before testing any of them. Single-hypothesis generation anchors on the first plausible idea.
~~~

Adaptado:

~~~text
Generate **3–5 ranked hypotheses** before testing any of them. Single-hypothesis generation anchors on the first plausible idea. If the cause is already demonstrated or fewer genuine hypotheses exist, justify the smaller set with evidence; never invent hypotheses.
~~~

### 14. SKILL.md
Motivo: G.

Original:

~~~text
Don't block on it; proceed with your ranking if the user is AFK.
~~~

Adaptado:

~~~text
Proceed only with already authorized probes; otherwise wait for the PO.
~~~

### 15. SKILL.md
Motivo: G.

Original:

~~~text
**Tag every debug log** with a unique prefix, e.g. `[DEBUG-a4f2]`. Cleanup at the end becomes a single grep. Untagged logs survive; tagged logs die.
~~~

Adaptado:

~~~text
**Tag every authorized debug log** with a unique prefix, e.g. `[DEBUG-a4f2]`. Use only allowlisted codes/counters (PRIV-16); locate the tag during cleanup and remove only instrumentation you own within the approved scope.
~~~

### 16. SKILL.md
Motivo: G.

Original:

~~~text
2. Watch it fail. If you forced the red by mutating code or a fixture, `diff` against a pristine copy to prove the mutation landed before you trust it.
3. Apply the fix.
~~~

Adaptado:

~~~text
2. Watch it fail. If a synthetic negative fixture was deliberately altered, compare against its pristine copy to prove the mutation landed; never mutate original evidence. Confirm the seam with the PO using local `tdd/SKILL.md` in the sibling skill folder.
3. Apply the minimal fix only after explicit implementation authorization.
~~~

### 17. SKILL.md
Motivo: G.

Original:

~~~text
- [ ] All `[DEBUG-...]` instrumentation removed (`grep` the prefix)
- [ ] Throwaway prototypes deleted (or moved to a clearly-marked debug location)
- [ ] The hypothesis that turned out correct is stated in the commit / PR message, so the next debugger learns
~~~

Adaptado:

~~~text
- [ ] Authorized `[DEBUG-...]` instrumentation removed within scope (search the prefix; preserve evidence)
- [ ] Disposable synthetic artifacts accounted for; deletion/move only if explicitly authorized, otherwise retain and report
- [ ] The supported hypothesis is stated in the authorized handoff or commit / PR message, so the next debugger learns; no automatic publication
~~~

### 18. HITL.md
Motivo: G.

Original:

~~~text
scripts/hitl-loop.template.sh: bash, localhost sign-in, free-text capture echoed to terminal
~~~

Adaptado:

~~~text
Local structured manual step/capture checklist with allowlisted observations; no shell script.
~~~
