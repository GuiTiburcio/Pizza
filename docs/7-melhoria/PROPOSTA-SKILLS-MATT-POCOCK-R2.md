# Proposta de skills Matt Pocock — R2 (PR #146)

**DRAFT / NÃO HOMOLOGADO / P0 BLOCKED.** Fonte: `mattpocock/skills@dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf`. Base R1: `f1ee4d1db1ceceb7f2a96c17b8d6b70a9085d9e2`. Relatório de referência: Antigravity, “Relatório de Auditoria Independente — PR #146”, achados 1–8. Nenhum conteúdo privado do relatório foi copiado.

## Seleção

1. tdd
2. code-review
3. diagnosing-bugs
4. codebase-design
5. handoff
6. writing-for-agents

Prototype: removida da branch de proposta nesta R2 (somente a adição R1); permanece candidata estratégica, sem execução. Domain Modeling: candidata futura, não incluída. Mantidos fora implement, implement-spec, to-spec, to-tickets, triage, research, setup-matt-pocock-skills, git-guardrails-claude-code e grill-me (override local). Não importados scripts upstream nem agents/openai.yaml; portabilidade será homologada.

## Registro de adaptações

O texto técnico upstream foi preservado em inglês onde compatível. Cada skill tem LICENSE integral e ORIGIN.md com os trechos original → adaptado → motivo, numerados. O registro é histórico, não operacional. Os motivos abaixo citam as regras existentes na base remota e a autorização PO R2, não novas políticas.

| Original | Adaptado | Motivo / regra |
|---|---|---|
| Upstream sem precedência Pizza | Bloco curto em cada SKILL.md; leitura explícita das regras locais, gates, licença e autoria | PO R2; AGENTS.md Bloco de Precedência; CLAUDE.md §5; seguranca-pizza.md; build-offline.md |
| TDD: Skill tool, confirmação com usuário, ciclo genérico | Consulta local; seams aprovados pelo PO, TST-*, fixtures sintéticas e gates; H1–H4 independentes | AGENTS.md §8 do Bloco de Precedência; CLAUDE.md §§1–4; PO R2 e P0 |
| Code Review: dois subagentes paralelos, tracker, diff genérico | Duas passagens separadas, mesma evidência fixa; spec local; preflight sem fetch ou escrita; independência real não presumida | PO R2 sem subagentes/rede; AGENTS.md; CLAUDE.md §§3–5 |
| Diagnosing Bugs: captura de traces reais, env vars, HTTP, script HITL, bisect, stress, cleanup | Fixtures sintéticas, IPC local, observações allowlisted, HITL.md, snapshots isolados, limites, limpeza somente autorizada | CLAUDE.md §5 SEC-05/20/31 e PRIV-16; seguranca-pizza.md; PO R2 |
| Diagnosing Bugs: 3–5 hipóteses, continuar sem usuário, fix e publicação | Preservar ranking e falsificabilidade, exceção justificada; probes e fix só autorizados; evidência e handoff sem publicação automática | AGENTS.md Bloco de Precedência §§4–6; CLAUDE.md §§1–4; PO R2 |
| Codebase Design: vocabulário absoluto, dois adapters, deepening e substituição de testes | Vocabulário técnico preservado; isolamento obrigatório prevalece; alternativas e substituições propostas com cobertura e autorização | CLAUDE.md §§2–5, SEC-20; PO R2 |
| Design It Twice: 3+ subagentes | 3+ alternativas em passagens distintas, sem delegação; não alegar independência | PO R2 sem subagentes |
| Handoff: arquivo em TEMP, URL, Skill tool | Chat sanitizado por padrão; arquivo protegido só autorizado; pointers locais, hashes, aceite explícito; invocação pelo PO | PRIV-16, seguranca-pizza.md; tarefa-worktree; PO R2 |
| Writing for Agents: execução para provar no-op, dispatch, metadados de invocação | Testes sintéticos autorizados; sem dispatch; metadados dependem de cliente; guardrails obrigatórios | AGENTS.md; CLAUDE.md §5; PO R2 |
| R1: referências soltas e acrônimos sem fonte | Auxiliares locais, LICENSE/ORIGIN por pasta; este registro em docs; retirar PEC/PCG/EAG/PVR e Orbit/Workspace das skills operacionais | AGENTS.md Organização (5S); auditoria A1/A3/A5; PO R2 |

## Matriz de resolução (pré-revalidação)

| Achado | Severidade | Estado | Arquivo / evidência | Limitação |
|---|---|---|---|---|
| A1 referências TDD | Alta | Resolvido | tdd/SKILL.md L20, tests.md e mocking.md | Teste runtime NV |
| A2 destino handoff | Alta | Resolvido | handoff/SKILL.md L12–22 | Runtime NV |
| A3 layout/espelho | Alta | Parcial | LICENSE/ORIGIN.md por pasta; registro em docs; sem arquivos soltos novos | Descoberta e espelho .claude NV |
| A4 mecanismos técnicos | Média | Resolvido documentalmente | tdd L22–43; code-review L36–90; diagnosing-bugs L22–142; codebase-design L14–118; writing-for-agents L14–85 e auxiliares | Passes sem subagentes não equivalem a independência; HITL sem script |
| A5 acrônimos | Média | Resolvido | codebase-design upstream; prototype removida | Nenhuma decisão de arquitetura nova |
| A6 duplicação | Média | Resolvido documentalmente | Bloco curto por skill; salvaguardas específicas; regras globais intactas | always_on e custo real de contexto NV |
| A7 fetch | Baixa | Resolvido | code-review/SKILL.md L23 | Teste de comportamento NV |
| A8 divergência local/remoto | Baixa | Não resolvido | Nenhum fetch/rebase/merge ou alteração local | Reconciliação e sobreposição das skills untracked dependem de P0 PASS e PO |

## Homologação futura

Após P0 PASS e autorização específica: descoberta, frontmatter, links offline, precedência e cenários sintéticos de não escrita/não rede; avaliar .claude/skills sem duplicação descontrolada; inventariar skills locais e conciliar base. Fonte proposta em .agents/skills. Nenhuma aprovação de merge. A revisão documental não prova comportamento de agentes ou segurança de execução. A regra de precedência não é mecanismo de contenção técnica. Se o agente não dispõe de entradas/ferramentas offline, o resultado é NV; não baixar dependências.

A R2 não modifica AGENTS.md, CLAUDE.md, regras, P0, CANAL, MASTERPLAN, código ou skills preexistentes. Nenhum recurso remoto é requisito de execução; a referência upstream é apenas proveniência.

## R2.1 — deliberação PO D1–D7 e correções N1–N4

Base imutável R2: `ca5d3217996ea61d8881a509890162a0c04df592`. Relatório de referência: Antigravity, “Relatório de Revalidação Independente R2 — PR #146 (Skills de Matt Pocock)”, veredito ACCEPT WITH CONDITIONS. O registro e a matriz R2 acima são históricos; a atualização abaixo não constitui aceite independente da R2.1.

| Achado | Severidade | Correção R2.1 | Evidência na R2.1 | Estado |
|---|---|---|---|---|
| N1 | Baixa | Restaurar negrito/frase upstream; separar orientação Pizza | tdd/SKILL.md L43–44 | Corrigido pelo autor; revalidação pendente |
| N2 | Baixa | Link relativo para a skill irmã | tdd/SKILL.md L30 | Corrigido pelo autor; revalidação pendente |
| N3 | Baixa | Substituir resíduo de subagentes por not mid-review | code-review/SKILL.md L25 | Corrigido pelo autor; revalidação pendente |
| N4 | Baixa | Rótulos Pass 1–4; restrições preservadas | codebase-design/DESIGN-IT-TWICE.md L23–26 | Corrigido pelo autor; revalidação pendente |

Rastreabilidade exata antes → depois → motivo: apêndices R2.1 dos ORIGIN.md de tdd, code-review e codebase-design.

A1: correção de N1/N2 proposta para encerrar a ressalva; A4: correção de N3/N4 proposta para encerrar as ressalvas. A6: PO D3 aprovou manter o bloco Pizza precedence individual, inalterado nas seis skills, como exceção justificada de guardrail multicliente. A autoridade normativa continua centralizada no Security Shield V2.0 e regras locais; a declaração de precedência repetida evita depender de carregamento automático não homologado. Custo real de contexto e comportamento dos clientes continuam NV; reavaliar durante homologação. A6 não é homologação nem aceite independente. A3 permanece parcial e A8 não resolvido; A2, A5 e A7 mantêm o estado documental da R2.

D1–D7: relatório acolhido; escopo N1–N4 e rastreabilidade; guardrails preservados; A3/A8 pendentes; seis skills sem ampliação; revalidação pontual independente; PR Draft sem merge ou integração local. P0 BLOCKED. Nenhuma alteração em main, worktrees locais, regras, licenças, código, P0, CANAL ou MASTERPLAN. Homologação operacional depende de P0 PASS e autorização específica do PO.
