# Handoff — Onda 00: encerramento da consolidação do Dossiê

- **Data:** 28/11/2026
- **Agente:** Claude Code, arquitetura e documentação técnica
- **Worktree e ramo:** `2-ramos/projeto/dossie-v2`, ramo `projeto/dossie-v2`, criado com `New-PizzaWorktree` a partir de `origin/main` em `4457c4c`
- **PR:** #126, em rascunho, para revisão e integração pelo Codex
- **Entregas:** [Dossiê do Projeto](../DOSSIE.md) e [registro de lacunas e decisões](W00-REGISTRO-LACUNAS-DECISOES.md)
- **Fora do escopo, respeitado:** nenhum código de produção, nenhuma mudança de ADR ou das SPECS, nenhum início da Onda 01, nenhuma instalação de toolchain, nenhuma publicação de tag ou branch de preservação

## 1. Arquivos criados e modificados

| Arquivo | Ação | Commit |
| --- | --- | --- |
| `docs/DOSSIE.md` | Criado (versão 2.1) e ampliado (versão 2.2) | `865c449`, `d216857` |
| `docs/handoffs/W00-REGISTRO-LACUNAS-DECISOES.md` | Criado | `d216857` |
| `docs/handoffs/W00-CLAUDE-DOSSIE.md` | Criado e reescrito como relatório final | `865c449` e o commit deste handoff |
| `docs/README.md` | Uma frase que aponta para o Dossiê e para `handoffs/` | `865c449` |

Arquivos de outros agentes não foram tocados. Os rascunhos não rastreados do Antigravity no checkout `1-main` (`docs/DOSSIE.md`, `docs/STATUS.md`, `docs/adr/`, `docs/handoffs/W00-ANTIGRAVITY-ARQUEOLOGIA.md`, `docs/sitemap.md` e `docs/6-seguranca/CONFIGURACAO-E-ACESSO.md`) continuam lá. Ao integrar o #126, o `docs/DOSSIE.md` do ramo vai colidir com o rascunho não rastreado do `1-main`: quem integrar deve mover o rascunho antes do `git pull` (G-11).

## 2. Conhecimento recuperado

Cobertura dos 19 temas pedidos, com a seção do Dossiê:

| Tema | Seção | Estado da informação |
| --- | --- | --- |
| Visão do produto | §1 | Verificada; visão V2.0 como proposta |
| Pizza Brotinho | §3 | Verificada, com pacote medido |
| Pizza Jumbo | §4 | Verificada para o motor e o catálogo; pacote bloqueado em PRs |
| Sabores profissionais | §5 | Só proposta; fonte primária ausente |
| Regras de negócio do legado | §7 | Verificadas; 18 regras de paridade |
| Arquitetura atual | §8 | Verificada, com diagrama |
| Arquitetura pretendida | §9 | Proposta, com correspondência ao legado |
| Matriz de formatos | §6 | Entradas e saídas do catálogo verificadas |
| Design system | §12 | Verificado em parte; tokens sem conferência completa |
| Interface radial Liquid Glass | §10 | Geometria e tempos verificados no código |
| Gestos e atalhos | §11 | Verificados nas SPECS e ADRs |
| Temas e acessibilidade | §13 | Temas claro e escuro verificados; alto contraste e paletas propostos; acessibilidade sem auditoria |
| Segurança | §14 | Verificada no desenho; auditoria TST-28 pendente |
| Privacidade | §15 | Verificada; PRIV-05 com regressão observada |
| Performance | §16 | Medida na Fase 5; NFR-04 acima em PNG, WEBP e AVIF; NFR-05 sem medição |
| Extensibilidade | §17 | Catálogo verificado; cartuchos propostos |
| Distribuição | §18 | Prévias verificadas; instalador e assinatura bloqueados |
| Roadmap de 14 ondas | §19 | Proposto; relação com o vigente anotada |
| Governança multiagente | §20 | Verificada em AGENTS.md e GEMINI.md; papel do Codex ausente |

Fatos recuperados que estavam ausentes dos documentos de produto e de arquitetura: o Worker e o Docs exigem o runtime .NET 10 (`Pizza.Worker.runtimeconfig.json` no pacote `1a86765`, sem `coreclr.dll` e `hostfxr.dll`; só a INSTALACAO e o USO o citam, como limitação da prévia); o motor do Jumbo leva `minidump_upload.exe`, `updater.exe`, `update_service.exe` e um Python; 16 pranchas do canvas original nunca foram exportadas; a geometria do disco no código (`RadialMenu.cs:10-13`); as entradas do motor incluem formatos binários antigos (`.doc`, `.xls`, `.ppt`); os rascunhos da Onda 00 foram escritos fora de um worktree.

Correções ao rascunho do Antigravity: "122 PRs" (são 119); `Pizza.App.exe` e Direct2D (são `Pizza.exe` e GDI+); "sem runtimes externos"; temporários em pastas com GUID; teto "por arquivo"; paletas com hexadecimais sem fonte; alto contraste, teclado e manifestos dados como verificados; ADR "aprovado".

## 3. Decisões consolidadas

Decisões aprovadas e vigentes, registradas no Dossiê sem alteração: gesto Ctrl + arrastar (001), processos separados (002, hoje três), NativeAOT no residente (003, com GDI+ pelo 023), libvips (004), sem AGPL (005), saída ao lado (009), instalação por usuário (010), .NET 10 (011), GPL-3.0 (014), animações (015), sem hook de teclado (016), lote na v1.x (017), avisos próprios (018), simplificações do v1 (019), pipe sem nome (021), gerador de PDF próprio (022), AVIF e voltas (024), escolha por clique (025), Vídeo em aba própria (026), faixa de níveis e bolha (027), progresso real e pausa (029), régua (030), prévia pelo CI (031), sem dump (032), PDFium e QPDF (033), Brotinho e Jumbo (034), Áudio com Media Foundation (035), limites e metadados (036), menus móveis (037), pacote de saídas (038), formatos por pacote (039), JPEG XL (040), ALAC Apple (041). Nova nesta onda: Worker e Docs em NativeAOT (043), aceita em 28/11/2026, implementação pendente.

Consolidação editorial sem efeito de decisão: o Dossiê fica em `docs/DOSSIE.md` como porta de entrada, citado no mapa da documentação; o registro de lacunas fica em `docs/handoffs/`.

## 4. Decisões ainda pendentes

Treze itens no [registro](W00-REGISTRO-LACUNAS-DECISOES.md), §1. Os que bloqueiam o próximo passo:

1. **D-01** Migrar ou só estudar. **Decidido pelo mantenedor em 28/11/2026: a Onda 01 é só estudo** ("Sim, só estudo"). A migração continua não aprovada, e o início da Onda 01 precisa de autorização própria.
2. **D-02** Brotinho 1.0 no legado antes da migração. Recomendação: sim.
3. **D-03** Runtime .NET 10 no Worker e no Docs. Bloqueia o piloto. **Decidido pelo mantenedor em 28/11/2026: [ADR-043](../2-decisoes/043-worker-e-docs-nativeaot.md) aceito**, com Worker e Docs em NativeAOT e o self-contained como retorno previsto. As evidências: +7,1 MiB; integração 116/116 e `DocumentTests` 9/9 com os binários AOT; 11/11 conversões no Windows Sandbox sem .NET. A implementação fica para um PR próprio. Correção: o pré-requisito já estava declarado como limitação da prévia em INSTALACAO e USO.
4. **D-04** Orçamento de memória (NFR-01 × 150 MB da WebView2).
5. **D-06** Número e local do ADR de migração.
6. **D-07** Publicar e proteger as refs de preservação.

## 5. Riscos arquiteturais identificados

Catorze riscos na §22 do Dossiê. Os de gravidade alta:

| ID | Risco |
| --- | --- |
| R-01 | Reescrita decidida sem fatia vertical e sem orçamento de memória |
| R-02 | Dump observado no TST-20 em `4457c4c` (revisão do Codex) |
| R-03 | `Pizza.Docs` copia a entrada antes de conferir o tamanho (#113) |
| R-06 | Runtime .NET 10 exigido na estação |
| R-09 | Duas bases de código em paralelo dobram as correções de segurança |
| R-10 | O executor V2.0 perder o AppContainer por confiar só na segurança de memória do Rust |
| R-12 | Cartuchos WASM abrem distribuição de código de terceiros |
| R-13 | Parsers dos sabores tratam segredos e arquivos que comandam máquinas |

As 13 contradições com o Masterplan estão na §21 (M-01 a M-13). As mais graves: Rust e multiplataforma contra a PORTABILIDADE (M-01), memória (M-02), GDI+ contra WebView (M-03), troca dos conversores (M-04), área de transferência (M-05), cartuchos (M-06) e o Brotinho 1.0 só na Onda 08 (M-09).

## 6. Recomendações para a Onda 01

O mantenedor aprovou a Onda 01 como estudo em 28/11/2026 (D-01). Estas recomendações são o escopo proposto para esse estudo. Nada disso foi iniciado.

1. **Uma fatia vertical, não a estrutura inteira.** Ctrl + arraste do Explorer, disco com seis fatias, uma conversão de imagem num processo isolado e a saída ao lado do original. Sem Cargo workspace completo, CLI ou WASM nesta onda.
2. **Critérios de aceite herdados do legado**, medidos no mesmo host e com o mesmo método da FASE-5: NFR-01 (memória privada da árvore de processos), NFR-02, NFR-03 (mediana e pior caso, incluindo o primeiro gesto), NFR-04 na mesma imagem de 12 MP.
3. **Prova de isolamento pelo sistema:** o processo de conversão em AppContainer sem capabilities e Job Object, recebendo handles, com os testes equivalentes a SEC-20, SEC-22 e TST-10.
4. **Provas de invariantes:** drop nunca `MOVE` (SEC-05), sem hook de teclado (SEC-01), sem caminho no IPC (SEC-15), sem nome no log (PRIV-16), sem dump (PRIV-05, com a estação tendo `LocalDumps`).
5. **Vidro:** a cópia da tela atrás do menu fica só em memória e é zerada ao fechar (ADR-023), também dentro da WebView.
6. **Matriz de licenças** de Tauri, WebView2, crates e conversores, conferida contra GPL-3.0 e o ADR-005, antes de qualquer troca de motor.
7. **Resultado em ADR:** a Onda 01 termina com uma recomendação medida (seguir, ajustar ou parar), não com código para integrar à `main`.
8. **Pré-requisitos de ambiente** só depois da aprovação: toolchain Rust com target `x86_64-pc-windows-msvc`, instalada pelo mantenedor ou com avaliação de risco escrita.
9. **Em paralelo e fora da Onda 01:** fechar D-02 e D-03 para não atrasar o piloto do Brotinho no legado.

## 7. Commit e branch utilizados

- **Branch:** `projeto/dossie-v2`, publicada em `origin`.
- **Base:** `4457c4c2855f82da2f59d6756c8f9afbe5bfd11c` (`main`).
- **Commits:** `865c449` (primeira versão do Dossiê e do handoff), `d2168570578cb7e8a25a64bbcc944b07372e3c2f` (Dossiê 2.2 e registro), e o commit seguinte, que traz este relatório.
- **PR:** #126, rascunho. Na primeira versão, os checks "Build, testes e NativeAOT", "Análise estática (C#)" e "CodeQL" passaram.

## 8. Estado da documentação

| Documento | Estado |
| --- | --- |
| `docs/DOSSIE.md` | Pronto para revisão do Codex. Todos os itens com classe e fonte |
| Registro de lacunas e decisões | Pronto; 13 decisões e 18 lacunas abertas |
| SPECS e ADRs | Inalterados; G-09 e G-13 apontam limpezas futuras |
| `STATUS.md`, rascunho do ADR e handoff do Antigravity | Fora deste ramo; precisam de correção (G-02, G-03, G-11) |
| Teste de links | `DocsLinksTests` 1/1 aprovado na primeira versão; repetido antes deste commit, com o resultado na mensagem do commit |
| Não verificado nesta onda | O Masterplan V2.0 original; as pranchas uma a uma, além de 5B-1 e 5B-3; os tokens visuais contra o `DiscRenderer`; acessibilidade e alto contraste no app; os números de testes no SHA da tag, que vêm do Codex |

### Para o Codex, ao revisar e integrar

1. Conferir as linhas que citam a sua revisão (R-02, R-03, R-04, §16 e §20).
2. Conferir a §6 do Dossiê contra o catálogo e os testes do #118.
3. Antes de integrar, mover os rascunhos não rastreados do `1-main` que colidem com o `docs/DOSSIE.md` deste ramo.
4. Integrar só com CI verde e validação do mantenedor, como manda o AGENTS.md. O PR não muda comportamento, mas muda a porta de entrada da documentação.
