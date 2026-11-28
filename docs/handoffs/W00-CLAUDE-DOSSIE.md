# Handoff — Onda 00: consolidação do Dossiê

- **Data:** 28/11/2026
- **Agente:** Claude Code, papel de arquitetura e documentação técnica
- **Ramo e worktree:** `projeto/dossie-v2` em `2-ramos/projeto/dossie-v2`, criado com `New-PizzaWorktree` a partir de `origin/main` em `4457c4c`
- **Destinatários:** Codex e Gemini (Antigravity), para revisão; mantenedor, para as decisões da §5
- **Entrega principal:** [DOSSIE.md](../DOSSIE.md)

## 1. O que foi feito

1. Li AGENTS.md, CLAUDE.md, PIZZA-PROJETO (o Dossiê original em texto), SPECS, ROADMAP, PORTABILIDADE, o índice e os ADRs citados, o índice das pranchas, a listagem do canvas original do Claude Design e as pranchas 5B-1 e 5B-3.
2. Li os rascunhos da Onda 00 do Antigravity (DOSSIE, STATUS, rascunho do ADR de migração e handoff W00), o plano `masterplan-onda00-plano.md` e o walkthrough.
3. Li a revisão independente do Codex em `3-validacao/revisao-onda-00-20261128/`.
4. Conferi no código e nos artefatos de `4457c4c` e do candidato `1a86765` cada afirmação do rascunho anterior marcada como verificada.
5. Reescrevi `docs/DOSSIE.md` com a classificação VERIFIED, PROPOSED, ASSUMPTION, BLOCKED e DEPRECATED, com a fonte em cada linha.

Não houve código de produção, mudança de ADR, mudança nas SPECS, merge, publicação de refs nem instalação de ferramentas. Os arquivos não rastreados do Antigravity no checkout `1-main` ficaram intactos.

## 2. Arquivos

| Arquivo | Ação |
| --- | --- |
| `docs/DOSSIE.md` | Novo neste ramo. Substitui o rascunho não rastreado do Antigravity |
| `docs/handoffs/W00-CLAUDE-DOSSIE.md` | Este relatório |

`docs/STATUS.md` e o rascunho do ADR de migração não entraram neste ramo. São trabalho do Antigravity e dependem das decisões da §5.

## 3. Principais correções ao rascunho anterior

| Afirmação do rascunho | Achado | Evidência |
| --- | --- | --- |
| "122 Pull Requests integrados" | O maior integrado é o #119 | `gh pr list`, `git log` |
| `Pizza.App.exe` com Direct2D | O executável é `Pizza.exe`, desenhado em GDI+ (ADR-023) | `Pizza.App.csproj`, ADR-023 |
| Brotinho "sem dependência de runtimes externos" | `Pizza.Worker` e `Pizza.Docs` são framework-dependent e pedem .NET 10 | `Pizza.Worker.runtimeconfig.json` no pacote `1a86765`, sem `coreclr.dll` nem `hostfxr.dll` |
| Temporários em "diretórios com GUIDs" | Arquivo oculto `.~pizza-<hex>.tmp` na pasta de destino; GUID só no `Pizza.Docs` | `OutputNaming.cs:47` |
| Teto de 2 GB "por arquivo gerado" | 2 GiB por conversão, somando os arquivos finais | ADR-036, SPECS SEC-40 adendo |
| Seis temas com hexadecimais, alto contraste e teclado como verificados | Paletas e alto contraste são propostas (5B-3, 5B-1) sem código; os hexadecimais não batem com a prancha | Canvas, busca em `src/` |
| Manifestos `packaging/*.json` verificados | Não existem em `4457c4c`; estão no #122 | Árvore do SHA |
| Jumbo com "DOCX, XLSX, PPTX, ODT, RTF → PDF" verificado | Existe `document.pdf` pelo motor; a lista por formato é plano (ADR-039) | `ConverterCatalog.cs` |
| ADR de migração "aprovado" | Sem registro de aprovação; número 001 ocupado; fora da cascata | `2-decisoes/001-…`, PORTABILIDADE |

Itens que faltavam e foram incluídos: Desfazer, oferta de bitrate, JPEG XL, DOCX → Markdown, PDF → Texto, menus móveis, MotW, FR-09, SEC-29, tempo ativo no prazo, a lista de itens `[DEPRECATED]` da PIZZA-PROJETO e as 16 pranchas do canvas sem exportação no repositório.

## 4. Decisões propostas (nenhuma aplicada)

1. Renumerar o ADR de migração para o próximo número livre e movê-lo para `2-decisoes/` com status "Proposta".
2. Antes da Onda 01, decidir em ADR o orçamento de memória do residente (NFR-01 × 150 MB da WebView2).
3. Fazer da Onda 01 uma fatia vertical única, medida contra o legado no mesmo host, antes de criar a estrutura de crates.
4. Decidir o pré-requisito do runtime .NET 10 antes do piloto do Brotinho, independentemente da migração.
5. Revisar no #122 a retirada de `minidump_upload.exe`, `updater.exe` e `update_service.exe` do motor empacotado.
6. Exportar as 16 pranchas que faltam para `3-design/dossie/`.
7. Limpar contradições internas das SPECS: SEC-46 × ADR-017 e o ADR-027 duplicado.

## 5. Pendências por destinatário

### Codex

- Revisar o DOSSIE contra a sua revisão da Onda 00, em especial as linhas que citam o seu relatório (R-02, R-03, R-04, C-09, C-10).
- Confirmar se o resultado 1.289/1 no SHA da tag deve aparecer no STATUS no lugar dos números agregados.
- Conferir a lista por formato do Jumbo contra os testes do #113 e do #122, quando estiverem no mesmo SHA.

### Gemini (Antigravity)

- Atualizar `docs/STATUS.md` com a proveniência por SHA e sem marcar a migração como aprovada.
- Corrigir o rascunho do ADR (número, local, status e autoria) ou retirá-lo até a decisão do mantenedor.
- Corrigir a orientação de minidumps na skill `sentry-observability` antes de incorporá-la (PRIV-05, ADR-032).
- Indicar a fonte dos hexadecimais das paletas e dos sabores técnicos do Jumbo. Se vierem do Masterplan V2.0, anexar o documento ao repositório ou ao cofre para que os outros agentes possam lê-lo.

### Mantenedor

As oito decisões da §13 do DOSSIE. As mais urgentes são o runtime .NET 10 (bloqueia o piloto) e o estado real da migração (bloqueia a Onda 01).

## 6. Verificação

- `DocsLinksTests` no ramo, depois do commit: resultado registrado na mensagem do commit e no PR.
- O conteúdo factual foi conferido pelas fontes da §14 do DOSSIE. Não reexecutei a suíte completa; os números de testes no SHA da tag vêm da revisão do Codex.
- Não verificado: o documento Masterplan V2.0 original, a lista completa de pranchas uma a uma, a conferência dos tokens visuais contra o `DiscRenderer` e o comportamento de alto contraste no app em execução.
