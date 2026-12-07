# ADR-043 — Worker e Docs em NativeAOT, sem pré-requisito do .NET

- **Estado:** **Aceita pelo mantenedor em 28/11/2026** ("Aprovo o ADR-043"), com o self-contained sem trimming como retorno previsto. Implementação ainda não feita: a decisão vale a partir do PR que mudar o build, e o aceite da implementação depende dos itens de "O que falta verificar antes de aceitar".
- **Data:** 28/11/2026
- **Origem:** revisão de encerramento da Onda 00, [registro W00](../handoffs/W00-REGISTRO-LACUNAS-DECISOES.md).
- **Relação:** completa o ADR-003 (NativeAOT no residente) e o ADR-011 (.NET 10). Não muda nenhum requisito `SEC-` ou `PRIV-`.

## Contexto

O residente `Pizza.exe` já é NativeAOT. O `Pizza.Worker.exe` e o `Pizza.Docs.exe` são publicados como framework-dependent. O pacote do candidato `1a86765` traz `Pizza.Worker.runtimeconfig.json`, que pede `Microsoft.NETCore.App 10.0.0`, e não traz `coreclr.dll` nem `hostfxr.dll`. Numa estação sem o .NET 10 Runtime, toda conversão falha.

A [INSTALACAO](../5-operacao/INSTALACAO.md) e o [USO](../5-operacao/USO.md) declaram o runtime como pré-requisito "só nesta prévia". A PIZZA-PROJETO §10.2 promete instalação "sem pré-requisitos". Para o piloto e o Estável, a promessa vale.

## Medição (28/11/2026, `4457c4c`, SDK 10.0.403, Windows 11 26300)

Publicação do `Pizza.Worker` em Release, numa pasta isolada, com as dependências nativas de sempre (libvips, PDFium, QPDF, libjxl, ALAC, VC++). Os tamanhos excluem `.pdb`.

| Variante | Arquivos | Extraído | ZIP Optimal (com `.pdb`) |
| --- | ---: | ---: | ---: |
| Framework-dependent (hoje) | 23 | 37,9 MiB | 16,7 MiB |
| Self-contained | 210 | 114,6 MiB | 51,8 MiB |
| NativeAOT | 17 | 45,0 MiB | 26,7 MiB |

O `Pizza.Worker.exe` em NativeAOT tem 7,8 MiB, e o `Pizza.Worker.pdb` tem 30,6 MiB, que não precisa ir no pacote. O `Pizza.Docs.exe` em NativeAOT tem 1,8 MiB. Os dois publicam com 0 erro e nenhum aviso IL de trim ou AOT, com `TreatWarningsAsErrors` ligado.

Prova funcional: troquei os binários de `src/Pizza.Worker/bin/Release/…` e `src/Pizza.Docs/bin/Release/…` pelos publicados em NativeAOT e rodei `Pizza.Integration.Tests` com `--no-build`.

| Suíte | Resultado |
| --- | --- |
| Integração fora do Docs, com o Worker AOT | 116 de 116 aprovados, incluindo SandboxTests, AudioConversionTests, BrotinhoConversionTests, CorruptedFilesTests e os casos do TST-20 sem dump (`crash` e `failfast`) |
| `DocumentTests` com o Docs AOT e o motor LibreOffice 26.2.7.3 | 9 de 9 aprovados |

Na primeira rodada, 8 `DocumentTests` falharam com "arquivo não encontrado", porque o build da integração não gera o `Pizza.Docs`. Depois de compilar o Docs, a rodada dirigida passou. A falha não tinha relação com o AOT.

## Critérios do mantenedor (28/11/2026)

O mantenedor definiu a regra de escolha: NativeAOT se (1) o Worker ou o Docs abrirem muitas vezes, de modo que a abertura pese, ou a banda for limitada; (2) nenhuma dependência usar reflexão dinâmica; e (3) houver teste de fumaça numa máquina sem .NET. Caso contrário, self-contained sem trimming, como opção de menor risco.

| Critério | Evidência | Situação |
| --- | --- | --- |
| 1. Abertura frequente | O Pizza abre um Worker por arquivo (ADR-019, SEC-29), então a abertura entra em toda conversão. Abertura sem argumentos, mediana de 30 execuções no host: AOT 87 ms, framework-dependent 105 ms, self-contained 130 ms. Por conversão, no Windows Sandbox: AOT de 62 a 214 ms, self-contained de 220 a 1.087 ms nos mesmos 10 casos | Atendido |
| 2. Sem reflexão dinâmica | A única dependência gerenciada externa é o NetVips 3.2.0. O IPC usa `Utf8JsonReader` e `Utf8JsonWriter` à mão, sem serializador. Os conversores de DOCX, XLSX e Markdown são código do projeto. A publicação AOT do Worker e do Docs não emite nenhum aviso IL de trim ou AOT | Atendido |
| 3. Máquina sem .NET | Windows Sandbox sem `C:\Program Files\dotnet` e sem rede. O Worker framework-dependent não abre (`0x80008083`). Com o AOT e com o self-contained, 11 de 11 conversões (PNG, WEBP, AVIF, JXL, PDF, MP3, FLAC, M4A, TXT, MD e Girar PDF) passaram pelo Worker em AppContainer, com a origem intacta | Atendido com **binários publicados localmente**. O pacote do CI ainda é framework-dependent; repetir com o artefato do CI depois que o workflow mudar |

Evidências em `3-validacao/d03-runtime-4457c4c-20261128/`.

## Decisão

Publicar o `Pizza.Worker` e o `Pizza.Docs` com `PublishAot=true` no CI, como o residente, e retirar o pré-requisito do .NET 10 Runtime da instalação.

**Retorno previsto:** se o artefato do CI em AOT falhar no teste de fumaça em máquina limpa, ou se surgir regressão de reflexão que não se corrija na mesma rodada, o projeto publica self-contained sem trimming. Essa variante também passou 11 de 11 no Windows Sandbox.

## Consequências

- **Pacote:** cerca de +7 MiB extraídos no Brotinho, contra +77 MiB do self-contained. Sem `coreclr.dll` e sem as cerca de 190 DLLs do runtime, o que diminui a lista de módulos carregados no Worker (SEC-26).
- **Lockfiles:** o restore com AOT acrescenta o ILCompiler aos `packages.lock.json` do Core, do Converters, do Worker e do Docs (45 linhas no Worker). Esses pacotes entram no SBOM.
- **CI e script local:** `ci.yml`, `previa.yml` e `tools/publicar-dev.ps1` passam a publicar com AOT. O tempo de build aumenta.
- **Documentação:** INSTALACAO e USO deixam de pedir o runtime só quando a mudança estiver integrada e conferida no pacote do CI.
- **Testes:** os testes de integração passam a usar o binário publicado em AOT, para que o CI prove o mesmo binário que vai no pacote.

## O que a implementação precisa provar antes de integrar

1. O pacote gerado pelo CI, e não a publicação local, roda numa estação sem o .NET 10 Runtime. O roteiro do Windows Sandbox está nas evidências e pode ser repetido com o artefato.
2. O fluxo no app com o Worker AOT: gesto, conversão de cada aba, cancelamento, pausa e Desfazer.
3. A memória do Worker comparada com o framework-dependent. A abertura já foi medida (critério 1).
4. A política MicrosoftSignedOnly do Worker de Áudio continua aplicada e continua permitindo só a exceção do `Pizza.Alac.dll` (ADR-041).
5. O CodeQL e a análise estática continuam cobrindo o mesmo código.

## Alternativas

| Alternativa | Por que não foi a proposta |
| --- | --- |
| Self-contained | Funciona sem mudança de código, mas acrescenta cerca de 77 MiB e 187 arquivos |
| Self-contained com trimming | Não medido. Exige a mesma compatibilidade de trim que o AOT, sem o ganho de abertura |
| Manter o pré-requisito e instalar o runtime pelo instalador | Dependência de terceiros instalada na máquina do usuário; contraria a PIZZA-PROJETO §10.2 e o perfil de instalação sem administrador (ADR-010) |
| Manter como está | Bloqueia o piloto em estação limpa |
