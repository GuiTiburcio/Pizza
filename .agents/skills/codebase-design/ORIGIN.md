# Origem — codebase-design

Matt Pocock — MIT, copyright 2026. Repositório `mattpocock/skills`, revisão `dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf`, diretório `skills/engineering/codebase-design`. Materiais: SKILL.md, DEEPENING.md, DESIGN-IT-TWICE.md. [LICENSE](LICENSE). Proveniência apenas; não requer rede. Texto técnico upstream preservado em inglês. Não importados `agents/openai.yaml` (metadados específicos de fornecedor); descoberta NV. R2 proposta, não homologada.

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
Use these terms exactly: don't substitute "component," "service," "API," or "boundary." Consistent language is the whole point.
~~~

Adaptado:

~~~text
Use these terms exactly in architecture discussions: don't substitute "component," "service," "API," or "boundary" for these defined concepts. Preserve actual Pizza domain terms and mandatory security boundaries in specifications. Consistent language is the point.
~~~

### 3. SKILL.md
Motivo: G.

Original:

~~~text
Don't introduce a seam unless something actually varies across it.
~~~

Adaptado:

~~~text
Don't introduce a speculative seam unless something actually varies across it. This is a heuristic, not a veto of required security/process isolation or OS boundaries (SEC-20); never add a second adapter just to satisfy the heuristic.
~~~

### 4. SKILL.md
Motivo: G.

Original:

~~~text
spin up parallel sub-agents to design the interface several radically different ways, then compare on depth, locality, and seam placement.
~~~

Adaptado:

~~~text
design the interface several radically different ways in separate local passes, then compare on depth, locality, and seam placement. No automatic sub-agents. Treat architecture and Rust/Tauri migration as proposals, not authorization.
~~~

### 5. DEEPENING.md
Motivo: G.

Original:

~~~text
Always deepenable: merge the modules and test through the new interface directly.
~~~

Adaptado:

~~~text
A candidate for deepening: propose merging modules and testing through the new interface directly; respect isolation and approved scope.
~~~

### 6. DEEPENING.md
Motivo: G.

Original:

~~~text
Production uses an HTTP/gRPC/queue adapter.
~~~

Adaptado:

~~~text
An HTTP/gRPC/queue adapter is a conceptual example only; Pizza tests and this skill require no network or external service. Do not introduce a remote dependency into the product.
~~~

### 7. DEEPENING.md
Motivo: G.

Original:

~~~text
A single-adapter seam is just indirection.
~~~

Adaptado:

~~~text
A single-adapter seam is usually indirection; mandatory security isolation is an exception (see SKILL.md).
~~~

### 8. DEEPENING.md
Motivo: G.

Original:

~~~text
Old unit tests on shallow modules become waste once tests at the deepened module's interface exist; delete them.
~~~

Adaptado:

~~~text
Old unit tests on shallow modules may become redundant once equivalent interface coverage exists; propose replacement only after proving coverage and obtaining authorization. Preserve security/regression evidence.
~~~

### 9. DESIGN-IT-TWICE.md
Motivo: G.

Original:

~~~text
use this parallel sub-agent pattern.
~~~

Adaptado:

~~~text
use this pattern of distinct design passes, without autonomous sub-agents.
~~~

### 10. DESIGN-IT-TWICE.md
Motivo: G.

Original:

~~~text
Before spawning sub-agents,
~~~

Adaptado:

~~~text
Before exploring alternatives,
~~~

### 11. DESIGN-IT-TWICE.md
Motivo: G.

Original:

~~~text
Show this to the user, then immediately proceed to Step 2. The user reads and thinks while the sub-agents work in parallel.
~~~

Adaptado:

~~~text
Show this to the PO; proceed with documentary alternatives only within the authorized scope.
~~~

### 12. DESIGN-IT-TWICE.md
Motivo: G.

Original:

~~~text
### 2. Spawn sub-agents

Spawn 3+ sub-agents in parallel, each with a fresh context window. Each must produce a **radically different** interface for the deepened module.

Prompt each sub-agent with a separate technical brief (file paths, coupling details, dependency category from [DEEPENING.md](DEEPENING.md), what sits behind the seam). The brief is independent of the user-facing problem-space explanation in Step 1. Give each agent a different design constraint:
~~~

Adaptado:

~~~text
### 2. Explore distinct alternatives

Produce 3+ **radically different** interfaces in separate design passes, each with its own brief (file paths, coupling details, dependency category from [DEEPENING.md](DEEPENING.md), what sits behind the seam). Keep each brief independent of the user-facing explanation in Step 1. Do not launch sub-agents; same-agent alternatives are not independent reviews. Use a different design constraint for each pass:
~~~

### 13. DESIGN-IT-TWICE.md
Motivo: G.

Original:

~~~text
Include both [SKILL.md](SKILL.md) vocabulary and GLOSSARY.md vocabulary in the brief so each sub-agent names things consistently with the architecture language and the project's domain language.

Each sub-agent outputs:
~~~

Adaptado:

~~~text
Include both [SKILL.md](SKILL.md) vocabulary and local GLOSSARY.md vocabulary if it exists, so each pass names things consistently.

Each pass outputs:
~~~

## R2.1 — correção pontual (registro histórico, não operacional)

Base R2: `ca5d3217996ea61d8881a509890162a0c04df592`. Referência: Antigravity, Relatório de Revalidação Independente R2 — PR #146, N4; autorização PO D1–D7. Histórico R2 acima intacto. Não executar trechos históricos.

### N4 — DESIGN-IT-TWICE.md

Motivo: Alinhar rótulos às passagens de design, preservando as quatro restrições e a proibição de subagentes. PO D1–D2 e autorização R2 sem delegação.

R2 (antes):

~~~text
- Agent 1:
- Agent 2:
- Agent 3:
- Agent 4 (if applicable):
~~~

R2.1 (depois):

~~~text
- Pass 1:
- Pass 2:
- Pass 3:
- Pass 4 (if applicable):
~~~
