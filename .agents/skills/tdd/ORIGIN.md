# Origem — tdd

Matt Pocock — MIT, copyright 2026. Repositório `mattpocock/skills`, revisão `dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf`, diretório `skills/engineering/tdd`. Materiais: SKILL.md, tests.md, mocking.md. [LICENSE](LICENSE). Proveniência apenas; não requer rede. Texto técnico upstream preservado em inglês. Não importados `agents/openai.yaml` (metadados específicos de fornecedor); descoberta NV. R2 proposta, não homologada.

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
call the Skill tool with "codebase-design" for the vocabulary
~~~

Adaptado:

~~~text
read the local sibling `codebase-design/SKILL.md` for the vocabulary
~~~

### 3. SKILL.md
Motivo: G.

Original:

~~~text
confirm them with the user. No test is written at an unconfirmed seam.
~~~

Adaptado:

~~~text
confirm them with the PO (explicit prior approval of the same seams is sufficient). No test is written at an unconfirmed seam. Use the approved TST-* requirement and synthetic fixtures. If P0 or another gate blocks execution, deliver only proposed tests. Follow the local offline build rule; if dependencies are missing, report NV rather than restore from the network.
~~~

### 4. SKILL.md
Motivo: G.

Original:

~~~text
Refactoring is not part of the loop.
~~~

Adaptado:

~~~text
Refactoring is not part of the loop. Preserve original files and validate failure-safe behavior, cancellation, resource limits and privacy as applicable. A mock or TDD result alone cannot establish P0 homologation; independent evidence and H1–H4 gates remain separate.
~~~

## R2.1 — correções pontuais (registro histórico, não operacional)

Base R2: `ca5d3217996ea61d8881a509890162a0c04df592`. Referência: Antigravity, Relatório de Revalidação Independente R2 — PR #146, N1–N4; autorização PO D1–D7. Histórico R2 acima intacto. Não executar trechos históricos.

### N1 — SKILL.md

Motivo: Restaurar frase e negrito upstream; separar orientação Pizza sem alterar conteúdo normativo. PO D1–D2; AGENTS.md, Bloco de Precedência; Security Shield V2.0.

R2 (antes):

~~~text
- **Refactoring is not part of the loop. Preserve original files and validate failure-safe behavior, cancellation, resource limits and privacy as applicable. A mock or TDD result alone cannot establish P0 homologation; independent evidence and H1–H4 gates remain separate.** It belongs to the review stage (see the `code-review` skill), not the red → green implementation cycle.
~~~

R2.1 (depois):

~~~text
- **Refactoring is not part of the loop.** It belongs to the review stage (see the `code-review` skill), not the red → green implementation cycle.
- Preserve original files and validate failure-safe behavior, cancellation, resource limits and privacy as applicable. A mock or TDD result alone cannot establish P0 homologation; independent evidence and H1–H4 gates remain separate.
~~~

### N2 — SKILL.md

Motivo: Resolver referência relativa a partir de tdd, sem rede. PO D1–D2; .agents/rules/build-offline.md.

R2 (antes):

~~~text
read the local sibling `codebase-design/SKILL.md` for the vocabulary
~~~

R2.1 (depois):

~~~text
read the local sibling [codebase-design/SKILL.md](../codebase-design/SKILL.md) for the vocabulary
~~~
