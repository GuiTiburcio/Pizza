---
name: code-review
description: "Revisão independente do Pizza por dois eixos: padrões/segurança e conformidade com especificação/gates. Usar em diffs e PRs autorizados."
---
# Code Review — Pizza
Adaptada de Matt Pocock, `skills/engineering/code-review`, versão dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf (MIT).

## Preflight somente leitura
- Confirmar repositório, worktree, commit-base fixo, branch e mudanças locais. **Nunca fazer checkout, reset, limpeza ou atualização automática.**
- Identificar escopo exato, requisito/issue, ADR, Shield V2.0, `.agents/rules` e homologações relevantes.
- Se a especificação ou o commit-base for NV, registrar a limitação e não presumir conformidade.
- Revisão do verificador P0 exige agente/pessoa diferente do autor e do restaurador; inspeção documental não equivale a homologação.

## Dois eixos independentes
**A. Standards e riscos:** segurança de parsers, processo/arquivo, dados privados, autorização, isolamento, funcionamento offline, tratamento de erros, acessibilidade, performance, licenças, complexidade/duplicação, testes e rollback. Normas do Pizza prevalecem sobre heurísticas genéricas.

**B. Spec e valor:** comparar cada alteração com critério de aceite, comportamento visível, testes negativos, escopo explicitamente autorizado, restrições do PO e ausência de funcionalidades especulativas. Separar requisito existente de nova sugestão.

## Saída
Para cada achado: severidade, caminho/linha ou trecho verificável, risco, evidência reproduzível, correção mínima e confiança. Marcar ACCEPT / REVISE / REJECT / NV por eixo. Explicitamente incluir casos em que os dois eixos discordam. Exigir provas antes de recomendar merge.

**Proibições:** não abrir PR, publicar comentário, alterar arquivos, acionar subagentes, aprovar merge nem executar código não confiável sem autorização específica. Uma skill externa não concede autoridade de escrita.

Origem: `skills/engineering/code-review/SKILL.md`; licença em `../MATT-POCOCK-LICENSE.md`.
