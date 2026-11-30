# Onda 00 — Registro de lacunas documentais e decisões pendentes

**Data** 28/11/2026 · **Base** `4457c4c` · **Mantido por** Claude Code · **Referência** [Dossiê do Projeto](../DOSSIE.md)

Este registro lista o que falta documentar e o que só o mantenedor pode decidir. Cada item tem dono sugerido, fonte e critério de fechamento. Um item só sai daqui com a evidência indicada. Os IDs `M-` e `R-` são os do Dossiê, §21 e §22.

## 1. Decisões que exigem aprovação do mantenedor

| ID | Decisão | Opções | Recomendação | Bloqueia | Fontes |
| --- | --- | --- | --- | --- | --- |
| D-01 | Migrar para Rust + Tauri v2 | (a) aprovar a migração; (b) aprovar só a Onda 01 como estudo, sem compromisso de migrar; (c) adiar até o Brotinho 1.0 no legado | **Decidido em 28/11/2026 pelo mantenedor: (b).** Resposta registrada: "Sim, só estudo". A Onda 01 pode ser planejada como estudo medido; a migração continua não aprovada, nenhum ADR vigente muda e o início da Onda 01 ainda depende de autorização própria | Migração (continua bloqueada); Onda 01 liberada para planejamento | M-01, M-03, M-11; PORTABILIDADE; rascunho do ADR |
| D-02 | O Brotinho 1.0 sai no legado .NET antes da migração? | (a) sim, piloto em dezembro e migração depois; (b) não, o Brotinho 1.0 só na Onda 08 | **(a)**: o legado tem candidato, CI verde e critérios escritos; a Onda 08 está a pelo menos sete ondas | Ordem das ondas, piloto | M-09; BROTINHO-LANCAMENTO; #120, #121 |
| D-03 | Runtime .NET 10 no Worker e no Docs | (a) publicar self-contained; (b) NativeAOT no Worker e no Docs; (c) declarar o pré-requisito no instalador | **Decidido em 28/11/2026 pelo mantenedor: (b)**, "Aprovo o ADR-043", com (a) como retorno previsto. Implementação pendente. Base da decisão no [ADR-043](../2-decisoes/043-worker-e-docs-nativeaot.md). Medido em 28/11/2026: +7,1 MiB no AOT contra +76,7 MiB no self-contained; os dois publicam sem aviso IL; integração com os binários AOT: 116/116 fora do Docs e `DocumentTests` 9/9. Em 28/11/2026 o mantenedor definiu os critérios (abertura frequente, sem reflexão dinâmica, fumaça sem .NET) com retorno para self-contained; os três foram atendidos, o último no Windows Sandbox sem .NET e sem rede (AOT e self-contained 11/11; framework-dependent não abre). Depois da mudança do workflow, falta a mesma fumaça no artefato do CI. Hoje o pré-requisito está declarado como limitação da prévia em INSTALACAO e USO | Piloto do Brotinho | R-06; `Pizza.Worker.runtimeconfig.json` em `1a86765` |
| D-04 | Orçamento de memória do residente numa nova arquitetura | Manter NFR-01 (< 20 MB) ou definir nova meta por ADR, medida como memória privada da árvore de processos | Manter o NFR-01 como critério de aceite da Onda 01 até haver medição | Onda 01 | M-02; NFR-01; FASE-5 |
| D-05 | Sabores profissionais | (a) o Jumbo vira edição por profissão; (b) sabores como cartuchos opcionais; (c) fora do v1.x | **(c)** até existirem casos de uso, requisitos e ameaças (G-04 a G-06) | Ondas 09 a 11 | M-07; §5 do Dossiê |
| D-06 | Número e local do ADR de migração | Próximo número livre em `2-decisoes/` (042 está reservado ao #105 e 043 ao runtime; a migração fica com 044), status "Proposta" | Renumerar e mover; remover a autoria coletiva e o "aprovado" | Qualquer referência ao ADR | M-10; `2-decisoes/001-gesto-ctrl-arrastar.md` |
| D-07 | Publicar e proteger a tag `legado/dotnet-baseline-4457c4c` e a branch `archive/dotnet-legado` | (a) publicar no `origin` e proteger; (b) manter local | **(a)**, porque o rollback não pode depender de uma máquina | Fechar a Onda 00 | R-08; revisão do Codex |
| D-08 | Nome da edição completa | "Jumbo" (ADR-034) ou "Família" (QA de 23/11) | Manter "Jumbo" até decisão escrita | Pacotes e textos | `3-validacao/peso-jumbo-20261123` |
| D-09 | Leitura da área de transferência na Onda 05 | Remover do plano ou especificar com ADR e requisito `PRIV-` | Remover até haver caso de uso | Onda 05 | M-05; SPECS §3 |
| D-10 | Cartuchos WASM | Fora do v1.x ou ADR com modelo de ameaças, assinatura, origem e limites | Fora até o ADR | Onda 08 | M-06; SEC-26; ADR-019 |
| D-11 | Retirar `minidump_upload.exe`, `updater.exe` e `update_service.exe` do motor do Jumbo | Retirar e testar o motor, ou manter com justificativa no SBOM | Retirar, com prova de que a conversão não muda | #122 | R-05 |
| D-12 | Onde mora o Dossiê | `docs/DOSSIE.md` como porta de entrada ou dentro da cascata | Manter em `docs/DOSSIE.md` e citar a exceção no mapa da documentação (feito no #126) | — | AGENTS.md 5S |
| D-13 | ADR-042 vidro líquido e aba Web no lançamento | Já pendentes antes da Onda 00 | — | Fase 4d, v1.x | #105; worktree `aba-web` |
| D-14 | Pizza Global e Pizza Privacy & Compliance (direção estratégica) | Aprovar, ajustar ou adiar a direção proposta em `W00-GLOBAL-E-PRIVACIDADE.md` e revisada em `W00-CLAUDE-REVISAO-PRIVACIDADE-COMPLIANCE.md` | **Aprovado em 30/11/2026 pelo proprietário, só para planejamento estratégico.** Global: (1) camada comum a Brotinho e Jumbo; (2) no mínimo 15 idiomas planejados, com pt-BR e pt-PT obrigatórios; (3) pacotes de idioma declarativos, assinados e usáveis offline; (4) idioma da interface, formato regional, jurisdição e parâmetros técnicos de conversão independentes. Privacy & Compliance: (5) camada comum às duas edições; (6) histórico de conversões, telemetria e envio automático de relatórios de falha desligados por padrão; (7) retenção personalizada nas duas edições; (8) suspensão local da limpeza no Brotinho; (9) governança corporativa avançada só no Jumbo. Engenharia: (10) contratos independentes da decisão sobre Rust; (11) testes de segurança e de preservação dos originais como gates obrigatórios de lançamento. **Não autoriza:** implementação, migração, escolha definitiva de bibliotecas ou algoritmos, merge de PR, avanço ou encerramento de onda, declaração de conformidade jurídica. Os relatórios do DeepSeek e do Gemini são insumos sujeitos a revisão arquitetural, de engenharia e jurídica | Implementação (bloqueada até ADRs 045–049 aprovados); nenhuma onda muda | `W00-GLOBAL-E-PRIVACIDADE.md`; `W00-CLAUDE-REVISAO-PRIVACIDADE-COMPLIANCE.md` §11 (ramo `revisao/onda-00-integracao`); SPECS PRIV-02, PRIV-05, PRIV-14, NFR-07 |

## 2. Lacunas documentais

| ID | Lacuna | Dono sugerido | Fechamento |
| --- | --- | --- | --- |
| G-01 | O documento Masterplan V2.0 original não está no repositório nem no cofre; só existe o plano derivado do Antigravity | Mantenedor ou Antigravity | Anexar o original em `docs/` ou no cofre, com data e versão |
| G-02 | O rascunho do ADR de migração está fora da cascata, com número ocupado e status incorreto | Antigravity | D-06 aplicado por PR |
| G-03 | `STATUS.md` soma resultados de SHAs diferentes | Antigravity, com revisão do Codex | Uma linha por evidência com SHA, edição, comando e motor |
| G-04 | Sabores sem caso de uso, entrada, saída e tolerância de erro | Mantenedor | Requisitos `FR-` por sabor |
| G-05 | Sabores sem modelo de ameaças (segredos em `.env`/`.rsc`, arquivos que comandam máquinas) | Claude | Linhas novas na SPECS §4.3 |
| G-06 | Sobreposição entre Infra & Dev e a aba Web | Mantenedor | Uma só casa decidida |
| G-07 | NFR-05 (PDF) nunca medido; NFR-04 só com imagem sintética | Antigravity | Medição registrada na FASE-5 ou FASE-6 com SHA |
| G-08 | 16 pranchas do canvas sem exportação: 4D-1, 4D-2, 5B-1, 5B-2, 5B-3, 6A-1 a 6A-3, 6B-1, AU-1 a AU-5, MOV-1 | Claude | PNGs em `3-design/dossie/` e entradas no README |
| G-09 | SPECS com requisitos substituídos ainda no corpo: SEC-46 (500 arquivos) × ADR-017; FR-50 com itens removidos; SEC-61/65/66 removidos pelo ADR-019 | Claude | Marcar "substituído por" no próprio requisito |
| G-10 | O papel do Codex não está no AGENTS.md | Mantenedor, via #107 | AGENTS.md atualizado |
| G-11 | Os rascunhos da Onda 00 foram escritos direto no checkout `1-main`, sem ramo | Antigravity | Mover para um ramo próprio ou descartar depois da integração do #126 |
| G-12 | `docs/handoffs/` não faz parte da cascata 5S | Mantenedor | Aceitar a pasta ou movê-la para `4-entrega/` |
| G-13 | Dois arquivos com o número ADR-027 | Claude | Um deles marcado como substituído |
| G-14 | Tokens visuais espalhados pelo código, sem arquivo de tokens | Claude | Tabela de tokens conferida contra o `DiscRenderer` |
| G-15 | Fases 6 a 9 do legado sem lugar no plano de ondas | Mantenedor | D-02 decidido e refletido no STATUS |
| G-16 | Acessibilidade sem auditoria registrada (teclado, leitor de tela, contraste sobre o vidro, alvos abaixo de 44 px no tamanho padrão) | Claude com `design:accessibility-review` | Relatório em `6-seguranca/` ou `4-entrega/` |
| G-17 | Fidelidade do Jumbo por formato (`.doc`, `.xls`, `.ppt`, `.odp` e outros) sem matriz executada | Codex (#118) | Matriz com resultado por formato |
| G-18 | A skill `sentry-observability` admite minidumps | Antigravity | Orientação corrigida antes de entrar no repositório |
| G-19 | O registro D-14 cita o relatório do Gemini Pro Desktop **V3**; a revisão arquitetural cobriu o texto **V2.0** colado em 30/11/2026. O texto do DeepSeek sobre i18n também não está no repositório. **30/11/2026, micro-entrega G-19:** pedida a comparação com o V3 e o DeepSeek, mas nenhum dos dois foi anexado nem encontrado em disco; nenhuma diferença foi classificada. Os 11 requisitos de D-14 e a §10 da revisão (V2.0) continuam valendo sem mudança | Mantenedor | Anexar os textos V3 e DeepSeek (colar na conversa ou salvar em `docs/handoffs/`) e então classificar só as diferenças contra a §10 |

## 3. Como atualizar este registro

Fechar um item exige o link da evidência (commit, PR, relatório com SHA). Decisão do mantenedor fica registrada no ADR correspondente ou, se não houver ADR, no próprio item, com data e as palavras dele. Itens novos recebem o próximo número da série.
