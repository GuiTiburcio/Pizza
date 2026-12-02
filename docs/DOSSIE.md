# Pizza — Dossiê do Projeto

**Versão** 2.2, revisão de encerramento da Onda 00 em 28/11/2026 · **Base verificada** `main` em `4457c4c2855f82da2f59d6756c8f9afbe5bfd11c` · **Responsável** Claude Code, arquitetura e documentação · **Situação** pronto para revisão do Codex; decisões abertas com o mantenedor.

Este dossiê junta, num só lugar, o que o Pizza é, o que está implementado, as regras que valem e o que está apenas proposto pelo Masterplan V2.0. Ele substitui o rascunho `docs/DOSSIE.md` deixado pelo Antigravity no checkout `1-main` (não rastreado). As fontes normativas continuam valendo acima dele:

- **Comportamento:** [SPECS](1-produto/SPECS.md), com as emendas da §2.1. Em conflito, valem as SPECS.
- **Decisões:** [ADRs](2-decisoes/README.md).
- **Planejamento histórico:** [PIZZA-PROJETO.md](1-produto/PIZZA-PROJETO.md) e as [pranchas do Claude Design](3-design/dossie/README.md).

Nenhuma decisão aprovada foi substituída. Quando o Masterplan contraria uma decisão, as duas aparecem lado a lado na §21, e a decisão vigente continua valendo até o mantenedor aprovar um ADR novo. As lacunas e decisões pendentes estão no [registro da Onda 00](handoffs/W00-REGISTRO-LACUNAS-DECISOES.md).

---

## 0. Classes de evidência

| Marca | Uso neste dossiê |
| --- | --- |
| `[VERIFIED]` | Conferido no código, em artefato ou em evidência reproduzível com SHA. A fonte vem na linha |
| `[PROPOSED]` | Proposta, prancha, ADR em "Proposta", plano ou item do Masterplan sem aprovação registrada |
| `[ASSUMPTION]` | Hipótese sem medição ou sem fonte primária acessível |
| `[BLOCKED]` | Depende de decisão do mantenedor, PR aberto, ferramenta ausente ou falha sem causa |
| `[DEPRECATED]` | Substituído por ADR ou emenda; mantido só para quem achar a referência antiga |

Regras de rastreabilidade adotadas: evidência sempre com SHA; resultados de SHAs diferentes não se somam; evidência de outro agente leva o nome dele; "Masterplan" significa o plano derivado `masterplan-onda00-plano.md` e o `STATUS.md` do Antigravity, porque **o documento Masterplan V2.0 original não foi localizado** (ver G-01 no registro).

---

## 1. Visão do produto

- `[VERIFIED]` **Problema:** converter um arquivo exige abrir um site ou programa, subir, esperar e baixar; é lento e envia documentos sensíveis a terceiros (PIZZA-PROJETO §1.1).
- `[VERIFIED]` **Proposta:** converter no próprio gesto de arrastar, perto do arquivo, sem que ele saia do PC (§1.2).
- `[VERIFIED]` **Público:** qualquer pessoa que usa Windows; "o público não é um setor". Quem lida com dados sensíveis (jurídico, saúde, RH, contabilidade, cartórios) ganha mais (§1.3; SPECS §14.2 para o Provimento CNJ 213/2026).
- `[VERIFIED]` **Diferenciais:** offline, zero cliques extras, leve parado, rápido (§1.4).
- `[VERIFIED]` **Modelo:** gratuito, sem conta, chave ou ativação, GPL-3.0 (PRIV-01, ADR-014). Venda e licença paga estão `[DEPRECATED]`.
- `[VERIFIED]` **Frase do projeto** "Afinal, tudo acaba em pizza." e a citação de Saint-Exupéry na tela Sobre (SPECS §2.1, Fase 8).
- `[PROPOSED]` **Visão V2.0:** plataforma multiplataforma e modular, com cartuchos e sabores profissionais (Masterplan). Altera o público e o escopo; ver M-01, M-07 e M-08.

## 2. Histórico

| Data | Marco | Classe |
| --- | --- | --- |
| 07–09/11/2026 | Especificação, entrevista Q1–Q19, pranchas, ADR-001 a 014 | `[VERIFIED]` |
| 09/11/2026 | Repositório público, GPL-3.0 | `[VERIFIED]` |
| 10–11/11/2026 | Escolha por clique (ADR-025), GDI+ (ADR-023), Fase 4 concluída, prévias 0.1.0/0.1.1 (ADR-031) | `[VERIFIED]` |
| 11–12/11/2026 | Fase 5a e 5b: medições, memória retida, PRIV-05, V-03, V-04 ([FASE-5](4-entrega/FASE-5.md)) | `[VERIFIED]` |
| 12–14/11/2026 | Rota das quatro abas; Brotinho/Jumbo (ADR-034); Áudio com Media Foundation (ADR-035) | `[VERIFIED]` |
| 20/11/2026 | Desfazer, JPEG XL (ADR-040), fatias por arquivo (ADR-039), menus móveis (ADR-037), DOCX → MD, PDF → Imagens e Texto | `[VERIFIED]` |
| 22–23/11/2026 | ALAC Apple (ADR-041, #109/#119), privacidade PDF/DOCX (#111), cascata (#108/#110); `main` em `4457c4c` | `[VERIFIED]` |
| 28/11/2026 | Onda 00: tag anotada `legado/dotnet-baseline-4457c4c` e branch `archive/dotnet-legado`, ambas locais; rascunhos do Antigravity; revisão do Codex; este dossiê (PR #126); decisões D-01 (Onda 01 só como estudo) e D-03 (ADR-043, Worker e Docs em NativeAOT) | `[VERIFIED]` |

O maior PR integrado é o #119; o rascunho anterior dizia "122 PRs integrados" (corrigido).

---

## 3. Pizza Brotinho

- `[VERIFIED]` **Definição:** edição leve que faz tudo com código próprio, libvips, libjxl, QPDF, PDFium e Media Foundation; não traz o motor de documentos (ADR-034, ADR-039).
- `[VERIFIED]` **Abas:** Imagem, PDF, Docs (conversões sem diagramação) e Áudio. Fatias que só existem no Jumbo não aparecem (decisão A1 do plano de formatos).
- `[VERIFIED]` **Pacote medido:** 28 arquivos, 41,01 MiB extraído, 18,19 MiB em ZIP (QA local de 23/11/2026 sobre o artefato do PR #121).
- `[VERIFIED]` **Pré-requisito da prévia:** `Pizza.Worker` é framework-dependent e o pacote não traz o runtime; exige .NET 10 na estação. A INSTALACAO e o USO já o declaram como limitação "só nesta prévia"; a PIZZA-PROJETO §10.2 promete instalação sem pré-requisitos. Solução aceita pelo mantenedor em 28/11/2026 no [ADR-043](2-decisoes/043-worker-e-docs-nativeaot.md): Worker e Docs em NativeAOT, implementação pendente (ver §18 e D-03).
- `[BLOCKED]` **Lançamento:** marco de 14/11/2026 com critérios em [BROTINHO-LANCAMENTO](4-entrega/BROTINHO-LANCAMENTO.md); piloto previsto para dezembro, condicionado à matriz manual (#118), ao candidato (#121) e à auditoria TST-28.

## 4. Pizza Jumbo

- `[VERIFIED]` **Definição vigente:** Brotinho + motor de documentos LibreOffice embutido pelo CI, versão e SHA-256 fixos, num processo isolado `Pizza.Docs` pelo LibreOfficeKit (ADR-034). Na v1.x, também o Vídeo com FFmpeg (ADR-026).
- `[VERIFIED]` **Conversão no catálogo:** `document.pdf` a partir de `.docx .doc .odt .rtf .xlsx .xls .ods .pptx .ppt .odp` (`ConverterCatalog.cs:102` e `:227`).
- `[PROPOSED]` **Lista completa por formato** (escritório entre si, PPTX → PNG, MD/EPUB → PDF, PDF → DOCX) no [plano de formatos](3-design/propostas/plano-formatos-pacotes.md).
- `[VERIFIED]` **Pacote medido:** 19.518 arquivos, 1.544,34 MiB extraído, 515,30 MiB em ZIP (montagem local com o manifesto do #122). Perfil com três idiomas projetado em cerca de 421 MiB `[ASSUMPTION]`.
- `[BLOCKED]` **Pacote validado:** #112, #113 e #122 abertos; `WORKER_CRASHED` intermitente em `DocumentTests` sem causa provada.
- `[ASSUMPTION]` O relatório de QA de 23/11 chama esta edição de "Família". Ver D-08.

## 5. Sabores profissionais

Todo o conteúdo desta seção é `[PROPOSED]` e vem só do Masterplan, via `STATUS.md` (Ondas 09 a 11) e o rascunho do Antigravity. Nenhum ADR, requisito, prancha ou teste existe.

| Sabor | Escopo citado | Onda |
| --- | --- | --- |
| CAD e Topografia | Transformação de coordenadas, scripts AutoCAD `.scr`, GeoJSON, KML | 09 |
| Automação Industrial | PLCopen XML, IEC 61131-3, Structured Text, AST intermediária | 10 |
| Infra & Dev | Dialetos SQL, `.env`, JSON, YAML, TOML, MikroTik `.rsc` | 11 |

**O que falta para virarem requisito** (registro G-04 a G-06):

1. Decisão de produto: o Jumbo passa a ser uma edição por profissão ou os sabores são cartuchos opcionais? Hoje o Jumbo é definido pelo motor de documentos (M-07).
2. Para cada sabor, o caso de uso real, as entradas e saídas, a tolerância de erro e a fonte de referência. Exemplo: em topografia, o datum e a precisão; em automação, qual dialeto e qual fabricante.
3. Ameaças próprias. `.env` e `.rsc` costumam ter segredos e senhas; o PRIV-16 e a SEC-70 se aplicam, e a saída não pode expor esses valores em log nem em aviso. Arquivos de CLP e scripts `.scr` podem ser executados por outro programa depois da conversão; uma conversão errada tem efeito físico.
4. Requisitos de isolamento (SEC-20) e limites (SEC-40 a 44) para cada parser novo.
5. A parte de Infra & Dev se sobrepõe à aba Web planejada (JSON, XML, CSV, Markdown) do adendo do ADR-039; é preciso decidir uma só casa.

## 6. Matriz de formatos

Fonte: `src/Pizza.Core/Conversions/ConverterCatalog.cs` em `4457c4c`. **B** = Brotinho e Jumbo; **J** = só Jumbo.

| Aba | Entradas aceitas | Saídas | Edição | Classe |
| --- | --- | --- | --- | --- |
| Imagem | `.jpg .jpeg .png .webp .tif .tiff .gif .avif .jxl` | JPG, PNG, WEBP, AVIF, JXL, PDF, TIFF, ICO, GIF (sem a própria origem) | B | `[VERIFIED]` |
| PDF | `.pdf` | Juntar, Dividir, Girar, Imagens, Texto | B | `[VERIFIED]` |
| Docs | `.docx` | TXT, HTML, MD | B | `[VERIFIED]` |
| Docs | `.xlsx` | CSV (uma por aba) | B | `[VERIFIED]` |
| Docs | `.docx .doc .odt .rtf .xlsx .xls .ods .pptx .ppt .odp` | PDF pelo motor | J | `[VERIFIED]` no catálogo; fidelidade por formato sem matriz executada |
| Áudio | `.mp3 .m4a .aac .flac .wav` | MP3, M4A (AAC ou ALAC), FLAC, WAV | B | `[VERIFIED]` |
| PDF | — | Comprimir, senha AES-256, PDF → DOCX (J) | B/J | `[PROPOSED]`, gates da Fase 6 |
| Web | JSON, XML, CSV, MD, HTML, fontes, legendas | Minificar, WOFF2, `.gz`, `.br` | B | `[PROPOSED]`, v1.x |
| Vídeo | MP4, MOV, MKV, WebM | MP4, WebM, AV1, GIF, extrair áudio | J | `[PROPOSED]`, v1.x |
| Áudio | OGG/Opus | — | J | `[PROPOSED]`, v1.x com FFmpeg |
| Imagem | HEIC | — | — | `[VERIFIED]` fora (SEC-45) |
| Sabores | §5 | §5 | ? | `[PROPOSED]` |

ICO é só saída. Os níveis de qualidade estão na §12.

## 7. Regras de negócio do legado

Todas `[VERIFIED]` nas SPECS ou no código. São o contrato de paridade de qualquer reescrita.

| Regra | Fonte |
| --- | --- |
| Saída na mesma pasta, mesmo nome, nova extensão; colisão vira `a (1).png`, `a (2).png`; nunca sobrescreve | FR-26, FR-27, ADR-009 |
| O original nunca é escrito, movido ou apagado | SEC-05, SEC-31 |
| Temporário oculto `.~pizza-<32 hex>.tmp` na pasta de destino, `CREATE_NEW`, rename por handle sem substituir, órfãos limpos por diário com File ID | SEC-30 a 37, `OutputNaming.cs:47` |
| O formato de origem não aparece como fatia | FR-06 |
| Arquivo sem conversão disponível não abre o menu; o arraste segue como cópia normal | FR-09 |
| Vários arquivos: mostra a quantidade e recusa sem copiar | FR-30, ADR-017 |
| Só as fatias que servem ao arquivo; nas outras abas, fatias apagadas com "Experimente a aba Y" | ADR-039 |
| Soltar na fatia converte com o nível padrão; sem opções, converte direto | FR-20, FR-21, ADR-027 |
| Metadados pessoais removidos por padrão; orientação, perfil de cor, DPI e título preservados; "Manter metadados" só em JPG, PNG e WEBP | PRIV-30 a 32, emenda FR-23 |
| JPEG → JPEG XL "Sem perda" guarda o JPEG original inteiro | ADR-040 |
| MotW: a saída herda o `ZoneId`, sem `HostUrl` nem `ReferrerUrl`; `Zone.Identifier` acima de 64 KiB dá `LIMIT_EXCEEDED` | SEC-35, ADR-036 |
| Limites: 2 GB de origem, 2 GiB de saída total por conversão, 100 MP, 2.000 páginas, 2 min de tempo ativo, 1,5 GB de RAM; PDF acima de 512 MB recusado | SEC-40 a 44, ADR-029, ADR-033, ADR-036 |
| Um Worker por arquivo; a saída só é finalizada depois que o Worker fecha o handle | ADR-019, SEC-29 |
| Pausar não consome o prazo; parar cancela e apaga o temporário | ADR-029, FR-29 |
| Antes de reduzir a taxa de áudio por limite do codec, o Pizza pergunta | PR #95, `IpcType.QualityOffer` |
| Desfazer atua só sobre a cópia criada pelo Pizza | `OutputUndo.cs`, `RecycleBin.cs` |
| Painel Arquivos guarda as 100 conversões da sessão, só em memória; canceladas não entram | FR-44 |
| Erro mostra o nome na tela e só o `fileId` no log | PRIV-17 |

**Desvios conhecidos da baseline** (Codex): o `Pizza.Docs` copia a entrada antes de conferir o tamanho (R-03, #113) e o residente não tem limite global de trabalhos pendentes (R-04).

## 8. Arquitetura atual (legado .NET 10)

| Peça | O que é | Classe |
| --- | --- | --- |
| `Pizza.exe` (projeto `Pizza.App`) | Residente NativeAOT; bandeja; gesto OLE com hook só de mouse; disco, painéis e avisos em GDI+ com desfoque próprio | `[VERIFIED]` |
| `Pizza.Worker.exe` | Conversor em AppContainer sem capabilities e Job Object (1,5 GB, sem filhos, `KILL_ON_JOB_CLOSE`); framework-dependent | `[VERIFIED]` |
| `Pizza.Docs.exe` | Host do LibreOfficeKit, só no Jumbo; framework-dependent | `[VERIFIED]` |
| `Pizza.Core` | Catálogo, contratos IPC, nomes de saída, orçamento de saída, geometria | `[VERIFIED]` |
| `Pizza.Converters` | libvips, libjxl, QPDF, PDFium, Media Foundation, `Pizza.Alac.dll` | `[VERIFIED]` |
| IPC | Pipes sem nome entregues só ao Worker; JSON de até 64 KB, campos desconhecidos rejeitados; handles em vez de caminhos | `[VERIFIED]` (ADR-021, SEC-13, SEC-15) |
| CI | Build, testes e NativeAOT; análise estática; CodeQL; prévia `.zip` com SHA256SUMS, SBOM e proveniência | `[VERIFIED]` (checks do #126; ADR-031) |

```mermaid
flowchart LR
    E["Explorer"] -->|"Ctrl + arraste (OLE)"| A["Pizza.exe<br/>residente NativeAOT, GDI+"]
    A -->|"abre origem só leitura<br/>cria temporário"| F["Sistema de arquivos"]
    A -->|"pipe sem nome + handles"| W["Pizza.Worker<br/>AppContainer, Job Object"]
    A -->|"pipe sem nome + handles"| D["Pizza.Docs<br/>só Jumbo, LibreOfficeKit"]
    W --> C["Pizza.Converters"]
    A -->|"valida e renomeia por handle"| S["Saída ao lado do original"]
```

Correções em relação ao rascunho anterior: o executável é `Pizza.exe`, não `Pizza.App.exe`; o desenho é GDI+, não Direct2D (ADR-023); há três processos, não dois, quando o Jumbo está presente.

## 9. Arquitetura pretendida (Masterplan V2.0)

Tudo `[PROPOSED]`. **Decisão do mantenedor em 28/11/2026 (D-01):** a Onda 01 é aprovada só como estudo medido, sem compromisso de migrar. `[VERIFIED]` no registro W00. A migração em si continua `[BLOCKED]` até um ADR com o resultado do estudo, e nenhum ADR vigente muda antes disso.

| Peça | Papel |
| --- | --- |
| `apps/pizza-ui` | Tauri v2, Svelte 5, TypeScript, SVG, shaders e tokens |
| `apps/pizza-cli` | CLI em Rust |
| `crates/pizza-contracts` | Tipos, esquemas e eventos |
| `crates/pizza-core` | Capability Registry, Conversion Planner, Job Manager |
| `crates/pizza-worker` | Executor com prazos, cancelamento e Rayon |
| `crates/pizza-formats` | Detecção por conteúdo, parsers e conversores |
| `crates/pizza-platform` | Hooks Win32, arraste do Explorer, bandeja, janelas sem moldura |
| `crates/pizza-wasm` | Cartuchos Extism/Wasmtime |
| `legacy/` | O código .NET como referência de paridade |

**Correspondência com o legado** (para a paridade): Capability Registry ↔ `ConverterCatalog`; Conversion Planner e Job Manager ↔ `ConversionRunner` e o `Gate` serial; `pizza-worker` ↔ `Pizza.Worker` com AppContainer e Job Object; `pizza-platform` ↔ `Overlay`, `RadialMenu` e o gesto OLE. Essa correspondência é minha, `[PROPOSED]`.

**Condições mínimas recomendadas** antes de seguir (detalhe na §6 do handoff): fatia vertical medida; orçamento de memória em ADR; isolamento demonstrado pelo sistema operacional; matriz de licenças; paridade por contrato.

## 10. Interface radial Liquid Glass

| Elemento | Valor | Classe |
| --- | --- | --- |
| Fatias por volta | 6 (`RadialMenu.SlotCount`) | `[VERIFIED]` |
| Raios do anel | interno 92, externo 168, meia abertura 27,5° (`RadialMenu.cs:10-13`), na escala de referência do disco de 380 px | `[VERIFIED]` |
| Detecção da fatia | Por ângulo e raio, não pela caixa (FR-05) | `[VERIFIED]` |
| Hover | Cresce cerca de 6%, sai 5 px, cor de destaque, brilho e sombra; texto 14 px/600 → 16 px/700; 180 ms ease (`Overlay.cs:39`) | `[VERIFIED]` |
| Miolo | Ícone, nome do arquivo e pontos das voltas; traços da aba | `[VERIFIED]` |
| Barra de abas | Acima do disco, numa janela própria que segue o disco; quatro abas hoje | `[VERIFIED]` |
| Faixa de níveis | Acima do disco, opção principal da fatia em hover | `[VERIFIED]` (ADR-027) |
| Bolha de vidro | Com franjas coloridas; cai para a versão sem franjas se passar do orçamento de quadro | `[VERIFIED]` (ADR-027) |
| Tamanho | Nasce com 1/15 da área útil do monitor; fator de 50% a 200% | `[VERIFIED]` (ADR-037) |
| Painel | Cantos 28 px, botões 12 px; régua de resolução de 20% a 100% | `[VERIFIED]` (`DiscRenderer.Panel.cs:23-24`, ADR-030) |
| Avisos | Cartões com cantos 20 px, botões 12 px; até 3 empilhados e "+N" | `[VERIFIED]` |
| Vidro | Cópia do trecho da tela atrás do menu, desfocada em meia resolução, só em memória e zerada ao fechar; raio de desfoque 11 | `[VERIFIED]` (ADR-023, `DiscRenderer.cs:46`, FASE-5) |
| Barra para seis abas | Versão B, 44 px, alvos de cerca de 65 × 44 px | `[PROPOSED]` (Fase 4d) |
| Vidro líquido | ADR-042, PR #105 | `[PROPOSED]` |
| Bolha com borda que distorce | Ideia pós v1.x | `[PROPOSED]` |
| Versão V2.0 | Svelte 5, SVG e shaders | `[PROPOSED]` (Onda 06) |

## 11. Gestos e atalhos

Todos `[VERIFIED]` nas SPECS, salvo indicação.

| Entrada | Efeito | Fonte |
| --- | --- | --- |
| Ctrl + arrastar arquivo | Abre o disco no cursor, na aba do tipo do arquivo. O Ctrl é lido só no início do arraste | FR-01, FR-03, SEC-02 |
| Arrastar sem Ctrl | Nada; arraste nativo intacto | FR-02 |
| Roda durante o arraste | Troca a aba; um entalhe = uma aba; frações de touchpad acumulam; percorre as voltas antes da próxima aba | FR-04, ADR-024 |
| Roda sobre a faixa de níveis | Troca o nível | ADR-027 |
| Soltar numa fatia | Converte com o nível marcado | FR-20 |
| Soltar num nível da faixa | Converte com aquele nível | ADR-027 |
| Soltar em outro lugar | Prepara o arquivo e mantém o menu aberto para escolher por clique, sem cópia física | ADR-025 |
| Clique na fatia ou no nível | Igual a soltar | ADR-025 |
| Botão direito na fatia | Abre o painel completo; sem opções, converte | ADR-025 |
| Esc durante o arraste | Cancela pelo próprio OLE, sem hook de teclado | SEC-03, ADR-016 |
| Esc depois da soltura, ou perder o foco | Cancela pela janela do Pizza | ADR-025 |
| 10 s sem interação | Fecha a escolha | ADR-025 |
| Enter no painel | Converte com o que está marcado | FR-20 |
| Tab, setas, Enter, Esc | Uso completo do painel e do menu da bandeja por teclado | NFR-06, FR-51 (meta; auditoria pendente) |
| Ctrl + roda sobre o disco, ou puxar a borda | Muda o tamanho de 50% a 200% | ADR-037 |
| Arrastar fora dos alvos | Move a janela | ADR-037 |
| Duplo clique na barra deslocada | Volta à posição padrão | ADR-037 |
| Ctrl + Esc | Abre o Menu Iniciar (efeito do Windows); por isso o menu orienta "Solte o Ctrl e aperte Esc" | ADR-016 |
| Atalhos globais de teclado | **Proibidos** (SEC-01). Qualquer proposta de atalho global exige ADR | SEC-01 |

## 12. Design system

| Item | Valor | Classe |
| --- | --- | --- |
| Linguagem | "Liquid Glass" adaptado ao Windows | `[VERIFIED]` |
| Tokens | Destaque `#2F6BFF`, texto `#0F1320`/`#1F2638`, fatia `#1A2140` de 20% a 8%, miolo branco 55%; Segoe UI Variable; 180 ms | `[VERIFIED]` na PIZZA-PROJETO §4.2; conferência completa contra o `DiscRenderer` não feita `[ASSUMPTION]` |
| Cantos | Fatias 9 px, botões 12 px, painel 28 px, cartões 20 px | `[VERIFIED]` |
| Movimento | Animações Sempre/Seguir o Windows/Nunca; giro de 24° em mola de 240 ms ao trocar de aba | `[VERIFIED]` (ADR-015) |
| Níveis de qualidade | JPG, WEBP e AVIF: Máxima 95, Alta 85, Equilibrada 75 (padrão), Compacta 60; JPG no Imagem → PDF com padrão 85; MP3 de 96 a 320 kbps (192); M4A de 64 a 320 kbps ou Sem perda (160) | `[VERIFIED]` (`ConverterCatalog.cs:118-212`) |
| Textos | Português do Brasil; recursos para tradução futura | `[VERIFIED]` (NFR-07) |
| Pranchas | Claro, 1600 × 1000, fundo único; telas do Pizza em claro e escuro lado a lado | `[VERIFIED]` |
| Tokens em arquivo único, design tokens V2.0 | Não existem; os valores estão no código | `[PROPOSED]` (Onda 06) |

**Pranchas sem exportação no repositório:** 4D-1, 4D-2, 5B-1, 5B-2, 5B-3, 6A-1 a 6A-3, 6B-1, AU-1 a AU-5 e MOV-1 existem no canvas original e faltam em `3-design/dossie/` (G-08).

## 13. Temas e acessibilidade

| Item | Situação | Classe |
| --- | --- | --- |
| Vidro claro e escuro | Implementados; validação manual ampla pendente | `[VERIFIED]` |
| Branco sólido sem transparência do Windows | Implementado | `[VERIFIED]` (ADR-023) |
| Alto contraste do Windows | Prancha 5B-1: sem vidro, desfoque, sombras ou franjas; cores *Janela*, *Texto da janela*, *Realce*; bordas de 2 px; cinza só no desativado. Nenhum código em `src/` | `[PROPOSED]`; pendente na Fase 5b |
| Paletas claras | Prancha 5B-3, código na Fase 8: Papel Sépia `#F4ECD8/#3B2F2F/#8B5E3C`, Pêssego e Bordô `#FFE9DE/#3A1F24/#7A1F3D`, Chá Verde e Oliva `#EEF2E0/#2E3324/#5B6B2F`, Areia Solar `#FFF1CC/#3A2A10/#C2410C`, e "Usar cores do sistema". A prancha declara contraste acima de 4,5:1 | `[PROPOSED]` |
| Hexadecimais do rascunho anterior (`#F5EFE0` e outros) | Não batem com a prancha nem com o código | `[DEPRECATED]` |
| Temas pastel em degradê | Fase 8 | `[PROPOSED]` |
| Contraste ≥ 4,5:1, inclusive sobre o vidro; cor nunca é o único sinal | Meta do NFR-06 e da PIZZA-PROJETO §2.4 | `[ASSUMPTION]` até auditoria |
| Teclado no painel, configurações e bandeja | Meta do NFR-06 | `[ASSUMPTION]` até auditoria |
| Leitor de tela anuncia avisos; nome completo das abas para o leitor | FR-40 a 42, barra de abas | `[ASSUMPTION]` até auditoria |
| Escala de 100% a 200%, vários monitores | NFR-08 | `[ASSUMPTION]` até a matriz manual |
| Alvos de 44 px | Podem ficar abaixo no tamanho padrão de 1/15 da tela | `[VERIFIED]` (ADR-037), risco de acessibilidade |
| WCAG 2.2 AA e seis temas | Masterplan, Onda 07 | `[PROPOSED]`. O NFR-06 vigente não cita WCAG |
| `prefers-reduced-motion` | Termo da web; o equivalente vigente é a opção Animações do ADR-015 | `[PROPOSED]` para a V2.0 |
| Interação por voz, dicas de uso | Ideias pós v1.x | `[PROPOSED]` |

## 14. Segurança

| Tema | Situação | Classe |
| --- | --- | --- |
| Modelo STRIDE T-01 a T-24 e riscos residuais | SPECS §4 | `[VERIFIED]` |
| Sem hook de teclado; hook de mouse com callback < 1 ms, sem I/O | SEC-01 a 04 | `[VERIFIED]` |
| Drop só `COPY` ou `NONE`; só `CF_HDROP` | SEC-05, SEC-06 | `[VERIFIED]` |
| Worker em AppContainer sem capabilities, Job Object, handles duplicados | SEC-20 a 29 | `[VERIFIED]` (SandboxTests 14/14 no SHA da tag, Codex) |
| libvips com operações não confiáveis bloqueadas e lista de decodificadores; formato real conferido pelo conteúdo; SVG renomeado recusado | SEC-45, V-04 | `[VERIFIED]` |
| JPEG XL decodificado pela libjxl no Worker com limites conferidos antes de alocar | SEC-45 adendo, ADR-040 | `[VERIFIED]` |
| Exceção de carregamento só para `Pizza.Alac.dll` | SEC-26, ADR-041 | `[VERIFIED]` |
| `SetDefaultDllDirectories`, ASLR, DEP, CFG, sem UAC | SEC-80 a 83 | `[ASSUMPTION]` até TST-28 |
| Documentos: só leitura, macros "Muito alta", conteúdo ativo bloqueado, perfil descartável | SEC-60, 62 a 64 | `[VERIFIED]` no desenho; `.doc`, `.xls`, `.ppt` binários entram no motor e merecem caso de teste próprio de macro `[ASSUMPTION]` |
| PDF de saída sem JavaScript, `OpenAction`, anexos | SEC-76 | `[BLOCKED]` com a Fase 6 |
| Senha de PDF | SEC-70 a 75 | `[BLOCKED]` com a Fase 6 |
| Atualização assinada Ed25519 + Authenticode + anti-rollback + validade | SEC-50 a 57 | `[BLOCKED]`; não implementada |
| Builds só pelo CI; SBOM das DLLs nativas | SPECS §11, FASE-5 | `[VERIFIED]` |
| Auditoria completa TST-28 e Strix em cópia | Fase 5c | `[BLOCKED]` |
| Binários de atualização e de envio de minidump dentro do motor do Jumbo | R-05 | `[VERIFIED]` como achado |
| Cartuchos WASM de terceiros | Nova fronteira de confiança sem modelo de ameaças | `[PROPOSED]`; ver §17 |

## 15. Privacidade

| Tema | Situação | Classe |
| --- | --- | --- |
| Inventário de dados LGPD e o que o Pizza não coleta | SPECS §3 | `[VERIFIED]` |
| Sem telemetria, conta, analytics ou SDK de rede | PRIV-01, PRIV-02 | `[VERIFIED]` |
| Única rede prevista: atualização; hoje nenhuma | PRIV-03, SEC-50 | `[VERIFIED]` |
| Sem dump nem relatório do Windows | PRIV-05, ADR-032; conferido no app em 12/11 (modo `0x8002`) | `[VERIFIED]` em 12/11; **regressão observada pelo Codex no TST-20 em `4457c4c`** `[BLOCKED]` |
| Logs só com IDs e códigos; `fileId` HMAC; mapa DPAPI; 30 dias | PRIV-10 a 17 | `[VERIFIED]` no contrato; ponta a ponta na TST-28 `[BLOCKED]` |
| Metadados | PRIV-30 a 32, #111 | `[VERIFIED]` |
| Vidro copia a tela só em memória e zera ao fechar; rascunhos fora do heap gerenciado | ADR-023, FASE-5 | `[VERIFIED]` |
| Notificações com sessão bloqueada esperam o desbloqueio | PRIV-18 | `[ASSUMPTION]` até TST-21 |
| Exportação de diagnóstico e "Limpar dados" | PRIV-20 a 24 | `[PROPOSED]` (Configurações) |
| Kit LGPD para o cliente (nota técnica, registro, respostas ao DPO) | SPECS Apêndices A a C | `[VERIFIED]` |
| Captura de tráfego de 24 h | TST-13 | `[BLOCKED]`, roda no PC do mantenedor |
| Área de transferência | O Pizza não lê (SPECS §3). O Masterplan cita "Clipboard" na Onda 05 | Conflito M-05 |

## 16. Performance

| Meta | Requisito | Medido | Classe |
| --- | --- | --- | --- |
| Memória privada do residente em repouso | NFR-01 < 20 MB | 7,8 MB ao abrir; 11,2 MB parado depois do uso (12/11, após correções); pico de 19,5 MB com uso real (11/11, antes delas) | `[VERIFIED]` em `d13c760` e seguintes; remedir no candidato |
| CPU em repouso | NFR-02 0% | 0 ms em 60 s | `[VERIFIED]` |
| Gesto até o menu | NFR-03 ≤ 100 ms | Mediana 87 ms, 8 de 9 gestos dentro; primeiro gesto 149 ms | `[VERIFIED]` |
| Imagem de 12 MP | NFR-04 < 1 s | JPG 0,32 s, PDF 0,37 s, PNG rápida 0,74 s; **acima:** PNG padrão 1,23 s, WEBP 1,91 s, AVIF 8,40 s | `[VERIFIED]`; o mantenedor escolheu só registrar |
| PDF Juntar/Dividir/Girar até 100 páginas | NFR-05 < 1 s | Não registrado | `[BLOCKED]` |
| Tempo do motor do Jumbo | — | 18 s completo e 12 s reduzido numa execução única | `[ASSUMPTION]`, amostra insuficiente |
| WebView2 em repouso | Masterplan ≤ 150 MB | Não medido | `[ASSUMPTION]`; conflita com NFR-01 (M-02) |

Fonte das medições: [FASE-5](4-entrega/FASE-5.md). As medições com fotos reais estão pendentes. A melhora de WEBP e AVIF por "esforço" do codificador está medida e não aplicada.

## 17. Extensibilidade

| Mecanismo | Situação | Classe |
| --- | --- | --- |
| Conversor novo = uma classe `IConverter` (`string? Convert(Stream, Stream, opções, progresso)`) e uma entrada no `ConverterCatalog`; menu e painel se montam do catálogo | `src/Pizza.Converters/IConverter.cs`, `ConverterCatalog.cs` | `[VERIFIED]` |
| Marca de motor: `DocumentEngine` esconde a fatia sem o motor; o FFmpeg ganhará a sua | ADR-039 | `[VERIFIED]` |
| Erros padronizados (`CORRUPTED`, `UNSUPPORTED`, `LIMIT_EXCEEDED` e outros) | SPECS §10.4 | `[VERIFIED]` |
| Catálogo fechado e compilado; sem carga de código de terceiros em tempo de execução | SEC-26, CLAUDE.md §2 | `[VERIFIED]` |
| Personalizar a pizza: ligar, desligar e ordenar abas e fatias | ADR-039, Fase 8 | `[PROPOSED]` |
| Políticas de TI para esconder conversores e ajustar limites | POL-02, POL-10 | `[PROPOSED]` |
| Cartuchos WASM (Extism/Wasmtime) e Capability Registry | Masterplan | `[PROPOSED]`. Exige ADR próprio, modelo de ameaças, origem e assinatura dos cartuchos, limites por cartucho e decisão sobre distribuição; conflita com o catálogo fechado e com "nenhum download além da atualização" (M-06) |
| CLI oficial | Masterplan | `[PROPOSED]`. Uma CLI recebe caminhos; as regras de SEC-15, SEC-31 e PRIV-16 precisam de equivalente para ela |

## 18. Distribuição

| Item | Situação | Classe |
| --- | --- | --- |
| Prévias 0.x pelo CI com SHA256SUMS, SBOM e proveniência | ADR-031 | `[VERIFIED]` |
| Dois ZIPs do mesmo commit (Brotinho e Jumbo) | #112 e #122 | `[BLOCKED]` |
| Manifestos `packaging/*.json` | Só no #122 | `[BLOCKED]` |
| Runtime .NET 10 exigido pelo Worker e pelo Docs | `Pizza.Worker.runtimeconfig.json` no pacote `1a86765`, sem `coreclr.dll` e `hostfxr.dll`; declarado como limitação da prévia em INSTALACAO e USO | `[VERIFIED]` |
| Worker e Docs em NativeAOT | Medido em 28/11/2026: Worker AOT com 17 arquivos e 45,0 MiB sem `.pdb` (+7,1 MiB), contra 114,6 MiB no self-contained; integração 116/116 fora do Docs e `DocumentTests` 9/9 com os binários AOT; no Windows Sandbox sem .NET e sem rede, 11/11 conversões em AOT e em self-contained, e o framework-dependent não abre | Decisão `[VERIFIED]`: [ADR-043](2-decisoes/043-worker-e-docs-nativeaot.md) aceito pelo mantenedor em 28/11/2026. Implementação `[BLOCKED]` até o PR do build; pacote do CI pendente |
| Instalador por usuário, MSI por máquina com ADMX, Run do usuário, desinstalação limpa | FR-70 a 73 | `[PROPOSED]` |
| Assinatura Authenticode (SignPath) | SPECS §11 | `[BLOCKED]` |
| Canais Estável e Beta; atualizador | Escolhidos; não implementados | `[PROPOSED]` |
| winget e Microsoft Store | Depois do v1.0 | `[PROPOSED]` |
| Pasta `4-distribuicao/<versao>/<canal>/<edicao>` com hash e manifesto | LEIA-ME da raiz; vazia | `[VERIFIED]` |
| Marca no INPI, registro de software, prazo de patente até 09/11/2027 | ROADMAP | `[PROPOSED]` |
| Pipeline multiplataforma | Onda 13 | `[PROPOSED]` |

## 19. Roadmap de 14 ondas

Fonte: `STATUS.md` do Antigravity (não rastreado), de 28/11/2026. Todas as ondas são `[PROPOSED]`, inclusive a ordem. A coluna "Relação com o vigente" é minha.

| Onda | Título | Portão citado | Relação com o planejamento vigente |
| --- | --- | --- | --- |
| 00 | Arqueologia, baseline e preservação | Tag, Dossiê e ADR | Em revisão. Tag e branch só locais; ADR sem número válido |
| 01 | Viabilidade e provas de conceito | Ctrl + arraste, janela Tauri, RAM, WASM | Equivale à etapa 1a da PIZZA-PROJETO e às provas da PORTABILIDADE. **Aprovada só como estudo em 28/11/2026 (D-01)**; início ainda não autorizado |
| 02 | Fundação, contratos e DevSecOps | Cargo workspace, CI, clippy/audit | O CI atual (CodeQL, análise estática, SBOM) é o patamar mínimo |
| 03 | Núcleo e pipeline de trabalhos | Planner, Job Manager, Registry, CLI | Paridade com `ConverterCatalog` e `ConversionRunner` |
| 04 | Motores de conversão do Brotinho | Conversores em Rust | Conflita com ADR-004, 033, 035 e 041 se trocar libvips, QPDF, PDFium, Media Foundation e ALAC (M-04) |
| 05 | Integração desktop Windows | Hooks Win32, arraste, bandeja, área de transferência | Hooks só de mouse (SEC-01); área de transferência conflita com a SPECS §3 (M-05) |
| 06 | Interface radial Liquid Glass | Svelte 5, centro, 6 fatias, barra, shaders | Conflita com ADR-003 e ADR-023 (M-03) |
| 07 | Temas, acessibilidade, configurações | Alto contraste, WCAG 2.2 AA, 6 temas | Pranchas 5B-1 e 5B-3 já propõem o conteúdo; WCAG é meta nova |
| 08 | Plataforma modular e Brotinho 1.0 | WASM, empacotamento, RC | **O Brotinho 1.0 já está planejado no legado para dezembro** (M-09) |
| 09 | Jumbo: CAD e Topografia | Coordenadas, `.scr`, GeoJSON, KML | Sem requisito (M-07) |
| 10 | Jumbo: Automação Industrial | PLCopen XML, IEC 61131-3, ST | Sem requisito (M-07) |
| 11 | Jumbo: Infra & Dev | SQL, `.env`, JSON/YAML/TOML, `.rsc` | Sobrepõe a aba Web (M-07) |
| 12 | Expansão multiplataforma | macOS e Linux | PORTABILIDADE prevê depois do Brotinho Windows validado (M-08) |
| 13 | Maturidade e distribuição | Multi-OS, assinatura, SBOM | SPECS §11 já exige assinatura e SBOM para o Estável do Windows |

**Lacuna:** as Fases 6 a 9 do legado (PDF completo, Documento, Produto, Piloto) não têm lugar no plano de ondas. Falta decidir se o legado segue até o Brotinho 1.0 em paralelo (D-02).

## 20. Governança multiagente

| Item | Regra vigente | Classe |
| --- | --- | --- |
| Precedência | Segurança e ação irreversível > estilo; texto persistido em prosa normal; perguntas uma por vez; `/plan` exige leitura antes; `SEC-`/`PRIV-` entram na auditoria | `[VERIFIED]` (AGENTS.md) |
| Claude Code principal | Orquestra, revisa, faz merge na `main`, roda a auditoria de segurança | `[VERIFIED]` (AGENTS.md) |
| Subagentes do Claude | Implementam em `2-ramos/<faixa>/<tarefa>` com `TAREFA.md` → `RESULTADO.md`; sem merge; sem mexer em `SEC-`/`PRIV-` (exceção autorizada em 20/11/2026) | `[VERIFIED]` |
| Antigravity (Gemini) | Executa nos worktrees; não faz merge; não edita fora do próprio worktree | `[VERIFIED]` (AGENTS.md, GEMINI.md) |
| Codex | Revisões e frentes próprias (#107, #118, revisão da Onda 00), com worktrees fora de `Pizza/2-ramos` | `[VERIFIED]` na prática; **papel ausente do AGENTS.md** (G-10) |
| Divisão do Masterplan | Claude: governança, revisão, auditoria e portões; Antigravity: execução e evidência; Codex: paridade, migração sintática e fixtures | `[PROPOSED]` |
| Uma frente, um responsável pela escrita | LEIA-ME da raiz; `QUADRO.md` em `.coordenacao` | `[VERIFIED]` |
| Gerenciador de worktrees | `tools/gerenciar-worktrees.ps1` (`New-PizzaWorktree`, `Remove-PizzaWorktree`, `Test-PizzaWorktrees`) | `[VERIFIED]` |
| Merge | Só com CI verde, causa provada e validação do mantenedor | `[VERIFIED]` |
| Decisão | Mudança de decisão vira ADR em `2-decisoes/`; ADR fica "Proposta" até o mantenedor aprovar | `[VERIFIED]` (PIZZA-PROJETO Parte 0, CLAUDE.md §5) |
| Evidência | Sem "pronto" sem verificação na mesma rodada; SHA por evidência | `[VERIFIED]` (CLAUDE.md §4) |
| Desvio observado | Os rascunhos da Onda 00 foram escritos direto no checkout `1-main`, sem ramo nem worktree, contra o GEMINI.md | `[VERIFIED]` (`git status` do `1-main`); G-11 |
| Ondas e portões | Cada onda termina com handoff em `docs/handoffs/` e aprovação humana | `[PROPOSED]` (Masterplan); `handoffs/` não está na cascata 5S (G-12) |

---

## 21. Contradições entre decisões vigentes e o Masterplan V2.0

Nenhuma destas foi resolvida nesta onda. A decisão vigente vale até o mantenedor aprovar um ADR novo.

| ID | Decisão vigente | Masterplan | Gravidade | Encaminhamento |
| --- | --- | --- | --- | --- |
| M-01 | Reescrita em Rust não decidida; Windows primeiro; macOS e Linux depois do Brotinho (PORTABILIDADE). ADR-026 descartou Rust nos motores de vídeo | Rust + Tauri no núcleo inteiro, multiplataforma | Alta | D-01 decidido: só estudo. A contradição fica aberta até o ADR com o resultado da Onda 01 |
| M-02 | NFR-01: residente < 20 MB de memória privada; medido 7,8 a 11,2 MB | Até 150 MB com WebView2 em repouso | Alta | D-04 |
| M-03 | ADR-003 (NativeAOT + Win32) e ADR-023 (GDI+ e desfoque próprio, cópia da tela só em memória) | Tauri v2, Svelte 5, SVG, shaders | Alta | D-01; o vidro na WebView precisa repetir a garantia de privacidade da cópia da tela |
| M-04 | ADR-004 libvips, ADR-033 QPDF/PDFium, ADR-035 Media Foundation, ADR-041 ALAC Apple; ADR-005 sem AGPL | Conversores nativos em Rust (`image`, `lopdf`, `symphonia` citados no plano) | Alta | Matriz de capacidade, paridade e licença por formato antes de qualquer troca |
| M-05 | SEC-01 sem hook de teclado; SPECS §3 "não coleta área de transferência"; PRIV-16 | Onda 05 cita "Win32 hooks" e "Clipboard" | Alta, privacidade | Esclarecer o que se pretende com a área de transferência; se for ler, exige ADR, novo item no inventário LGPD e requisito `PRIV-` |
| M-06 | Catálogo fechado; SEC-26; ADR-019 "nenhum download além da atualização"; CLAUDE.md §2 "cada dependência é superfície de ataque" | Cartuchos WASM de terceiros | Alta | ADR com modelo de ameaças, assinatura e distribuição dos cartuchos |
| M-07 | ADR-034: Jumbo = Brotinho + motor de documentos. Público sem setor (PIZZA-PROJETO §1.3) | Jumbo com sabores por profissão | Média | D-05 |
| M-08 | PIZZA-PROJETO §1.5 deixa macOS e Linux fora; PORTABILIDADE dá a ordem | Onda 12 | Média | Onda 12 deve citar a PORTABILIDADE e seus critérios |
| M-09 | Brotinho 1.0 no legado, piloto em dezembro (BROTINHO-LANCAMENTO, PREVISAO-DE-ENTREGA do #120) | Brotinho 1.0 só na Onda 08, na nova arquitetura | Alta, produto | D-02 |
| M-10 | Numeração única de ADRs em `2-decisoes/` | ADR-001 em `docs/adr/` | Média | Renumerar e mover (D-06) |
| M-11 | Dois processos (ADR-002), hoje três | `pizza-core` + `pizza-worker` + UI na WebView: número e fronteira de processos não definidos | Média | O ADR de migração deve desenhar as fronteiras de confiança equivalentes à SPECS §4.2 |
| M-12 | Prévias e Estável só pelo CI com SBOM e proveniência (ADR-031) | Pipeline multi-OS na Onda 13 | Baixa | Compatível; manter o critério desde a Onda 02 |
| M-13 | Papéis em AGENTS.md: Claude, subagentes e Antigravity | Inclui o Codex | Baixa | Atualizar AGENTS.md por PR de governança (#107 já trata o tema) |

## 22. Riscos arquiteturais

| ID | Risco | Gravidade | Classe |
| --- | --- | --- | --- |
| R-01 | Reescrita decidida sem fatia vertical e sem orçamento de memória | Alta | `[BLOCKED]` |
| R-02 | Dump observado no TST-20 em `4457c4c` | Alta | `[BLOCKED]` |
| R-03 | `Pizza.Docs` copia a entrada antes de conferir o tamanho | Alta | `[BLOCKED]` (#113) |
| R-04 | Sem limite global de trabalhos pendentes no residente | Média | `[ASSUMPTION]` |
| R-05 | Binários de atualização, minidump e Python no motor do Jumbo | Média | `[VERIFIED]` |
| R-06 | Runtime .NET 10 exigido na estação | Alta | `[VERIFIED]`; mitigação aceita no ADR-043, a implementar |
| R-07 | `WORKER_CRASHED` intermitente sem causa | Média | `[BLOCKED]` |
| R-08 | Refs de preservação só locais e sem assinatura | Média | `[VERIFIED]` |
| R-09 | Duas bases de código em paralelo (legado até o Brotinho 1.0 e a nova) dobram correções de segurança | Alta | `[ASSUMPTION]` |
| R-10 | Perda das garantias do AppContainer se o executor V2.0 depender só da segurança de memória do Rust | Alta | `[ASSUMPTION]` |
| R-11 | WebView2 é runtime externo, atualizado pelo Windows e fora do SBOM do Pizza | Média | `[ASSUMPTION]` |
| R-12 | Cartuchos WASM abrem distribuição de código de terceiros | Alta | `[PROPOSED]` |
| R-13 | Parsers dos sabores lidam com segredos (`.env`, `.rsc`) e com arquivos que comandam máquinas (CLP, `.scr`) | Alta | `[PROPOSED]` |
| R-14 | Fonte primária do Masterplan inacessível aos agentes | Média | `[BLOCKED]` |

## 23. Fontes consultadas

| Fonte | Onde |
| --- | --- |
| AGENTS.md, CLAUDE.md, GEMINI.md, LEIA-ME da raiz | Repositório e raiz do workspace |
| PIZZA-PROJETO, SPECS, ROADMAP, PORTABILIDADE | `docs/1-produto/` |
| ADRs citados e índice | `docs/2-decisoes/` |
| Dossiê visual e plano de formatos | `docs/3-design/`; canvas original do Claude Design (listagem e pranchas 5B-1 e 5B-3) |
| FASE-5, BROTINHO-LANCAMENTO | `docs/4-entrega/` |
| Rascunhos da Onda 00 do Antigravity | `1-main/docs/` não rastreados: `DOSSIE.md`, `STATUS.md`, `adr/001-migracao-rust-tauri.md`, `handoffs/W00-ANTIGRAVITY-ARQUEOLOGIA.md` |
| Plano e walkthrough do Antigravity | `masterplan-onda00-plano.md`, `walkthrough.md`, fora do repositório |
| Revisão do Codex | `3-validacao/revisao-onda-00-20261128/` |
| Fundamentos e previsão de entrega | PR #120 |
| Medição de pacotes e candidato | `3-validacao/peso-jumbo-20261123/`, `3-validacao/1a86765…/` |
| Código | `src/` em `4457c4c`: `ConverterCatalog`, `ConverterRegistry`, `IConverter`, `RadialMenu`, `Overlay`, `DiscRenderer`, `OutputNaming`, `PendingOutput`, `.csproj` |
| Coordenação | `.coordenacao/QUADRO.md` |
| GitHub | `gh pr list` e checks do #126 em 28/11/2026 |

**Não acessado:** o documento Masterplan V2.0 original, as conversas que o geraram e qualquer registro de aprovação da migração pelo mantenedor. Nada aqui foi tirado dessas fontes.
