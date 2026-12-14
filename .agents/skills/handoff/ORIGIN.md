# Origem — handoff

Matt Pocock — MIT, copyright 2026. Repositório `mattpocock/skills`, revisão `dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf`, diretório `skills/productivity/handoff`. Materiais: SKILL.md. [LICENSE](LICENSE). Proveniência apenas; não requer rede. Texto técnico upstream preservado em inglês. Não importados `agents/openai.yaml` (metadados específicos de fornecedor); descoberta NV. R2 proposta, não homologada.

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
Write a handoff document summarising the current conversation so a fresh agent can continue the work. Save to the temporary directory of the user's OS (`$TMPDIR`, else `/tmp`; `%TEMP%` on Windows) - not the current workspace.
~~~

Adaptado:

~~~text
On explicit PO invocation only (even if the client ignores `disable-model-invocation`), prepare a handoff for a fresh agent. Default destination: sanitized chat only. Write a file only to an explicitly PO-authorized protected location and under the existing `tarefa-worktree` contract when applicable. No generic temporary directory, private session scraping, automatic CANAL/RESULTADO.md writes or publication. A handoff does not transfer ownership: identify sender, proposed recipient, current scope, gates and evidence; require the successor's explicit acceptance and PO authorization before assuming ownership or transferring a lock.
~~~

### 3. SKILL.md
Motivo: G.

Original:

~~~text
naming which skills the next agent should call the Skill tool for.
~~~

Adaptado:

~~~text
naming locally available skills the next agent may consult under its own authorization; do not invoke them or launch the next agent.
~~~

### 4. SKILL.md
Motivo: G.

Original:

~~~text
Reference them by path or URL instead.
~~~

Adaptado:

~~~text
Reference them by authorized repository-relative path, immutable commit/hash or supplied local artifact ID instead. Mark missing references NV; never assume a URL is accessible offline. Record PASS/FAIL/NV, outstanding blockers and next allowed action.
~~~

### 5. SKILL.md
Motivo: G.

Original:

~~~text
Redact any sensitive information, such as API keys, passwords, or personally identifiable information.
~~~

Adaptado:

~~~text
Use only allowlisted, sanitized information; omit secrets, personal data, private paths and user content. Never copy raw sessions or credentials.
~~~
