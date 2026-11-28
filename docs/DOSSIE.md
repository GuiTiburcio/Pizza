# Pizza — Dossiê do Projeto

**Versão** 2.1, consolidação de 28/11/2026 · **Base verificada** `main` em `4457c4c2855f82da2f59d6756c8f9afbe5bfd11c` · **Responsável pela consolidação** Claude Code, no papel de arquitetura e documentação · **Situação** proposta para revisão do mantenedor, do Codex e do Gemini.

Este dossiê junta a história do produto, o que está implementado, as regras que valem e o que está apenas proposto. Ele substitui o rascunho `docs/DOSSIE.md` deixado pelo Antigravity na Onda 00 (não rastreado na `main`) e corrige os pontos em que esse rascunho declarava como verificado algo sem evidência. Ele não substitui as fontes normativas:

- **Comportamento esperado:** [SPECS](1-produto/SPECS.md), em especial a §2.1 (emendas). Em conflito com este dossiê, valem as SPECS.
- **Decisões:** [ADRs em `2-decisoes/`](2-decisoes/README.md).
- **Planejamento histórico:** [PIZZA-PROJETO.md](1-produto/PIZZA-PROJETO.md), o Dossiê original em texto, e as [pranchas do Claude Design](3-design/dossie/README.md).

Nenhuma decisão arquitetural foi alterada nesta consolidação. Onde o texto diz "proposta", a decisão continua com o mantenedor.

---

## 0. Como ler as classificações

| Marca | Significado nesta consolidação |
| --- | --- |
| `[VERIFIED]` | Conferido nesta rodada no código ou nos artefatos do SHA indicado, ou em evidência reproduzível com SHA e comando registrados. A fonte está na mesma linha |
| `[PROPOSED]` | Registrado como proposta, prancha, ADR em "Proposta" ou plano sem aprovação formal do mantenedor |
| `[ASSUMPTION]` | Hipótese de trabalho sem medição ou sem fonte primária acessível |
| `[BLOCKED]` | Depende de algo externo ainda não resolvido: decisão do mantenedor, ferramenta ausente, PR aberto ou falha sem causa |
| `[DEPRECATED]` | Estava no planejamento ou em documento anterior e foi substituído por ADR ou emenda. Mantido aqui só para quem encontrar a referência antiga |

Quando a evidência vem de outro agente e não foi repetida por mim, a linha diz de quem ela veio. Uma evidência tem sempre um SHA. Resultados de SHAs diferentes não são somados.

---

## 1. Histórico

| Data | Marco | Classe |
| --- | --- | --- |
| 07–09/11/2026 | Especificação, entrevista de 19 decisões (Q1–Q19), pranchas do Claude Design e ADR-001 a ADR-014. Fonte: [PIZZA-PROJETO](1-produto/PIZZA-PROJETO.md), SPECS §2 | `[VERIFIED]` |
| 09/11/2026 | Repositório público, GPL-3.0 (ADR-014, que substitui o ADR-013) | `[VERIFIED]` |
| 10–11/11/2026 | Gesto com escolha por clique (ADR-025), vidro em GDI+ com desfoque próprio (ADR-023, que substitui o Direct2D/Acrylic do ADR-003), Fase 4 concluída e prévias 0.1.0/0.1.1 pelo CI (ADR-031) | `[VERIFIED]` |
| 12–14/11/2026 | Rota "quatro abas convertendo → auditoria → estética"; marco do Brotinho; separação Brotinho/Jumbo (ADR-034); Áudio antecipado com Media Foundation (ADR-035). Fonte: [ROADMAP](1-produto/ROADMAP.md) | `[VERIFIED]` |
| 20/11/2026 | Integrados Worker de reserva, Desfazer, JPEG XL (ADR-040), fatias por arquivo (ADR-039), menus móveis (ADR-037), DOCX → Markdown, PDF → Imagens e Texto | `[VERIFIED]` (histórico Git) |
| 22–23/11/2026 | ALAC pelo encoder de referência Apple (ADR-041, PRs #109 e #119), privacidade de PDF/DOCX (#111), cascata documental (#108/#110). A `main` fica em `4457c4c` | `[VERIFIED]` |
| 28/11/2026 | Onda 00 do Masterplan V2.0: tag anotada local `legado/dotnet-baseline-4457c4c` e branch local `archive/dotnet-legado`, ambas em `4457c4c`; rascunhos do Antigravity; revisão independente do Codex | `[VERIFIED]` (refs locais conferidas com `git tag -l` e `git branch --list`) |

**Correção ao rascunho anterior.** O rascunho dizia "122 Pull Requests integrados". O maior número integrado na `main` é o #119, e a numeração do GitHub é compartilhada entre Issues e PRs. O #120 ao #125 estão abertos. A frase foi removida. `[VERIFIED]` (`gh pr list` e `git log` em 28/11/2026)

---

## 2. Visão, problema e público

- `[VERIFIED]` **Problema:** converter um arquivo exige abrir um site ou um programa, subir o arquivo e baixar o resultado. É lento e manda documentos sensíveis para terceiros. Fonte: PIZZA-PROJETO §1.1.
- `[VERIFIED]` **Proposta:** a conversão acontece no gesto de arrastar, perto do arquivo, e o arquivo não sai do PC. Fonte: PIZZA-PROJETO §1.2.
- `[VERIFIED]` **Público vigente:** qualquer pessoa que usa Windows. "O público não é um setor." Escritórios com dados sensíveis (jurídico, saúde, RH, contabilidade, cartórios) ganham mais com o processamento local. Fonte: PIZZA-PROJETO §1.3 e SPECS §14.2 (CNJ).
- `[VERIFIED]` **Modelo:** gratuito, sem conta, sem chave e sem servidor de ativação (PRIV-01, ADR-014). As menções a venda, licença paga e "versão gratuita limitada" da PIZZA-PROJETO §1.5 e §10.4 estão `[DEPRECATED]`.
- `[PROPOSED]` **Sabores profissionais da edição Jumbo** (Topografia/CAD, Automação Industrial IEC 61131-3 e PLCopen XML, Infra & Dev com `.env`, JSON, YAML, TOML, SQL e MikroTik `.rsc`). A origem é o Masterplan V2.0 conforme o plano do Antigravity. **O documento Masterplan V2.0 em si não foi localizado** no repositório, no cofre Obsidian, em `.coordenacao` ou em `3-validacao`. Só o plano derivado do Antigravity (`masterplan-onda00-plano.md`, fora do repositório) foi lido. Ver a contradição C-11.

---

## 3. Princípios e invariantes

Estas regras valem para qualquer implementação, inclusive para uma eventual migração. Elas são o contrato de paridade. Fonte: CLAUDE.md §5 e SPECS §6–§7.

| Invariante | Requisito | Situação na base `4457c4c` |
| --- | --- | --- |
| Nenhum dado do usuário sai do PC; a única rede prevista é a consulta de atualização | SEC-50, PRIV-02, PRIV-03 | `[VERIFIED]` no desenho e nos testes de isolamento. O atualizador ainda não existe, então hoje não há rede alguma no produto |
| O original nunca é escrito, movido ou apagado; o drop nunca devolve `DROPEFFECT_MOVE` | SEC-05, SEC-31 | `[VERIFIED]` por testes de integração (TST-10), conforme a revisão do Codex no SHA da tag |
| Sem hook de teclado | SEC-01 a SEC-03, ADR-016 | `[VERIFIED]` nas SPECS e no código do gesto; Esc pela janela ou pelo OLE |
| Arquivo não confiável só é interpretado no Worker em AppContainer sem rede | SEC-20 a SEC-29 | `[VERIFIED]` para o Worker (SandboxTests 14/14, Codex). O Jumbo usa o processo `Pizza.Docs` isolado; o endurecimento de pastas e o teto de entrada estão no #113, aberto `[BLOCKED]` |
| Caminhos não trafegam no pipe; o Worker recebe só handles | SEC-15, ADR-021 | `[VERIFIED]` (pipes sem nome; SEC-10/11/12/14/16 foram removidos pela emenda do ADR-021) |
| O log nunca contém nome de arquivo, conteúdo, senha, coordenadas ou área de transferência | PRIV-16 | `[VERIFIED]` no contrato e na varredura `tools/varrer-logs.ps1`; auditoria completa TST-28 pendente |
| Senha só em buffer zerado | SEC-70 a SEC-73 | `[BLOCKED]` PDF com senha ainda não entregue (gate próprio da Fase 6) |
| Nenhum dump nem relatório do Windows em falha | PRIV-05, ADR-032 | `[BLOCKED]` A revisão do Codex observou um dump da sonda de QA `Pizza.Sandbox.Probe` na rodada do TST-20 em `4457c4c`. Ver risco R-02 |
| Nenhum instalador sai de build local; só o CI publica | SPECS §11, ADR-031 | `[VERIFIED]` para as prévias `.zip`; instalador assinado ainda não existe |
| Saída ao lado do original, sem sobrescrever (`a (1).png`) | FR-26, FR-27, ADR-009 | `[VERIFIED]` |
| Metadados pessoais removidos por padrão; técnicos preservados | PRIV-30 a PRIV-32, ADR-036 | `[VERIFIED]` após o #111. Exceção delimitada: JPEG → JPEG XL "Sem perda" guarda o JPEG original inteiro (ADR-040) |

**Correção ao rascunho anterior.** O rascunho descrevia o temporário como "diretórios com GUIDs únicos, com limpeza transacional obrigatória". O contrato real é outro: o temporário é um arquivo oculto `.~pizza-<32 hex>.tmp` na pasta de destino, criado com `CREATE_NEW`, renomeado por handle sem substituir e limpo por diário com File ID (SEC-30 a SEC-37). `[VERIFIED]` em `src/Pizza.Core/OutputNaming.cs:47` e `PendingOutput.cs:337`. Pastas com GUID existem só no processo `Pizza.Docs` do Jumbo, cuja limpeza está no #113 `[BLOCKED]`.

---

## 4. Experiência do usuário

| Item | Detalhe | Classe |
| --- | --- | --- |
| Gesto | Ctrl lido só no início do arraste; Ctrl + arrastar do Explorer ou da área de trabalho abre o disco no cursor | `[VERIFIED]` |
| Escolha | Soltar numa fatia converte com o nível padrão; soltar em qualquer outro lugar deixa o menu aberto para escolher por clique; 10 s sem interação fecham (ADR-025) | `[VERIFIED]` |
| Abas | Roda troca a aba; com mais de 6 formatos, as fatias se dividem em voltas (ADR-024). Só aparecem as fatias que servem ao arquivo; nas outras abas as fatias ficam apagadas com "Experimente a aba Y" (ADR-039) | `[VERIFIED]` |
| Faixa de níveis e bolha de vidro | Faixa acima do disco com a opção principal; bolha de vidro com franjas (ADR-027, Fase 4b) | `[VERIFIED]` |
| Painel de opções | Botão direito na fatia; régua de resolução de 20% a 100% (ADR-030) | `[VERIFIED]` |
| Avisos e Arquivos | Janelas próprias de vidro, progresso real com pausar e parar (ADR-018, 028, 029); painel Arquivos com as 100 conversões da sessão, só em memória | `[VERIFIED]` |
| Desfazer | Desfazer atua sobre a cópia criada pelo Pizza, nunca sobre o original (integrado em 20/11/2026) | `[VERIFIED]` (`src/Pizza.App/OutputUndo.cs`, `RecycleBin.cs`). Faltava no rascunho anterior |
| Menus móveis e redimensionáveis | 1/15 da área útil; fator de 50% a 200%; posição lembrada (ADR-037, prancha MOV-1) | `[VERIFIED]` |
| Oferta de bitrate | O Worker pede confirmação antes de reduzir a taxa por limite do codec (PR #95, `IpcType.QualityOffer`) | `[VERIFIED]`. Faltava no rascunho anterior |
| Configurações, "Usar sempre", personalizar a pizza, faixa desligável | Fase 8 | `[PROPOSED]` |
| Lote | Um arquivo por vez até a v1.x (ADR-017, FR-30) | `[VERIFIED]` para a recusa; lote `[PROPOSED]` |

---

## 5. Funcionalidades e formatos por edição

Fonte primária: `src/Pizza.Core/Conversions/ConverterCatalog.cs` e `src/Pizza.Converters/ConverterRegistry.cs` em `4457c4c`. Famílias no código: `Image`, `Pdf`, `Document` e `Media` (`ConverterFamily.cs`). A barra mostra Imagem, PDF, Docs e Áudio. Vídeo e Web ainda não existem.

### 5.1 Brotinho (todas as conversões abaixo também estão no Jumbo)

| Aba | Saídas no catálogo | Classe |
| --- | --- | --- |
| Imagem | `image.jpg`, `image.png`, `image.webp`, `image.avif`, `image.jxl`, `image.pdf`, `image.tiff`, `image.ico`, `image.gif` | `[VERIFIED]` |
| PDF | `pdf.merge`, `pdf.split`, `pdf.rotate`, `pdf.images`, `pdf.text` | `[VERIFIED]` |
| Docs (sem diagramação) | `document.txt`, `document.html`, `document.md` (DOCX) e `document.csv` (XLSX) | `[VERIFIED]` |
| Áudio | `audio.mp3`, `audio.m4a` (AAC ou ALAC), `audio.flac`, `audio.wav`; entradas `.mp3`, `.m4a`, `.aac`, `.flac`, `.wav` | `[VERIFIED]` |
| PDF Comprimir, PDF com senha (AES-256), PDF → DOCX | Gates próprios da Fase 6; PDF → DOCX só no Jumbo | `[PROPOSED]` |
| HEIC | Fora enquanto o libvips empacotado não trouxer HEVC (SEC-45) | `[VERIFIED]` |

**Níveis de qualidade.** JPG, WEBP e AVIF: Máxima 95, Alta 85, Equilibrada 75 (padrão) e Compacta 60. `[VERIFIED]` em `ConverterCatalog.cs:145`. A qualidade do JPG dentro do Imagem → PDF tem padrão 85 (`ConverterCatalog.cs:212`). MP3 de 96 a 320 kbps (padrão 192) e M4A de 64 a 320 kbps ou "Sem perda" (padrão 160). `[VERIFIED]` em `ConverterCatalog.cs:118-122`.

### 5.2 Jumbo

| Item | Classe |
| --- | --- |
| Motor de documentos LibreOffice embutido pelo CI, versão e SHA-256 fixos, no processo isolado `Pizza.Docs` (ADR-034) | `[VERIFIED]` no desenho; pacote em revisão nos PRs #112 e #122 `[BLOCKED]` |
| `document.pdf` pelo motor (`DocumentEngine: true` no catálogo); a validação local registrada usa DOCX e entradas de escritório | `[VERIFIED]` para a existência do conversor |
| Lista por formato: escritório entre si e para PDF, PPTX → PNG, MD/EPUB → PDF, PDF → DOCX | `[PROPOSED]` em [plano-formatos-pacotes](3-design/propostas/plano-formatos-pacotes.md) (ADR-039). O rascunho anterior dava "DOCX, XLSX, PPTX, ODT, RTF → PDF" como verificado; a matriz por formato ainda não foi executada no pacote |
| Vídeo com FFmpeg, só no Jumbo (ADR-026) | `[PROPOSED]` para a v1.x |
| Sabores profissionais (CAD, IEC 61131-3, Infra & Dev) | `[PROPOSED]`, fonte não localizada (ver §2 e C-11) |

### 5.3 v1.x e depois

Web (dados, Markdown/HTML, fontes, compressão; legendas já prontas no ramo `aba-web`), Vídeo, lote e pausa da fila, OGG/Opus, RAW e ProRes em estudo, voz, dicas de uso, melhoria de imagem local, site no GitHub Pages. Todos `[PROPOSED]`. Fonte: ROADMAP e SPECS §2.1.

---

## 6. Arquitetura atual (legado .NET 10)

| Peça | O que é | Classe |
| --- | --- | --- |
| `Pizza.exe` (projeto `Pizza.App`) | Residente NativeAOT (`PublishAot=true`), bandeja, gesto OLE, disco, painéis e avisos desenhados em **GDI+** com desfoque próprio | `[VERIFIED]`. O rascunho anterior dizia `Pizza.App.exe` e Direct2D; os dois estão errados (ADR-023) |
| `Pizza.Worker.exe` | Processo de conversão em AppContainer sem capabilities e Job Object (1,5 GB, sem filhos). Um Worker por arquivo (ADR-019) | `[VERIFIED]` |
| `Pizza.Docs.exe` | Host do LibreOfficeKit, só no Jumbo | `[VERIFIED]` |
| `Pizza.Core` | Catálogo, contratos IPC (`IpcCodec`), nomes de saída, orçamento de saída, geometria | `[VERIFIED]` |
| `Pizza.Converters` | libvips (NetVips), libjxl, QPDF, PDFium, Media Foundation, `Pizza.Alac.dll` (Apple, Apache-2.0) | `[VERIFIED]` |
| IPC | Pipes sem nome entregues só ao Worker; mensagens JSON com teto de 64 KB e campos desconhecidos rejeitados (SEC-13, ADR-021) | `[VERIFIED]` |

**Lacuna de distribuição encontrada nesta rodada.** `Pizza.Worker` e `Pizza.Docs` não são NativeAOT e o pacote do candidato `1a86765` traz `Pizza.Worker.runtimeconfig.json` pedindo `Microsoft.NETCore.App 10.0.0`, sem `coreclr.dll` nem `hostfxr.dll`. Portanto o Worker depende do runtime .NET 10 instalado na estação. `[VERIFIED]` em `3-validacao/1a86765…/brotinho/app-ci/`. Isso contradiz a PIZZA-PROJETO §10.2 ("sem pré-requisitos") e o rascunho anterior ("sem dependência de runtimes externos"). Ver C-05.

---

## 7. Arquitetura pretendida (Masterplan V2.0)

Tudo nesta seção é `[PROPOSED]`. Fonte: rascunho do ADR de migração do Antigravity (`docs/adr/001-migracao-rust-tauri.md`, não rastreado) e o plano `masterplan-onda00-plano.md`.

| Peça proposta | Papel |
| --- | --- |
| `apps/pizza-ui` | Tauri v2, Svelte 5, TypeScript, SVG e tokens do vidro |
| `apps/pizza-cli` | CLI em Rust |
| `crates/pizza-contracts`, `pizza-core`, `pizza-worker`, `pizza-formats`, `pizza-platform` | Contratos, planejador e fila, executor isolado, parsers, integração Win32 |
| `crates/pizza-wasm` | Cartuchos Extism/Wasmtime |
| Ondas 00 a 13 | Da arqueologia à distribuição multiplataforma |

**O que esta consolidação não faz.** Ela não trata a migração como aprovada. O rascunho do ADR diz "Proposta aprovada" e atribui autoria a Antigravity, Claude Code, Codex e mantenedor. Não encontrei registro de aprovação do mantenedor nem participação do Claude Code na decisão. A [PORTABILIDADE](1-produto/PORTABILIDADE.md) diz que "não está decidida uma nova biblioteca de interface nem uma reescrita em Rust", e o ADR-026 descartou Rust como alternativa para os motores de vídeo. Estado correto da decisão de migração: `[BLOCKED]` até o mantenedor aprovar um ADR com número livre na cascata `2-decisoes/`.

**Condições mínimas para a proposta seguir (`[PROPOSED]` por esta consolidação):**

1. Uma fatia vertical antes de qualquer estrutura de crates, como sugeriu o Codex: gesto Ctrl + arraste do Explorer, disco, uma conversão de imagem por um processo isolado e a saída ao lado do original, medidos no mesmo host que o legado.
2. Orçamento de memória decidido em ADR. Hoje NFR-01 exige menos de 20 MB privados no residente (medido 7,8 MB em 10/11/2026). O rascunho aceita até 150 MB para a WebView2. São metas incompatíveis.
3. Isolamento equivalente demonstrado: AppContainer sem rede, Job Object, handles em vez de caminhos. Rust seguro não substitui o sandbox do sistema, e as permissões do Tauri limitam só os comandos da WebView.
4. Matriz de licenças antes de trocar libvips, QPDF, PDFium, Media Foundation ou o ALAC por crates. A restrição do ADR-005 (sem AGPL) e a compatibilidade com GPL-3.0 continuam valendo.
5. Paridade por contrato: igualdade de PCM no áudio sem perda, invariantes semânticos em PDF, imagem e documento, e igualdade binária só quando a serialização for determinística.

---

## 8. Design system

| Item | Valor | Classe |
| --- | --- | --- |
| Linguagem | "Liquid Glass" adaptado: vidro desfocado, borda clara, brilho no topo; branco sólido 92% com a transparência do Windows desligada (ADR-023) | `[VERIFIED]` |
| Tokens base | Destaque `#2F6BFF`, texto `#0F1320`, fatia em repouso `#1A2140`; cantos 9 px nas fatias, 12 px nos botões, 28 px no painel; Segoe UI Variable; 180 ms | `[VERIFIED]` na PIZZA-PROJETO §4.2. Conferência contra o `DiscRenderer` atual não feita nesta rodada |
| Animações | Sempre (padrão), Seguir o Windows, Nunca; giro de 24° numa mola de 240 ms ao trocar de aba (ADR-015) | `[VERIFIED]` |
| Vidro claro e escuro | Implementados no disco; validação manual ampla pendente (ROADMAP) | `[VERIFIED]` para a existência |
| Alto contraste do Windows | Prancha 5B-1: sem vidro, desfoque, sombras ou franjas; superfícies em *Janela*, bordas de 2 px em *Texto da janela*, foco em *Realce* | `[PROPOSED]`. Nenhum tratamento de alto contraste foi encontrado em `src/`. O rascunho anterior dava como verificado |
| Paletas claras | Prancha 5B-3, código na Fase 8. Papel Sépia `#F4ECD8`/`#3B2F2F`/`#8B5E3C`; Pêssego e Bordô `#FFE9DE`/`#3A1F24`/`#7A1F3D`; Chá Verde e Oliva `#EEF2E0`/`#2E3324`/`#5B6B2F`; Areia Solar `#FFF1CC`/`#3A2A10`/`#C2410C` (fundo/texto/realce); mais "Usar cores do sistema" | `[PROPOSED]` |
| Valores de paleta do rascunho anterior (`#F5EFE0`, `#2C241B`, `#7C5332` e outros) | Não batem com a prancha 5B-3 nem existem no código | `[DEPRECATED]` |
| `prefers-reduced-motion` e "navegação 100% por teclado" | O primeiro é termo da web, não do legado; o segundo é meta do NFR-06 sem auditoria registrada | `[ASSUMPTION]` |
| Vidro líquido (ADR-042, PR #105) | Aguarda o mantenedor | `[PROPOSED]` |
| Barra de abas para seis abas, 44 px | Escolhida a versão B em 11/11/2026 (Fase 4d) | `[PROPOSED]` até as seis abas existirem |

**Pranchas sem exportação no repositório.** O canvas original tem 16 pranchas que não estão em `3-design/dossie/`: 4D-1 Régua de resolução, 4D-2 Bandeja de vidro, 5B-1 Alto contraste, 5B-2 Contraste em uso, 5B-3 Paletas, 6A-1 a 6A-3 (PDF), 6B-1 PDF Imagens e Texto, AU-1 a AU-5 (Áudio) e MOV-1 Menus móveis. As SPECS citam MOV-1, 5B-1 e 5B-3 como referência de aprovação. `[VERIFIED]` pela listagem do canvas em 28/11/2026.

---

## 9. Segurança e privacidade

- `[VERIFIED]` Modelo de ameaças STRIDE T-01 a T-24 e riscos residuais na SPECS §4. Inventário de dados LGPD na §3. Kit LGPD nos Apêndices A a C.
- `[VERIFIED]` Limites: 2 GB de origem (SEC-40), **2 GiB de saída total por conversão, somando os arquivos finais** (adendo do ADR-036; o rascunho anterior dizia "por arquivo gerado"), 100 MP (SEC-41), 2.000 páginas (SEC-42), 2 minutos de tempo ativo (SEC-43, ADR-029), 1,5 GB de RAM no Worker (SEC-44). PDF acima de 512 MB recebe `LIMIT_EXCEEDED` porque origem e saída ficam na memória do Worker (ADR-033).
- `[VERIFIED]` Exceção delimitada da SEC-26: só `Pizza.Alac.dll` é carregada por caminho absoluto no Worker de Áudio antes da política MicrosoftSignedOnly (ADR-041).
- `[BLOCKED]` Atualização verificada (SEC-50 a SEC-57), MSI por máquina (FR-71), políticas de TI (POL-*), exportação de diagnóstico (PRIV-20 a PRIV-24), mapa de IDs e retenção de 30 dias precisam de verificação própria antes do Estável. O atualizador não existe.
- `[BLOCKED]` Auditoria completa TST-28 no candidato final.
- Riscos novos ou não tratados estão na §12.

---

## 10. Distribuição

| Item | Valor | Classe |
| --- | --- | --- |
| Prévias 0.x | `.zip` do CI com `SHA256SUMS`, SBOM e proveniência (ADR-031) | `[VERIFIED]` |
| Brotinho | 28 arquivos, 41,01 MiB extraído, 18,19 MiB em ZIP | `[VERIFIED]` em medição local de QA de 23/11/2026, a partir do artefato do PR #121 (`3-validacao/peso-jumbo-20261123`). Não é medição do CI |
| Jumbo | 19.518 arquivos, 1.544,34 MiB extraído, 515,30 MiB em ZIP; perfil com três idiomas projetado em cerca de 421 MiB | `[VERIFIED]` para o pacote completo montado localmente com o manifesto do #122; perfil reduzido `[ASSUMPTION]` |
| Manifestos `packaging/comum.json`, `brotinho.json`, `jumbo.json` | Não existem em `4457c4c`; estão no PR #122 | `[BLOCKED]`. O rascunho anterior dava como verificado |
| Dependência do runtime .NET 10 no Worker e no Docs | Ver §6 e C-05 | `[VERIFIED]` |
| Instalador por usuário, MSI, assinatura Authenticode, winget/Store | SPECS §5.5 e §11 | `[BLOCKED]` |
| Canais Estável/Beta | Escolhidos; atualizador não implementado | `[PROPOSED]` |

---

## 11. Decisões aprovadas

Índice completo em [2-decisoes/README.md](2-decisoes/README.md). Os ADRs mais usados como contrato:

| ADR | Decisão | Observação |
| --- | --- | --- |
| 001 | Gesto Ctrl + arrastar | O número 001 já está ocupado; o rascunho de migração não pode usá-lo |
| 002 | Dois processos | Hoje são três com o `Pizza.Docs` do Jumbo (ADR-034) |
| 003 | NativeAOT + Win32 | Direct2D e Acrylic substituídos pelo ADR-023 |
| 014 | Gratuito e GPL-3.0 | Substitui o ADR-013 |
| 016 | Sem hook de teclado | |
| 019 | Simplificações do v1 | Um Worker por arquivo, documentos só pelo LibreOffice isolado, nenhum download além da atualização |
| 021 | Pipe sem nome | |
| 023 | GDI+ e desfoque próprio | |
| 025 | Escolha por clique | |
| 032 | Sem dump, modo de erro | |
| 034 | Brotinho e Jumbo | |
| 036 | Limites de saída e metadados | |
| 039 | Formatos por pacote, fatias incompatíveis | Adendo: Web na v1.x |
| 040 | JPEG XL | Exceção ao PRIV-30 |
| 041 | ALAC de referência Apple | |

Em proposta: ADR-042 vidro líquido (#105) e o ADR de migração para Rust + Tauri (sem número válido).

---

## 12. Lacunas, contradições e riscos

### 12.1 Contradições encontradas

| ID | Contradição | Fontes | Proposta |
| --- | --- | --- | --- |
| C-01 | O rascunho do ADR de migração usa o número 001, já ocupado pelo gesto, e fica em `docs/adr/`, fora da cascata `2-decisoes/` | `docs/adr/001-…` × `2-decisoes/001-gesto-ctrl-arrastar.md`, AGENTS 5S | Renumerar para o próximo livre (043, se o 042 do #105 entrar) e mover para `2-decisoes/` com status "Proposta" |
| C-02 | "Proposta aprovada" e autoria coletiva sem registro de aprovação | Rascunho do ADR × PORTABILIDADE × STATUS ("solicitar aprovação humana") | Status "Proposta"; autores reais; aprovação registrada pelo mantenedor |
| C-03 | O ADR-026 descartou Rust como motor de vídeo; a migração propõe Rust no núcleo inteiro | ADR-026 × Masterplan | O ADR da migração deve citar o ADR-026 e explicar o que mudou |
| C-04 | WebView2 até 150 MB em repouso × residente abaixo de 20 MB | Rascunho do ADR × NFR-01 | Decidir o orçamento em ADR antes da Onda 01 |
| C-05 | "Sem pré-requisitos" × Worker e Docs dependentes do runtime .NET 10 | PIZZA-PROJETO §10.2, rascunho anterior × pacote `1a86765` | Decidir entre publicar self-contained, NativeAOT no Worker (se as bibliotecas permitirem) ou declarar o pré-requisito no instalador. Verificar o tamanho resultante |
| C-06 | Direct2D e `Pizza.App.exe` no rascunho e no plano do Antigravity | ADR-023, `Pizza.App.csproj` (`AssemblyName` Pizza) | Corrigido neste dossiê |
| C-07 | Paletas com hexadecimais diferentes da prancha aprovada | Rascunho anterior × 5B-3 | Corrigido; valores antigos `[DEPRECATED]` |
| C-08 | Alto contraste, temas e manifestos dados como verificados | Rascunho anterior × `src/` e `4457c4c` | Reclassificados |
| C-09 | STATUS soma resultados de SHAs diferentes (1.290 do candidato `1a86765`, DocumentTests do #113, manifestos do #122) | STATUS do Antigravity × revisão do Codex | Registrar cada evidência com SHA, edição, comando e motor. Na tag, o resultado reproduzido pelo Codex foi 1.289 aprovados e 1 falha (TST-20) |
| C-10 | Tag e branch de preservação só existem localmente; `git verify-tag` devolve "no signature found" | Revisão do Codex | Publicar e proteger as refs só com autorização do mantenedor; até lá, o rollback depende desta máquina |
| C-11 | Sabores técnicos do Jumbo × Jumbo definido como edição com motor de documentos × "o público não é um setor" | Masterplan (via Antigravity) × ADR-034 × PIZZA-PROJETO §1.3 | Decisão de produto: o Jumbo vira uma edição por profissão ou os sabores viram cartuchos opcionais? Requer ADR |
| C-12 | macOS e Linux fora do escopo × Onda 12 multiplataforma | PIZZA-PROJETO §1.5 × STATUS | PORTABILIDADE já prevê roteiro depois do Brotinho Windows; a Onda 12 deve citá-lo |
| C-13 | SEC-46 "DEVERIA limitar a 500" × emenda do ADR-017 "sem teto" | SPECS §6.5 × §2.1 | Marcar a SEC-46 original como substituída no corpo das SPECS |
| C-14 | Dois arquivos com o número ADR-027 | `027-faixa-de-niveis.md` e `027-faixa-de-niveis-e-bolha-de-vidro.md` | Definir qual vale e marcar o outro como substituído |
| C-15 | O relatório de QA chama a edição de "Família" | `3-validacao/peso-jumbo-20261123` × ADR-034 | `[ASSUMPTION]` de que é o Jumbo; confirmar o nome com o mantenedor antes de usar em pacote |
| C-16 | A skill local `sentry-observability` e o walkthrough do Antigravity admitem minidumps locais | Walkthrough × PRIV-05, ADR-032 | Corrigir a orientação antes de incorporar a skill |

### 12.2 Itens `[DEPRECATED]` do planejamento original

Quem ler a [PIZZA-PROJETO](1-produto/PIZZA-PROJETO.md) deve saber que estes pontos foram substituídos:

| Item original | Substituído por |
| --- | --- |
| Named Pipe com nome `Pizza-<SID>` e JSON com caminho de origem (§5.6) | Pipes sem nome e handles (ADR-021, SEC-15) |
| PDFsharp para estrutura de PDF | Gerador próprio (ADR-022) e QPDF/PDFium (ADR-033) |
| Word por COM | Só LibreOffice isolado (ADR-019, ADR-034) |
| Pacotes opcionais baixados sob demanda | Motor embutido no Jumbo; nenhum download além da atualização (ADR-019) |
| Toast nativo do Windows | Avisos próprios (ADR-018) |
| Direct2D, Vortice e Acrylic | GDI+ e desfoque próprio (ADR-023) |
| Venda, licença paga, versão limitada | Gratuito, GPL-3.0 (ADR-014) |
| "Pausar por 1 hora" na bandeja | Removido (emenda de FR-50/51) |
| Áudio e Vídeo numa aba só, v1.x | Áudio antecipado; Vídeo em aba própria na v1.x (ADR-026, ADR-035) |
| Worker aquecido reaproveitado | Um Worker por arquivo (ADR-019) |

### 12.3 Regras de negócio que estavam fora do rascunho anterior

Todas `[VERIFIED]` nas SPECS ou no código, e necessárias para a paridade:

- Arquivo sem conversão disponível não abre o menu; o Ctrl + arrastar segue como cópia normal (FR-09).
- O formato de origem não aparece como fatia (FR-06).
- Vários arquivos mostram a quantidade e recusam o drop sem copiar (FR-30).
- MotW: a saída herda o `ZoneId`, sem `HostUrl` nem `ReferrerUrl`; `Zone.Identifier` acima de 64 KiB interrompe com `LIMIT_EXCEEDED` (SEC-35, ADR-036).
- A saída só é finalizada depois que o Worker fecha o handle de destino (SEC-29).
- O prazo de 2 minutos conta só o tempo ativo; pausar não consome o prazo (ADR-029).
- "Manter metadados" só em JPG, PNG e WEBP; em PDF e ICO a caixa aparece desativada (emenda de FR-23).
- O Worker de Áudio só carrega binários assinados pela Microsoft, com a exceção do ALAC (SEC-26, ADR-041).
- Logs com `fileId` HMAC-SHA256 de 12 hex e mapa de nomes cifrado por DPAPI (PRIV-10 a PRIV-17). `[BLOCKED]` para verificação ponta a ponta na auditoria TST-28.

### 12.4 Riscos técnicos

| ID | Risco | Severidade | Classe | Mitigação proposta |
| --- | --- | --- | --- | --- |
| R-01 | Decisão de reescrita tomada sem a fatia vertical e sem orçamento de memória | Alta | `[BLOCKED]` | C-02, C-04 e a §7 |
| R-02 | Dump observado no TST-20 em `4457c4c`, com política `LocalDumps` da estação presente | Alta, privacidade | `[BLOCKED]` | Issue própria; corrigir o contrato de falha no Worker e no residente; evidência em ambiente representativo sem depender de desligar a política da estação (Codex) |
| R-03 | `Pizza.Docs` copia a entrada antes de conferir o tamanho; o teto de saída não implica teto na cópia | Alta, disponibilidade | `[BLOCKED]` no #113 | Registrar como desvio da baseline; não usar evidência do #113 para afirmar limpeza na tag (Codex) |
| R-04 | Sem limite global de trabalhos pendentes no residente (`Pizza.App/Conversion.cs` cria a tarefa antes do `Gate` serial) | Média | `[ASSUMPTION]` até teste de saturação | Issue com teste de recusa, cancelamento e recuperação (Codex) |
| R-05 | O motor do Jumbo empacotado traz `minidump_upload.exe`, `updater.exe`, `update_service.exe` e um Python | Média, superfície | `[VERIFIED]` na montagem local de `3-validacao/1a86765…/evidencias/pacotes-edicoes/jumbo-montado-local/motor/program/` | Revisar no #122 se esses binários podem sair do pacote; o AppContainer sem rede reduz, mas não remove, o risco |
| R-06 | Runtime .NET 10 ausente na estação impede o Worker | Alta, distribuição | `[VERIFIED]` (C-05) | Decidir antes do piloto |
| R-07 | `WORKER_CRASHED` intermitente em `DocumentTests` sem causa provada | Média | `[BLOCKED]` | Diagnóstico no ramo `diag/docs-crash` (hipóteses H1 caminho C# e H2 saída nativa do LibreOffice) |
| R-08 | Refs de preservação só locais | Média | `[VERIFIED]` (C-10) | Publicar com autorização |
| R-09 | Toolchain Rust ausente no host | Baixa enquanto a migração não for aprovada | `[BLOCKED]` | Não instalar antes da decisão de C-02 |

---

## 13. Pendências de decisão do mantenedor

1. Aprovar, recusar ou adiar a migração para Rust + Tauri, com número de ADR válido (C-01 a C-04).
2. Orçamento de memória do residente numa eventual nova arquitetura (C-04).
3. Pré-requisito do runtime .NET 10 no Worker e no Docs (C-05, R-06).
4. Posicionamento do Jumbo: edição do motor de documentos ou edição por profissão (C-11).
5. Publicação e proteção da tag e da branch de preservação (C-10).
6. Nome da edição grande: "Jumbo" ou "Família" (C-15).
7. ADR-042 vidro líquido (#105) e a entrada da aba Web no lançamento (worktree `aba-web` estacionado).
8. Onde este dossiê deve morar. O pedido da Onda 00 fixou `docs/DOSSIE.md`; a regra 5S do AGENTS.md pede a pasta da cascata. Proposta: manter em `docs/DOSSIE.md` como porta de entrada e registrar a exceção no [mapa da documentação](README.md).

---

## 14. Fontes consultadas nesta consolidação

| Fonte | Onde | Observação |
| --- | --- | --- |
| AGENTS.md, CLAUDE.md | Raiz do repositório em `4457c4c` | |
| PIZZA-PROJETO, SPECS, ROADMAP, PORTABILIDADE | `docs/1-produto/` | SPECS lida nas §1 a §8; §9 a §16 por títulos e requisitos citados |
| ADRs | `docs/2-decisoes/` | Índice e ADRs citados |
| Dossiê visual | `docs/3-design/dossie/README.md` e o canvas original do Claude Design (listagem e pranchas 5B-1 e 5B-3) | As demais pranchas não foram lidas uma a uma |
| Rascunhos do Antigravity na Onda 00 | `DOSSIE.md`, `STATUS.md`, `adr/001-migracao-rust-tauri.md`, `handoffs/W00-ANTIGRAVITY-ARQUEOLOGIA.md` no checkout `1-main`, não rastreados | Lidos como fonte, não como evidência |
| Plano do Antigravity | `masterplan-onda00-plano.md` e `walkthrough.md`, fora do repositório | Único registro acessível do Masterplan V2.0 |
| Revisão independente do Codex | `3-validacao/revisao-onda-00-20261128/` (`RELATORIO-TECNICO.md`, `HANDOFF-CODEX.md`, `COMANDOS.md`) | Evidências de build e testes no SHA da tag |
| Fundamentos e previsão de entrega | PR #120, ramo `projeto/dossie-e-entrega` | Aberto |
| Medição de pacotes | `3-validacao/peso-jumbo-20261123/` | QA local |
| Código | `src/` em `4457c4c` | Catálogo, registro, `OutputNaming`, `PendingOutput`, `.csproj` |
| Estado do GitHub | `gh pr list` em 28/11/2026 | |

**Não acessado:** o documento Masterplan V2.0 original, o histórico de conversa que o gerou e qualquer registro de aprovação do mantenedor sobre a migração. Nada neste dossiê foi tirado dessas fontes.
