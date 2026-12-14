# Origem — code-review

Matt Pocock — MIT, copyright 2026. Repositório `mattpocock/skills`, revisão `dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf`, diretório `skills/engineering/code-review`. Materiais: SKILL.md. [LICENSE](LICENSE). Proveniência apenas; não requer rede. Texto técnico upstream preservado em inglês. Não importados `agents/openai.yaml` (metadados específicos de fornecedor); descoberta NV. R2 proposta, não homologada.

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
Runs both reviews in parallel sub-agents and reports them side by side.
~~~

Adaptado:

~~~text
Runs two separate review passes and reports them side by side.
~~~

### 3. SKILL.md
Motivo: G.

Original:

~~~text
Both axes run as **parallel sub-agents** so they don't pollute each other's context, then this skill aggregates their findings. Start every sub-agent with a fresh context window.

The issue tracker should have been provided to you. If not, tell the user to run `/setup-matt-pocock-skills`.
~~~

Adaptado:

~~~text
Run two separate passes against the same pinned evidence, keeping notes and findings separate. This is not equivalent to independent fresh-context reviewers: record that limitation. If independent reviewers are required, the PO assigns them separately; this skill never launches agents. Use a locally supplied issue/spec snapshot; no tracker setup or live lookup.
~~~

### 4. SKILL.md
Motivo: G.

Original:

~~~text
The diff is `git diff --merge-base <fixed-point>` plus the untracked files (`git ls-files --others --exclude-standard`). List the commits with `git log <fixed-point>..HEAD --oneline`.
~~~

Adaptado:

~~~text
In an authorized local repository, use read-only inspection: `git diff --no-ext-diff --no-textconv --merge-base <fixed-point>` plus the inventory of untracked files (`git ls-files --others --exclude-standard`). Inspect untracked contents only when explicitly in scope. List commits with `git log <fixed-point>..HEAD --oneline`. Pin resolved base and HEAD, distinguish committed from working-tree changes, and report drift. For a PR, use the supplied immutable diff and base/head IDs. No `git fetch`, pull, checkout, reset, rebase, maintenance, external diff or text conversion; no network or writes during review. Do not execute untrusted repository content.
~~~

### 5. SKILL.md
Motivo: G.

Original:

~~~text
fetched via the workflow in the tracker doc.
~~~

Adaptado:

~~~text
resolved from an authorized local snapshot or supplied material.
~~~

### 6. SKILL.md
Motivo: G.

Original:

~~~text
the **Spec** sub-agent will skip and report "no spec available".
~~~

Adaptado:

~~~text
the **Spec** pass reports "no spec available" (NV, not PASS).
~~~

### 7. SKILL.md
Motivo: G.

Original:

~~~text
### 4. Spawn both sub-agents in parallel

Issue both sub-agent calls together, in the foreground, and aggregate the reports they return.

**Standards sub-agent prompt** should include:
~~~

Adaptado:

~~~text
### 4. Run the two review passes separately

Complete Standards, then Spec against the same pinned diff, with separate notes. Preserve both briefs below; do not launch sub-agents. Report missing evidence as NV. For the P0 verifier, the author and restorer cannot substitute for the PO-designated independent reviewer.

**Standards pass** should include:
~~~

### 8. SKILL.md
Motivo: G.

Original:

~~~text
**plus the smell baseline from step 3** pasted in full (the sub-agent has no other access to it).
~~~

Adaptado:

~~~text
**plus the smell baseline from step 3**.
~~~

### 9. SKILL.md
Motivo: G.

Original:

~~~text
**Spec sub-agent prompt** should include:
~~~

Adaptado:

~~~text
**Spec pass** should include:
~~~

### 10. SKILL.md
Motivo: G.

Original:

~~~text
The path or fetched contents of the spec.
~~~

Adaptado:

~~~text
The path or supplied local contents of the spec.
~~~

### 11. SKILL.md
Motivo: G.

Original:

~~~text
If the spec is missing, skip the Spec sub-agent and note this in the final report.
~~~

Adaptado:

~~~text
If the spec is missing, mark Spec NV and note this in the final report. Cite applicable SEC-/PRIV-/TST-* rules, evidence, severity and minimal correction per finding. Do not publish comments, fix files or approve a merge under a read-only review.
~~~

## R2.1 — correção pontual (registro histórico, não operacional)

Base R2: `ca5d3217996ea61d8881a509890162a0c04df592`. Referência: Antigravity, Relatório de Revalidação Independente R2 — PR #146, N3; autorização PO D1–D7. Histórico R2 acima intacto. Não executar trechos históricos.

### N3 — SKILL.md

Motivo: Eliminar resíduo de terminologia de subagentes, preservando preflight e dois eixos. PO D1–D2 e autorização R2 sem delegação.

R2 (antes):

~~~text
not inside two parallel sub-agents.
~~~

R2.1 (depois):

~~~text
not mid-review.
~~~
