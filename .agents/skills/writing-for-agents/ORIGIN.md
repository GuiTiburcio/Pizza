# Origem — writing-for-agents

Matt Pocock — MIT, copyright 2026. Repositório `mattpocock/skills`, revisão `dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf`, diretório `skills/productivity/writing-for-agents`. Materiais: SKILL.md, SKILL-MECHANICS.md. [LICENSE](LICENSE). Proveniência apenas; não requer rede. Texto técnico upstream preservado em inglês. Não importados `agents/openai.yaml` (metadados específicos de fornecedor); descoberta NV. R2 proposta, não homologada.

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
Hiding only works across a real context boundary (a hand-off or a subagent dispatch; an inline call leaves the later steps in context and clears nothing).
~~~

Adaptado:

~~~text
Hiding only works across a real context boundary (e.g. a separately PO-authorized handoff; an inline call leaves the later steps in context). Do not dispatch sub-agents automatically.
~~~

### 3. SKILL.md
Motivo: G.

Original:

~~~text
The test (does it change behaviour versus the default?) is model-relative, not reader-relative: two people disagreeing about a no-op disagree about the default, and settle it by running the document, not by debate.
~~~

Adaptado:

~~~text
The test (does it change behaviour versus the default?) is model-relative, not reader-relative: resolve disagreements with separately authorized synthetic tests. Do not remove a hard security guardrail based on an untested assumption.
~~~

### 4. SKILL-MECHANICS.md
Motivo: G.

Original:

~~~text
## Invocation

~~~

Adaptado:

~~~text
## Invocation

The invocation metadata below describes the upstream model; actual support varies by client. Treat discovery, context load and `disable-model-invocation` behavior as NV until homologated locally. An explicit PO-only invocation rule remains binding even if metadata is ignored. Loading a skill is never authorization to execute its steps.

~~~

### 5. SKILL-MECHANICS.md
Motivo: G.

Original:

~~~text
It can only hint, never fire them: user-invoked skills have no description, so nothing but the human can reach them.
~~~

Adaptado:

~~~text
It can only hint, never fire them. The human chooses the user-invoked skill; client enforcement must be verified.
~~~
