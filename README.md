<div align="center">

# Pizza

![Pizza: menu circular animado, com abas Imagem, PDF, Docs e Áudio, escolha de qualidade e conversão de fachada.jpg para WEBP](docs/3-design/imagens/pizza-capa.svg)

**Converta arquivos num gesto.**

Ctrl + arrastar. Solte onde estiver. Clique no formato.

**Prévia de desenvolvimento** · Windows 10 e 11 · .NET 10 · [GPL-3.0](LICENSE)

[![CI da main](https://github.com/GuiTiburcio/Pizza/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/GuiTiburcio/Pizza/actions/workflows/ci.yml)
[![CodeQL da main](https://github.com/GuiTiburcio/Pizza/actions/workflows/codeql.yml/badge.svg?branch=main)](https://github.com/GuiTiburcio/Pizza/actions/workflows/codeql.yml)

**[Baixar prévia](https://github.com/GuiTiburcio/Pizza/releases)** · [Instalação](docs/5-operacao/INSTALACAO.md) · [Como usar](docs/5-operacao/USO.md) · [Dossiê](docs/3-design/dossie/README.md)

[Como funciona](#como-funciona) · [Formatos](#formatos-desta-prévia) · [Edições](#duas-edições-brotinho-e-jumbo) · [Privacidade](#processamento-local) · [Desenvolvimento](#experimentar-e-desenvolver)

*Afinal, tudo acaba em pizza.*

</div>

## O que é o Pizza

O Pizza abre um menu de formatos quando você começa a arrastar um arquivo segurando Ctrl. Você pode soltar o mouse em qualquer posição e escolher com um clique, ou arrastar diretamente até uma fatia. A saída fica ao lado do original.

O projeto está em **prévia de desenvolvimento**. Há conversores de Imagem, operações de PDF, documentos e áudio implementados; isso não significa que as quatro abas já tenham aceite de lançamento. Consulte os [critérios e as pendências do Brotinho](docs/4-entrega/BROTINHO-LANCAMENTO.md). Instaladores assinados e atualização automática ainda não estão disponíveis.

## Como funciona

<p align="center"><img src="docs/3-design/imagens/fluxo.svg" alt="Fluxo do Pizza em seis passos, alternando tema claro e escuro: seleciona fachada.jpg, segura Ctrl e arrasta, o disco abre na aba Imagem, passa o mouse na fatia PNG, solta e abrem as opções, escolhe e converte, e fachada.png aparece ao lado do original" width="100%"></p>

**Referência do Dossiê:** a animação ilustra o fluxo completo em 14 segundos por tema (28 segundos para o ciclo claro e escuro). É uma referência de design, não uma gravação da prévia. As fatias e abas desativadas da referência não representam o catálogo atual.

[Ver fluxo em tamanho original](docs/3-design/imagens/fluxo.svg) · [Ver Dossiê](docs/3-design/dossie/README.md)

<details>
<summary>Ver captura estática do menu</summary>

![Menu do Pizza em uma captura estática](docs/3-design/imagens/menu.png)

</details>

1. Abra o Pizza; ele fica na bandeja do Windows.
2. Segure **Ctrl** e comece a arrastar uma imagem no Explorer ou na área de trabalho.
3. Solte o mouse **onde estiver**. A Pizza continua aberta para você clicar no formato. Soltar diretamente numa fatia também funciona.
4. Use a roda para ver mais opções. Os pontos do miolo indicam as voltas quando a aba tem mais de seis formatos.
5. Escolha as opções, quando houver, e confirme. **Esc** cancela; depois da soltura, clicar em outro aplicativo também fecha o menu.

O cartão de resultado permite abrir a saída ou mostrá-la na pasta. O menu do ícone dá acesso a **Arquivos...**, com o histórico da sessão, e **Sair**.

## Identidade visual

![Paleta do Dossiê: destaque azul, texto, texto secundário, fatia e miolo](docs/3-design/imagens/paleta-readme.svg)

Liquid Glass adaptado ao Windows: vidro translúcido, temas claro e escuro, Segoe UI Variable e movimentos curtos com opção de reduzir animações. Os tokens da paleta são os mesmos da referência de design; as opacidades e interações estão documentadas no [Dossiê](docs/3-design/dossie/README.md).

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
<summary>Validação técnica de Áudio</summary>

os [testes do PR #84](https://github.com/GuiTiburcio/Pizza/pull/84) preservam integralmente o PCM ALAC nos casos de pacote completo/parcial, silêncio final, 16/24 bits e mono/estéreo/seis canais. Uma hora de áudio converteu em 94,77 s na CI, com hash do PCM preservado na releitura. O [PR #95](https://github.com/GuiTiburcio/Pizza/pull/95) exige confirmação antes de usar bitrate menor. Isso não substitui a matriz manual do candidato de lançamento nem valida todas as combinações de efeitos e conversões com perda; ver [critérios do Brotinho](docs/4-entrega/BROTINHO-LANCAMENTO.md).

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

[Documentação](docs/README.md) · [Guia de TI e GPO](docs/5-operacao/TI-GPO.md) · [Roadmap](docs/1-produto/ROADMAP.md)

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

As contribuições assistidas por Claude e Codex recebem os créditos correspondentes quando registrados nos commits. As decisões de produto e a aprovação de integração permanecem com o mantenedor.

## Dossiê e demonstração

O [**Pizza — Dossiê do Projeto**, criado no Claude Design](https://claude.ai/artifact/LMrbTPnaY6EbVK1UPjcVDs#page-dcb81aee8d83), reúne a referência visual do projeto. As [pranchas do dossiê](docs/3-design/dossie/README.md) também estão neste repositório, sem precisar de login no Claude. O que foi descartado no caminho, e por quê, está em [ideias descartadas](docs/7-melhoria/ideias-descartadas/README.md).

Uma demonstração prática em vídeo e uma simulação interativa no navegador estão planejadas, sem data prometida. Consulte o [plano GitHub Pages](docs/3-design/DEMO-GITHUB-PAGES.md).

## Contribuição e licença

Leia [CONTRIBUTING.md](.github/CONTRIBUTING.md); vulnerabilidades devem seguir [SECURITY.md](.github/SECURITY.md).

Código sob [GPL-3.0](LICENSE). Dependências e licenças estão descritas em [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
