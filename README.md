<div align="center">

![Pizza: ilustração vetorial animada do menu circular sobre fachada.jpg, com ícones das abas e conversão para WEBP](docs/3-design/imagens/pizza-capa.svg)

[![CI](https://github.com/GuiTiburcio/Pizza/actions/workflows/ci.yml/badge.svg)](https://github.com/GuiTiburcio/Pizza/actions/workflows/ci.yml)
[![CodeQL](https://github.com/GuiTiburcio/Pizza/actions/workflows/codeql.yml/badge.svg)](https://github.com/GuiTiburcio/Pizza/actions/workflows/codeql.yml)
![Windows 10 e 11](https://img.shields.io/badge/Windows-10%20%7C%2011-1A2140?style=flat-square&logo=windows&logoColor=white)
![.NET 10 NativeAOT](https://img.shields.io/badge/.NET_10-NativeAOT-2F6BFF?style=flat-square&logo=dotnet&logoColor=white)
![Status: prévia de desenvolvimento](https://img.shields.io/badge/status-pr%C3%A9via_de_desenvolvimento-1A2140?style=flat-square)
[![GPL-3.0](https://img.shields.io/badge/licen%C3%A7a-GPL--3.0-2F6BFF?style=flat-square)](LICENSE)

<samp>CONVERSOR DE ARQUIVOS &nbsp; / &nbsp; WINDOWS 10 E 11 &nbsp; / &nbsp; PROCESSAMENTO LOCAL</samp>

**Ctrl + arrastar. Solte onde estiver. Clique no formato.**

*Afinal, tudo acaba em pizza.*

*"A perfeição não é alcançada quando não há mais nada a ser incluído. A perfeição é alcançada quando não há mais nada a ser retirado."* — Antoine de Saint-Exupéry

Conversor de arquivos para Windows com menu circular, processamento local e arquivo original preservado.

[![Baixar a prévia](https://img.shields.io/github/v/release/GuiTiburcio/Pizza?include_prereleases&label=baixar%20pr%C3%A9via&color=2F6BFF&style=for-the-badge)](https://github.com/GuiTiburcio/Pizza/releases)

[Baixar](https://github.com/GuiTiburcio/Pizza/releases) · [Instalar](docs/5-operacao/INSTALACAO.md) · [Guia de TI](docs/5-operacao/TI-GPO.md) · [Como usar](docs/5-operacao/USO.md) · [Dossiê e design](docs/3-design/dossie/README.md) · [Documentação](docs/README.md) · [Próximas etapas](docs/1-produto/ROADMAP.md)

</div>

## O que é o Pizza

O Pizza abre um menu de formatos quando você começa a arrastar um arquivo segurando Ctrl. Você pode soltar o mouse em qualquer posição e escolher com um clique, ou arrastar diretamente até uma fatia. A saída fica ao lado do original.

O projeto está em **prévia de desenvolvimento**. Há conversores de Imagem, operações de PDF, documentos e áudio implementados; isso não significa que as quatro abas já tenham aceite de lançamento. Consulte os [critérios e as pendências do Brotinho](docs/4-entrega/BROTINHO-LANCAMENTO.md). Instaladores assinados e atualização automática ainda não estão disponíveis.

## Como funciona

<p align="center">
  <img src="docs/3-design/imagens/fluxo.svg" width="100%" alt="Referência animada do Dossiê: seleção do arquivo, Ctrl e arrastar, menu circular, escolha de PNG, opções, conversão e arquivo novo. Alterna os temas claro e escuro." />
</p>

**Referência de design:** fluxo completo do arquivo ao arquivo novo, em 14 segundos por tema (28 segundos para os dois). A animação reproduz o Dossiê; não é uma gravação do aplicativo nem uma demonstração interativa. As abas Vídeo e Web apagadas e a disposição das fatias pertencem à referência visual, não ao catálogo desta prévia.

[Ver animação em tamanho original](docs/3-design/imagens/fluxo.svg) · [Consultar o Dossiê](docs/3-design/dossie/README.md)

<details>
<summary><b>Ver fluxo estático gerado pelo aplicativo — claro e escuro</b></summary>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/3-design/imagens/fluxo/fluxo-escuro.png">
  <img src="docs/3-design/imagens/fluxo/fluxo-claro.png" alt="Fluxo do Pizza em seis passos. 1: com Ctrl segurado, o menu abre na aba Imagem sobre fachada.jpg, com as fatias PNG, WEBP, AVIF, PDF, TIFF e ICO. 2: com o cursor no WEBP, a fatia cresce e a faixa Qualidade do WEBP mostra Máxima, Alta, Equilibrada (padrão) e Compacta. 3: depois de soltar fora das fatias, o menu continua aberto e pede um clique. 4: o botão direito abre o painel com a qualidade, Manter metadados e os botões Cancelar e Converter. 5: o aviso de progresso mostra 62%, o tempo e os botões de pausa e parar. 6: o aviso de conclusão mostra fachada.webp, com Abrir, Mostrar na pasta e Desfazer.">
</picture>

Estas imagens são geradas pelo código de desenho do app (`dotnet run --project tools/Pizza.UiPreview -- --readme docs/3-design/imagens`).

</details>

1. Abra o Pizza; ele fica na bandeja do Windows.
2. Segure **Ctrl** e comece a arrastar um arquivo no Explorer ou na área de trabalho. O menu abre na aba do tipo do arquivo.
3. Passe sobre um formato: a fatia cresce e a faixa acima do disco mostra os níveis, como a qualidade. A roda troca o nível sobre a faixa e troca a aba sobre o disco.
4. Solte numa fatia ou num nível para converter, ou solte **onde estiver**: o menu fica aberto para você escolher com um clique. O botão direito na fatia abre todas as opções.
5. Acompanhe o progresso no aviso, com tempo e pausa. No fim, abra a saída, mostre-a na pasta ou desfaça. **Esc** fecha o menu sem converter.

O menu do ícone da bandeja dá acesso a **Arquivos...**, com o histórico da sessão, e **Sair**.

## Visual

O Pizza segue o [Dossiê do projeto](docs/3-design/dossie/README.md): vidro translúcido ("Liquid Glass" adaptado ao Windows), temas claro e escuro que seguem o sistema, fonte Segoe UI Variable e movimentos curtos (hover em 180 ms, giro de aba e bolha de vidro em mola de 240 ms, sem quique), com a opção de reduzir as animações.

| Token | Cor | Uso |
| --- | --- | --- |
| Destaque | ![#2F6BFF](https://img.shields.io/badge/%20-2F6BFF?style=flat-square) `#2F6BFF` | Fatia em hover, botão principal, progresso |
| Texto | ![#0F1320](https://img.shields.io/badge/%20-0F1320?style=flat-square) `#0F1320` · ![#1F2638](https://img.shields.io/badge/%20-1F2638?style=flat-square) `#1F2638` | Títulos e rótulos das fatias no tema claro |
| Fatia | ![#1A2140](https://img.shields.io/badge/%20-1A2140?style=flat-square) `#1A2140` | Preenchimento das fatias, de 20% a 8% de opacidade |
| Miolo | ![#FFFFFF](https://img.shields.io/badge/%20-FFFFFF?style=flat-square) branco a 55% | Centro do disco, com o arquivo |

## Formatos desta prévia

| Entrada | Saída |
| --- | --- |
| JPG/JPEG, PNG, WEBP, AVIF, TIFF/TIF e GIF | JPG, PNG, WEBP, AVIF, PDF, TIFF, ICO e GIF |
| PDF | Juntar, dividir e girar páginas |
| DOCX | TXT e HTML |
| XLSX | CSV, um arquivo por planilha |
| MP3, M4A, AAC, FLAC e WAV | MP3, M4A/AAC ou ALAC, FLAC e WAV |

O catálogo omite conversões para o mesmo formato quando não há operação correspondente. GIFs são tratados como imagem estática nesta etapa. HEIC, BMP e vídeo ficam fora desta prévia. Juntar PDFs aceita várias entradas; isso não representa conversão genérica em lote. DOCX → Markdown continua planejado. DOCX/XLSX/PPTX → PDF depende do motor opcional do Pizza Jumbo, separado do Brotinho.

<details>
<summary><b>Validação de Áudio</b></summary>

<br>

Os [testes do PR #84](https://github.com/GuiTiburcio/Pizza/pull/84) preservam integralmente o PCM ALAC nos casos de pacote completo/parcial, silêncio final, 16/24 bits e mono/estéreo/seis canais. Uma hora de áudio converteu em 94,77 s na CI, com hash do PCM preservado na releitura. O [PR #95](https://github.com/GuiTiburcio/Pizza/pull/95) exige confirmação antes de usar bitrate menor. Isso não substitui a matriz manual do candidato de lançamento nem valida todas as combinações de efeitos e conversões com perda; ver [critérios do Brotinho](docs/4-entrega/BROTINHO-LANCAMENTO.md).

</details>

## Duas edições: Brotinho e Jumbo

O Pizza é pensado em duas edições, que compartilham o mesmo código. Por enquanto só existem [prévias de desenvolvimento](https://github.com/GuiTiburcio/Pizza/releases); nenhuma edição tem versão de lançamento.

| Edição | O que reúne | Situação |
| --- | --- | --- |
| **Pizza Brotinho** | Imagem, PDF, documentos simples (DOCX → TXT/HTML, XLSX → CSV) e Áudio, tudo com o próprio código e bibliotecas embutidas | Prévia de desenvolvimento; [critérios de lançamento](docs/4-entrega/BROTINHO-LANCAMENTO.md) em aberto |
| **Pizza Jumbo** | Tudo do Brotinho, mais o motor de documentos embutido, isolado e sem rede, para conversões como DOCX/XLSX/PPTX → PDF | Em validação; vídeo apenas planejado para a v1.x |

A divisão está no [ADR-039](docs/2-decisoes/039-formatos-por-pacote-e-fatias-incompativeis.md) e nas [SPECS](docs/1-produto/SPECS.md).

**Portfólio:** o código, os testes, o [dossiê](docs/3-design/dossie/README.md) e os PRs mostram a evolução do projeto. Recursos planejados não são apresentados como entregues. As versões para [macOS e Linux](docs/1-produto/PORTABILIDADE.md) ainda estão no roteiro, sem data prometida.

## Processamento local

- Sem conta, telemetria ou upload de arquivos.
- Original aberto somente para leitura; nomes existentes recebem um número, sem sobrescrever.
- Conversor em processo isolado do Windows, sem rede, recebendo os arquivos por handles.
- Metadados pessoais removidos por padrão; preservação opcional nos formatos compatíveis.
- Registros técnicos locais sem nomes ou conteúdo dos arquivos.

Requisitos e limites estão nas [SPECS](docs/1-produto/SPECS.md). Recursos futuros descritos ali não representam funcionalidades já entregues; veja o [roteiro](docs/1-produto/ROADMAP.md).

## Experimentar e desenvolver

Os builds de desenvolvimento são produzidos pelo [GitHub Actions](https://github.com/GuiTiburcio/Pizza/actions/workflows/ci.yml). Abra uma execução bem-sucedida e baixe o artefato **pizza-win-x64**. Consulte os [requisitos e o preparo do Worker](docs/5-operacao/USO.md).

Para desenvolver, use Windows x64, **.NET 10 SDK** e **Visual Studio Build Tools com Desenvolvimento para desktop com C++**, exigido pelo NativeAOT:

```powershell
dotnet restore Pizza.slnx --locked-mode
dotnet build Pizza.slnx -c Release --no-restore
dotnet test Pizza.slnx -c Release --no-build
```

Para gerar uma cópia local de teste:

```powershell
.\tools\publicar-dev.ps1
```

Builds locais são para desenvolvimento. A distribuição oficial deve vir do CI. Veja [como contribuir](.github/CONTRIBUTING.md).

## Organização

| Pasta | Conteúdo |
| --- | --- |
| `src/Pizza.App` | Residente NativeAOT: bandeja, gesto, menu, painéis e notificações |
| `src/Pizza.Core` | Estados, geometria, catálogo, IPC e gravação segura |
| `src/Pizza.Converters` | Conversores executados pelo Worker |
| `src/Pizza.Worker` | Processo de conversão isolado |
| `tests` | Testes unitários, do drop, conversores e isolamento real |
| `docs` | Dossiê, especificações, uso, design e decisões |
| `tools` | Publicação de desenvolvimento, sons e verificação de logs |

## Como o projeto está organizado

O projeto segue três fluxos, e o nome das pastas mostra qual é qual.

- **Cascata (docs):** a documentação está na ordem em que o projeto é pensado: produto → decisões → design → entrega → operação → segurança → melhoria. O mapa está em [docs/README.md](docs/README.md).
- **Cadeia (src):** são dois desenhos diferentes. Em **tempo de execução**, `Pizza.App` (o residente, que recebe o gesto e o arquivo) fala por IPC com o `Pizza.Worker` (processo isolado em AppContainer), que chama o `Pizza.Converters` (os conversores); o `Pizza.Docs` é o motor de documentos, também isolado. Nas **referências de projeto .NET**, o `Pizza.Core` (estados, geometria, IPC) é a base e não referencia ninguém: `Pizza.App`, `Pizza.Converters` e `Pizza.Docs` referenciam o Core, e o `Pizza.Worker` referencia o Core e o Converters.
- **Paralelo (trabalho):** um worktree e um ramo por tarefa, e o merge na `main` só com o CI verde. O processo completo está em [docs/7-melhoria/TI-360.md](docs/7-melhoria/TI-360.md).

## Inspiração

O Pizza nasceu depois que vi, por acaso, um vídeo no **TikTok**. Gostei da ideia de converter arquivos com um menu circular e decidi criar minha própria implementação para Windows. O vídeo inspirou o conceito; este repositório registra a construção do meu projeto. O nome vem do formato do menu, que lembra uma pizza fatiada, e do ditado "afinal, tudo acaba em pizza": aqui, todo arquivo arrastado acaba nela.

O link e o autor do vídeo ainda não foram identificados. Quando eu localizar a referência, adicionarei o crédito aqui. O planejamento e o design foram elaborados com o auxílio do Claude; o desenvolvimento conta com apoio do Claude e do Codex.

## Créditos e colaboradores

| Participação | Crédito |
| --- | --- |
| Idealização, decisões de produto e manutenção | [Guilherme Tiburcio](https://github.com/GuiTiburcio) |
| Apoio ao planejamento, design e desenvolvimento | [Claude / Claude Design](https://claude.ai/) |
| Apoio ao desenvolvimento, testes, revisão de código e organização do repositório | [Codex / OpenAI](https://github.com/openai/codex) |

Claude e Codex são as ferramentas de IA utilizadas na construção do projeto. As contribuições assistidas pelo Codex também recebem crédito de coautoria nos commits correspondentes.

## Dossiê e demonstração

O [**Pizza — Dossiê do Projeto**, criado no Claude Design](https://claude.ai/artifact/LMrbTPnaY6EbVK1UPjcVDs#page-dcb81aee8d83), reúne a referência visual do projeto. As [pranchas do dossiê](docs/3-design/dossie/README.md) também estão neste repositório, sem precisar de login no Claude. O que foi descartado no caminho, e por quê, está em [ideias descartadas](docs/7-melhoria/ideias-descartadas/README.md).

Uma demonstração prática em vídeo está planejada. Uma experiência interativa no navegador também está em planejamento, sem publicação ou data prometida. Consulte o [plano da demonstração](docs/3-design/DEMO-GITHUB-PAGES.md).

## Contribuição e licença

Leia [CONTRIBUTING.md](.github/CONTRIBUTING.md); vulnerabilidades devem seguir [SECURITY.md](.github/SECURITY.md).

Código sob [GPL-3.0](LICENSE). Dependências e licenças estão descritas em [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
