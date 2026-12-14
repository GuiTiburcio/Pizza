---
name: codebase-design
description: "Avaliar limites, interfaces e módulos profundos no Pizza (.NET legado e Rust/Tauri futuro), evitando abstrações e dependências sem valor."
---
# Codebase Design — Pizza
Adaptada de Matt Pocock, `skills/engineering/codebase-design`, versão dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf (MIT).

## Critérios
**Módulo:** unidade com interface e implementação.
**Interface:** contrato, invariantes, sequência de chamadas, erros, configuração e custo.
**Seam:** fronteira onde um comportamento pode ser observado e testado independentemente.
**Módulo profundo:** muita utilidade atrás de uma interface pequena; preferir profundidade à proliferação de adaptadores.

1. Ler o problema, contratos existentes, ADRs, PEC/PCG/EAG, Shield V2.0 e mapa legado/migração autorizado.
2. Localizar duplicações de responsabilidade, interfaces rasas, estados redundantes, caminhos de falha e dependências não necessárias.
3. Propor **alternativa mínima** e **alternativa mais estruturada**, cada uma com superfície pública, custo, risco, migração, evidência e reversibilidade.
4. Registrar testes no seam, plano de rollback, impacto no Brotinho/Jumbo e complexidade operacional.
5. Não reinterpretar planejamento Rust/Tauri como autorização para migração, instalação, novo processo, banco de dados ou reescrita.
6. Aplicar o princípio PCG/PVR: nenhum módulo, preview, template ou feature entra sem dor identificável e benefício verificável.

Saída: diagnóstico, desenho comparativo, trade-offs e decisão pendente do PO. Sem mudanças por padrão; respeitar gates de implementação.

Origem: `skills/engineering/codebase-design/SKILL.md`; licença em `../MATT-POCOCK-LICENSE.md`.
