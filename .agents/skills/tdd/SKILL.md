---
name: tdd
description: "TDD para mudanças autorizadas no Pizza: testes de comportamento, falha antes da implementação, fatias verticais e evidências independentes. Não usar para iniciar trabalho bloqueado pelo P0."
---
# TDD — Pizza
Adaptada de Matt Pocock, `skills/engineering/tdd`, versão dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf (MIT).

## Entrada e gate
1. Verificar a autorização do PO e as regras `.agents/rules/`, Security Shield V2.0, ADRs e gates ativos. **Se P0 BLOCKED impedir a mudança, produzir somente proposta de testes; não escrever nem executar código.**
2. Identificar requisito verificável, interface pública de observação (*seam*) e critério de falha. A escolha do seam pertence à especificação aprovada; não inventar interfaces nem expandir escopo.
3. Distinguir testes de comportamento do Pizza dos testes do verificador P0, cujos gates H1–H4 e exigência de autoria/revisão independente prevalecem.

## Ciclo por fatia vertical
1. Registrar **RED**: teste que efetivamente falha para o comportamento ausente ou bug reproduzido, com resultado esperado independente da implementação.
2. Registrar **GREEN**: a menor alteração autorizada que satisfaz esse único teste.
3. Repetir para o próximo comportamento. Refatoração substantiva somente em etapa de revisão autorizada, com testes verdes.
4. Executar testes isolados, integração e regressão relevantes; verificar preservação de arquivos originais, privacidade, limites de recursos e operação offline.
5. Entregar evidências: comando/ambiente, resultado RED/GREEN, teste regressivo, lacunas NV, impacto, rollback e arquivos alterados. Não declarar PASS a partir de mocks.

## Qualidade
- Preferir interfaces públicas, efeitos observáveis e fixtures sintéticas.
- Evitar testes tautológicos, mocks de colaboradores internos, snapshots criados pelo mesmo algoritmo e testes acoplados à implementação.
- Cobrir caminho feliz, falhas seguras, cancelamento, entradas hostis, intermitência e limites proporcionais ao risco.
- Em recuperação/cripto/Git, usar vetores independentes e testes negativos; nunca tratar TDD como substituto da revisão independente.
- Não executar comandos destrutivos, mutações Git, backup real, downloads ou exposição de segredos sem autorização específica.

Referências originais: `tdd/SKILL.md`, `tdd/tests.md`, `tdd/mocking.md` no repositório Matt Pocock. Licença em `../MATT-POCOCK-LICENSE.md`.
