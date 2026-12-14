---
name: handoff
description: "Transferência manual controlada entre agentes Pizza: contexto verificável, escopo, evidências, bloqueios, dono e autorização; não transfere ownership automaticamente."
---
# Handoff — Pizza
Adaptada de Matt Pocock, `skills/productivity/handoff`, versão dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf (MIT).

## Preparo
- Identificar quem entrega, quem recebe, PO, tarefa, worktree/branch e estado na data da coleta.
- Apontar para arquivos/commits/ADRs/relatórios existentes, não duplicar conteúdo privado.
- Anotar hashes relevantes, evidências PASS/FAIL/NV, bloqueadores, conflitos de writer, trabalho proibido e próximos critérios de aceite.
- Se referências não estiverem acessíveis ao destinatário, marcar **NV** e fornecer material sanitizado autorizado; não instruir busca indiscriminada em sessões privadas.

## Contrato de transferência
1. Estado de origem verificado, não presumido; a transferência não libera gate.
2. Escopo autorizado e permissões explícitas; P0 BLOCKED, Shield V2.0 e decisão do PO prevalecem.
3. Identificar responsável atual e destinatário proposto; **aceite explícito do sucessor** é necessário para assumir autoria/escrita.
4. Não inferir posse de lock/lease, concluir merge, editar CANAL, apagar arquivos ou encerrar agente a partir do handoff.
5. Entregar resumo curto + pointers com instante de validade, hash/ID, evidências, NV e ação que depende do PO.

Formato: contexto; objetivo; estado verificado; mudanças feitas; invariantes; riscos; tarefas remanescentes; evidências; autorizações; destinatário e aceite.

Origem: `skills/productivity/handoff/SKILL.md`; licença em `../MATT-POCOCK-LICENSE.md`.
