# Extensão proposta ao Masterplan V2.0 · Pizza Global e Privacidade

30/11/2026 · Brotinho e Jumbo · **direção estratégica aprovada pelo proprietário em 30/11/2026 (D-14), só para planejamento**; as minutas ADR-045 e ADR-046 continuam propostas. Ver "Registro de aprovação" no fim. Base de produto 299c6682, checkpoint de integração 47eaffb. O cronograma usa os nomes das ondas do STATUS de trabalho. Conferir a correspondência com o Masterplan original no portão da Onda 00.

## Auditoria e diferença para a proposta

| Área | Evidência na base .NET | Mudança a decidir |
|---|---|---|
| Minimização e operação offline | SPECS PRIV-01–03 e PRIV-16, ADR-032 sobre dumps. LogFormat usa eventos enumerados e duração. PRIV-02 veda telemetria. A consulta de atualização tem política própria, POL-05. | Manter conversão, instalação de pacotes locais e consulta de políticas funcionais sem conexão. Preservar a vedação vigente à telemetria nas duas edições. |
| Retenção | PRIV-10–17 especificam logs e mapa. LogFormat fixa 30 dias e Log.Write tenta a purga na primeira escrita do dia. Um erro de E/S pode impedir a limpeza. O código de log observado não demonstra o mapa DPAPI descrito na SPECS. | Estender PRIV-14 por categoria e finalidade. Registrar resultado da exclusão e nova tentativa. Não criar mapa de nomes só para cumprir o novo planejamento. |
| Exclusão, auditoria, exportação | PRIV-20–24 já especificam diagnóstico local, opção de nomes e limpeza. Eventos do residente cobrem conversões. Não foi identificada uma trilha completa de mudança de política, exclusão, falha e preservação legal. | Relatório de privacidade separado pelo conteúdo e pela finalidade, com exportação manual. Reusar componentes do diagnóstico efetivamente entregues. |
| Originais e metadados | SEC-05, ADR-009, PRIV-30/31, testes OutputNamingTests e PdfPrivacyTests. ADR-040 documenta a exceção da recomposição JPEG XL sem perda. | Política de retenção cobre dados geridos pelo Pizza. Originais e saídas entregues ao usuário ficam fora da purga. Validar por formato a remoção dos metadados pessoais e a preservação dos técnicos. |
| Administração | SPECS já descreve políticas POL e controles de atualização SEC-53–56. | Ausentes na base examinada um avaliador independente da UI, perfis jurídicos assinados e fluxo de preservação legal. Reaproveitar o contrato de confiança onde aplicável. |
| Internacionalização | NFR-07 prevê pt-BR no v1 e recursos traduzíveis. ConversionMessages.For já recebe códigos estáveis, mas contém literais em português. Pizza.App.csproj habilita InvariantGlobalization. | Externalização incompleta. Não foi localizada entrega de pacotes assinados de idiomas, pt-PT, RTL nem cobertura integral de instalador, CLI e manuais. Validar globalização do executável publicado antes de escolher o mecanismo. |

Arquivos de referência: docs/1-produto/SPECS.md, docs/1-produto/PIZZA-PROJETO.md, docs/2-decisoes/, src/Pizza.App/Log.cs, src/Pizza.Core/Diagnostics/LogFormat.cs, src/Pizza.Core/Ipc/ConversionMessages.cs, src/Pizza.App/Pizza.App.csproj e tests/Pizza.Core.Tests/Diagnostics/LogFormatTests.cs. Existência de teste ou de requisito não atesta aprovação de um pacote de distribuição.

## Duas minutas de ADR

**ADR-045 proposto · Decisão local de política de dados.** Um núcleo determinístico recebe categoria, finalidade, política administrativa autorizada, perfil aplicável, relógio e ordem de preservação. Retorna ação, motivo, versão e prazo. UI, CLI e rotina de limpeza consultam o mesmo núcleo. O executor local aplica decisões apenas a registros geridos pelo Pizza. Separar a decisão da execução permite testar conflitos sem tocar no sistema de arquivos.

Logs técnicos mantêm o limite vigente até alteração aprovada de PRIV-14. O novo contrato admite, por exemplo, 7 ou 90 dias para a mesma categoria quando a finalidade e a política autorizarem. Temporários expiram ao terminar o trabalho, com recuperação após falha. Preferências têm ciclo próprio. Auditoria tem prazo e permissão próprios. Uma redução de prazo exige prévia do impacto. Aumento de prazo não recupera dados já eliminados.

Um perfil declarativo contém jurisdição, finalidade, categorias, limites, versão de esquema, vigência, emissor e assinatura. Validar assinatura, compatibilidade, vigência e proteção contra regressão antes de ativação atômica offline. Prever rotação e revogação distribuídas offline. Em conflito entre normas ou perfil vencido, indicar revisão e suspender a operação dependente daquela decisão; conversões sem essa dependência continuam. Permissões administrativas limitam quem pode alterar políticas. Registrar versão anterior/nova, papel autorizado, data, contagem e resultado, sem conteúdo, senha ou caminho. Exportação local redigida por padrão, com prévia e identificação da política usada.

Preservação legal requer autoridade identificada, justificativa com acesso restrito, escopo mínimo, revisão agendada e liberação autorizada. A ordem válida suspende apenas a eliminação no escopo. Pedido de exclusão concorrente deve apontar a parcela bloqueada. Após liberação, recalcular a elegibilidade. Auditoria e relatórios com controle de acesso e minimização também são dados sujeitos a retenção.

**Validação especializada.** Antes de oferecer um perfil por jurisdição, jurídico ou encarregado qualificado e cliente controlador devem validar aplicabilidade territorial e setorial, papéis, base e finalidade, prazos e exceções, direitos do titular, autoridade e revisão da preservação, conteúdo de relatórios e avisos traduzidos. Registrar parecer, versão, responsável e data de revisão. Selecionar Brasil ou Portugal configura regras técnicas e não certifica conformidade. Referências para revisão: [LGPD](https://www.planalto.gov.br/ccivil_03/_ato2015-2018/2018/lei/l13709.htm) e [RGPD](https://eur-lex.europa.eu/eli/reg/2016/679/oj).

**ADR-046 proposto · Localização modular independente do motor.** Um aplicativo por edição com catálogo mínimo embutido e pacotes declarativos assinados, instaláveis sem rede. Detectar idioma do sistema no primeiro uso; a preferência explícita persiste após reinício. Resolver variante exata, idioma-base quando disponível e, por último, catálogo embutido. Exibir idioma efetivo. Separar idioma da interface, perfil jurídico e opções técnicas de leitura/escrita do motor. Preservar códigos IPC, chaves, extensões e formatos de máquina. Pacotes têm identificação de idioma, versão compatível, hash e assinatura; uma falha conserva o catálogo válido anterior.

Meta proposta de **15 idiomas distintos**, com português contado uma vez e dois catálogos obrigatórios (pt-BR e pt-PT). Para estimativa: português, inglês, espanhol, francês, alemão, italiano, neerlandês, polonês, turco, árabe, hebraico, hindi, japonês, coreano e chinês. Mantenedor define demanda, variantes adicionais e revisores antes de encomendar traduções. Adotar chaves semânticas, argumentos nomeados, regras de plural, Unicode, direção de texto e fontes com cobertura e licença verificadas. Datas, números e unidades de apresentação respeitam a região. Nenhuma tradução automática de conteúdo do usuário integra esta proposta.

Numeração provisória na cascata docs/2-decisoes: 042 e 043 já aparecem em trabalhos concorrentes e 044 consta como proposta no handoff. 045/046 não foram encontrados no inventário consultado. Revalidar os números no índice no momento da aprovação.

## Inserção nas ondas existentes

| Onda | Entrega e dependência | Evidência de aceite |
|---|---|---|
| 00 · planejamento | Aprovar escopo, taxonomia, relação com PRIV-14 e NFR-07, donos e revisão jurídica. | Decisão registrada pelo mantenedor e rastreável às duas minutas. |
| 01 · viabilidade | Após autorização da onda, usar amostras sintéticas para avaliar política offline, variante portuguesa, árabe e fonte CJK em builds publicados. | Relatório com tamanho, tempo de abertura, comportamento de fallback e limitações. |
| 02–03 · fundação e núcleo | Contratos de política, auditoria e catálogos, chaves estáveis, CLI, armazenamento e verificação offline. Depende das minutas aprovadas. | Mesma decisão na CLI e na UI para as mesmas entradas; testes com relógio controlado, falha de permissão, reinício e mudança concorrente. |
| 04–05 · conversores e desktop | Aplicar limites por categoria e separar locale de apresentação do formato dos arquivos. | Mesmo original preservado e mesmo conteúdo técnico com pt-BR, pt-PT e RTL. Usar igualdade semântica onde o contêiner inclui campos variáveis. |
| 06–07 · interface e acessibilidade | Preferências manuais, prévia do relatório, navegação RTL, fontes, textos extensos e leitura por tecnologia assistiva. | Pseudolocalização, plural por idioma, acentos combinados, nomes mistos RTL/LTR, foco e leitura sem cortes em escalas suportadas. |
| 08 · Brotinho modular | Pacotes locais de língua e política, instalador, manuais, CLI e distribuição por catálogo aprovado. | Instalação offline, rejeição de pacote alterado/incompatível e recuperação após atualização interrompida. Cobertura completa de chaves e placeholders por superfície, revisão humana por variante. |
| 09–11 · módulos Jumbo | Cada módulo declara as novas categorias, chaves e superfícies que acrescenta. | Mesmos testes de privacidade e língua por módulo; revisão técnica de terminologia especializada. |
| 12–13 · outras plataformas e distribuição | Validar fontes, armazenamento, permissões e distribuição de chaves por plataforma. | Matriz por plataforma e edição; metadados de assinatura, versões e evidências incluídos na entrega. |

## Piloto .NET e testes decisivos

1. Para piloto restrito a pt-BR, documentar idioma efetivo, prazo de log, exportações realmente disponíveis e limites de limpeza. No candidato publicado, usar dados sintéticos para verificar original antes/depois por hash, ausência de tráfego da conversão, conteúdo de log e purga nos limites de 30 dias. Registrar exceções de metadados por formato. Falha de privacidade bloqueia o fluxo afetado.
2. Para aderir à parte de recursos de NFR-07, começar pelas mensagens de erro já centralizadas. Preservar os códigos e a descrição pt-BR. Medir recursos e Unicode no binário publicado; decidir qualquer alteração em InvariantGlobalization separadamente com evidência de tamanho, inicialização e conversão. Até cobrir as demais superfícies, registrar a lacuna ou obter diferimento explícito. Se o piloto prometer pt-PT, exigir revisão nativa e cobertura da jornada completa em pt-PT.
3. Antes de liberar o motor de políticas, testar limites de 7, 30 e 90 dias, instante exato da expiração, alteração autorizada e negada, purga interrompida e repetida, preservação parcial concorrente, liberação, auditoria de falha e relatório sem nomes. Separar temporalidade de logs e temporários. Verificar que nem perfil nem ordem de preservação ampliam acesso a arquivos do usuário.
4. Antes de anunciar cada idioma, testar interface, mensagens, instalador, documentação e CLI, inclusive falta de pacote e alteração manual offline. Cruzar idioma português de Portugal com perfil brasileiro e configuração numérica invariável do motor, depois inverter as preferências. A política efetiva e o conteúdo convertido devem permanecer independentes da língua.
5. A revisão foi documental e estática. Esses ensaios são critérios futuros. O piloto atual não depende da implementação integral de 15 idiomas ou de preservação legal, salvo se o mantenedor incluir essas promessas no público e no escopo do piloto.

## Checkpoint e ordem de trabalho

Codex conserva a rastreabilidade neste handoff e continua com DocumentTests. Claude, após sua validação NativeAOT, pode anexar evidência do impacto da globalização no executável publicado. Antigravity pode referenciar o handoff em seu estudo do Hub e, em seguida, revisar a jornada pt-PT/RTL. Gemini pode revisar em leitura as matrizes de retenção e cobertura linguística. O parecer jurídico cabe ao especialista designado pelo mantenedor. Registrar cada devolução no mecanismo existente com SHA, edição, resultado e pendência. Próxima ação do mantenedor: decidir as duas minutas, público do piloto e revisores. A incorporação ao índice de ADRs, às SPECS e ao Masterplan sucede a aprovação.

## Registro de aprovação (D-14) e formalização no planejamento

30/11/2026 · proprietário do projeto · **APPROVED — STRATEGIC PLANNING ONLY**. O texto da decisão e os limites estão em D-14, no `W00-REGISTRO-LACUNAS-DECISOES.md` (ramo `projeto/dossie-v2`, PR #126). Esta seção é o **único** lugar do planejamento que detalha D-14: identificadores, ondas, dependências e critérios. Não abrir outro documento para o mesmo fim.

**Legenda.** **APROVADO** = requisito estratégico de D-14 (direção decidida). **PROPOSTO** = forma técnica de cumprir, ainda sujeita a ADR e aprovação. **ABERTO** = decisão técnica que ninguém tomou ainda (lista no fim).

### Requisitos estratégicos aprovados

| ID | Requisito APROVADO | Forma PROPOSTA (onde se formaliza) | Ondas (tabela acima) | Depende de | Critério de aceitação do planejamento |
|---|---|---|---|---|---|
| D-14.01 | Camada Pizza Global comum a Brotinho e Jumbo | ADR-046 | 00 (decisão) → 02–03 (contrato) → 08 e 09–11 (por edição) | ADR-046 aprovado | Uma só definição de catálogo e de chaves, usada pelas duas edições; nenhuma edição com texto fora do catálogo |
| D-14.02 | No mínimo 15 idiomas planejados; pt-BR e pt-PT obrigatórios | ADR-046; NFR-07 da SPECS estendido | 01 (viabilidade pt-PT, árabe e CJK) → 06–07 → 08 | D-14.01; ordem dos idiomas e revisores (ABERTO A-05); J-07 | Lista dos 15 idiomas, ordem de entrega e revisor por variante registrados; pt-BR e pt-PT com jornada completa revisada por nativo antes de anunciar |
| D-14.03 | Pacotes de idioma declarativos, assinados e usáveis offline | ADR-046 (pacote só de dados) + ADR-048 (assinatura) | 02–03 → 08 | Infraestrutura de assinatura (ABERTO A-03); hoje não há Ed25519 em `src/` | Pacote alterado, incompatível ou de versão antiga é recusado e o anterior continua válido; nenhum pacote carrega código, link ou marcação |
| D-14.04 | Idioma da interface, formato regional, jurisdição e parâmetros técnicos de conversão independentes | ADR-046 (quatro eixos; locale do motor fixo) | 02–03 → 04–05 | D-14.01 | Mesma entrada gera a mesma saída com pt-BR, pt-PT e árabe; trocar a jurisdição não altera idioma nem formato, e vice-versa |
| D-14.05 | Camada Privacy & Compliance comum às duas edições | ADR-045 (núcleo de decisão) + ADR-047 (zonas, inventário, exclusão por handle); inventário estende a SPECS §3 | 00 → 02–03 → 04–05 | ADRs 045 e 047 aprovados | Mesmo núcleo e mesma decisão nas duas edições e na CLI, para os mesmos vetores de teste |
| D-14.06 | Histórico de conversões, telemetria e envio automático de relatórios de falha desligados por padrão | PRIV-02 e PRIV-05 já vigentes (mais restritivos: nenhum dump nem relatório, nem por opção); histórico como categoria desligada no ADR-045 + requisito `PRIV-` novo | 02–03 | Novo `PRIV-` para o histórico (ABERTO A-02) | Instalação nova: sem histórico, sem telemetria, sem dump; captura de tráfego mostra só a consulta de atualização |
| D-14.07 | Retenção personalizada nas duas edições | ADR-045 (teto e piso por categoria; piso > teto recusado) | 02–03 → 06–07 | Limites numéricos (ABERTO A-01); mudança do prazo de PRIV-14 exige ADR | Usuário altera o prazo dentro dos limites nas duas edições; valor fora dos limites é recusado; reduzir mostra prévia; aumentar não recupera dado apagado |
| D-14.08 | Suspensão local da limpeza no Brotinho | ADR-045: suspensão do próprio usuário sobre os próprios dados, distinta da preservação legal do Jumbo | 02–03 → 06–07 → 08 | Regras de escopo (ABERTO A-04) | Temporários continuam sendo apagados ao fim do trabalho; indicador visível enquanto ativa; "Limpar dados" encerra a suspensão; log sem nome de arquivo |
| D-14.09 | Governança corporativa avançada reservada ao Jumbo | ADR-048 (políticas assinadas pela chave do cliente) + ADR-049 (preservação legal, adiado) | 09–11 | ADR-048; parecer J-01 a J-10; demanda de cliente | Política assinada pela chave do fabricante é recusada; recurso ausente no Brotinho |
| D-14.10 | Contratos independentes da decisão de migração para Rust | ADR-045/046: esquema + vetores de teste neutros de linguagem | 00 → 02–03 | Nenhuma (coerente com D-01) | Os contratos não citam .NET nem Rust; os vetores rodam sem depender da linguagem |
| D-14.11 | Testes de segurança e de preservação dos originais como gates obrigatórios de lançamento | SPECS §11 (release), §12 (testes) e §15 (rastreabilidade); critérios 1–7 e 14 da revisão `W00-CLAUDE-REVISAO-PRIVACIDADE-COMPLIANCE.md` §5 | Vale **já para o piloto .NET** e para toda release seguinte | Lista de `TST-` obrigatórios (ABERTO A-08) | Release só sai com os `TST-` da lista verdes no artefato publicado pelo CI; hash dos originais igual antes e depois |

### Prioridade preservada

D-14 **não muda a fila do produto atual**. Antes de qualquer item acima vêm: integração do #127 (NativeAOT) com #112/#122, correção do DOCX, R-07 (DocumentTests), SBOM da próxima prévia e VC++ do Jumbo (`W00-CODEX-INTEGRACAO.md`). D-14.11 é o único item que já se aplica ao piloto, e só como gate, sem funcionalidade nova.

### Decisões técnicas ainda ABERTAS (exigem aprovação)

| ID | Decisão | Opções ou proposta | Quem decide |
|---|---|---|---|
| A-01 | Limites de retenção por categoria e se o teto do log técnico muda (hoje 30 dias, PRIV-14) | Proposta: manter 30 dias; personalização de 0 ao teto | Mantenedor, por ADR-045 |
| A-02 | Requisito `PRIV-` do histórico de conversões (existir, o que guarda, onde) | Proposta: categoria ausente até ser ligada; sem nomes no log | Mantenedor |
| A-03 | Algoritmo de assinatura, custódia das chaves e hierarquia | D-14 veda escolha definitiva agora; ADR-048 apresenta opções | Mantenedor, por ADR-048 |
| A-04 | Regras da suspensão local do Brotinho | Proposta na §11 da revisão | Mantenedor |
| A-05 | Lista e ordem dos 15 idiomas, revisores nativos | Proposta: pt-BR completo → pt-PT → en → demais por demanda | Mantenedor |
| A-06 | `InvariantGlobalization` e origem dos dados regionais (CLDR no pacote ou runtime) | Medir no executável AOT publicado, depois do #127 | Mantenedor, com medida |
| A-07 | Catálogo persistente: SQLite ou diário em arquivo | Medir necessidade; dependência nova exige SBOM | Mantenedor |
| A-08 | Lista de `TST-` obrigatórios por release (D-14.11) | Proposta: TST-09, TST-20, TST-28 e os critérios 1–7 e 14 da revisão | Mantenedor |
| A-09 | Números definitivos dos ADRs 045–049 | Conferir o índice no momento da aprovação (042–044 ocupados ou reservados) | Mantenedor |
| A-10 | Se o piloto .NET (D-02) promete algum item de D-14 ao público | Proposta: não, exceto D-14.11 como gate | Mantenedor |
| A-11 | Assinatura sobre os bytes exatos do arquivo (destacada) ou sobre JSON canonicalizado (JCS) | Proposta: bytes exatos; JCS só com motivo medido (revisão §12.1) | Mantenedor, por ADR-048 |
| A-12 | Modelo de tempo confiável para assinaturas | Proposta: `trustedTime` avança só com o `issuedAt` de artefatos assinados aceitos; o relógio local só gera aviso (revisão §12.1, CLK-01) | Mantenedor, por ADR-048 |
| A-13 | Catálogos de idioma só com nomes planos, sem subpastas | Proposta: `^[a-z0-9-]{1,64}\.json$`, aberto por handle (revisão §12.1, PATH-01) | Mantenedor, por ADR-046 |
| A-14 | Versão do CLDR fixada no contrato de plural | Proposta: fixar a versão e só trocá-la por ADR | Mantenedor, por ADR-046 |
| A-15 | Quais vetores do DeepSeek viram gate de release | Proposta: só os das funcionalidades presentes na release (D-14.11, A-08) | Mantenedor |
| A-16 | Verificação jurídica das citações legais do Gemini V3 | Cada citação com fonte oficial e data de acesso antes de uso público | Jurídico designado (J-09, J-11) |
| A-17 | Adotar o Pizza Security Shield (revisão §13) | Proposta: só como emendas aos lugares existentes (SPECS §4.3 e §12, `AGENTS.md`, `CONTRIBUTING.md`), sem documento novo | Mantenedor |
| A-18 | Invariantes I-9 a I-12 (dado não é instrução; pacote só declarativo; agente sem segredo; falha fecha o componente) | Proposta: entrar no `CLAUDE.md` §5 como itens 9–12, sem mudar os 8 atuais | Mantenedor |
| A-19 | Níveis de revisão R0–R3 e a lista de caminhos que define cada nível | Proposta: CODEOWNERS ou lista equivalente; o autor não rebaixa o nível | Mantenedor |
| A-20 | Papel do Hermes Agent | **Revista por PSS-10 (01/12):** adiado; nenhum papel até validação em VM isolada; mesmo depois, nunca revisor, aprovador, integrador ou dono de chave (revisão §13.7, §14.9) | Mantenedor |
| A-21 | Merge na `main` por agentes | **Revista por PSS-11 (01/12):** nenhum agente tem autorização autônoma de merge nem pode contornar gate; um agente só executa o merge de um PR específico por ordem do mantenedor, com todos os gates verdes, sem `--admin` nem bypass. Exige ajuste do `AGENTS.md` (revisão §14.9) | Mantenedor |
| A-22 | Itens que dependem de medida (job object e handles herdáveis no Jumbo, TST-05 e TST-06 no artefato AOT, custo de cada controle) | Proposta: medir no candidato do P0 antes de virar requisito | Mantenedor, com medida do Codex |
| A-23 | Identidade separada para agentes (GitHub App ou conta de bot com permissão mínima) | Proposta: pré-requisito de PSS-05 e PSS-11; hoje os agentes usam a conta admin do mantenedor (revisão §14.3, M-20) | Mantenedor |
| A-24 | Proteção da `main`: aprovação obrigatória e CODEOWNERS nos caminhos R2/R3 | Proposta: `required_approving_review_count ≥ 1` depois de A-23 (hoje 0) | Mantenedor |
| A-25 | Ambiente isolado para código e corpus não confiáveis | Proposta: CI, Windows Sandbox ou VM; worktree não é sandbox (M-04) | Mantenedor |
| A-26 | LibreOffice e o limite de 1 processo do SEC-21 | Medir no Jumbo (`soffice` cria `soffice.bin`) e decidir o limite do processo do Docs | Mantenedor, com medida do Codex |
| A-27 | Chaves de assinatura por finalidade (aplicativo, idioma, pacote opcional, política do cliente) | Proposta: finalidade dentro do conteúdo assinado e anti-rollback por finalidade (M-10, ADR-048) | Mantenedor, por ADR-048 |
| A-28 | Backup e teste de restauração | Proposta: `git bundle` diário dos ramos só locais, `.coordenacao/` versionada, cópia offline das chaves, restauração testada a cada 30 dias (M-16) | Mantenedor |
| A-29 | Política formal de exceções | Proposta: emenda à SPECS §13; só o mantenedor concede, com validade de 7 dias (crítica) ou 30 dias (alta) (M-19) | Mantenedor |

### Insumos e correções da coordenação

- **Gemini Pro Desktop:** revisado o texto **V2.0** (seções A–L), na §10 da revisão. O **V3** foi revisado só nas diferenças, na §12 da revisão (G-19 fechada em 01/12/2026). Itens rejeitados na revisão continuam rejeitados até nova decisão: categoria `crash_reports`, pisos automáticos por perfil de país, padrões com histórico ou auditoria ligados, Rota A em Rust e isenção do fabricante.
- **DeepSeek:** vetores e códigos de erro revisados na §12.1 da revisão (G-19 fechada em 01/12/2026). Requisitos de i18n considerados: os do ADR-046 proposto, com A-11 a A-15.
- **CANAL.md, Antigravity, 30/11:** a mensagem diz "Onda 00 consolidada" e "Ondas 01+ em andamento". **Incorreto:** a Onda 00 depende de aceite humano registrado, e D-01 autoriza a Onda 01 só como estudo, cujo início ainda depende de autorização própria.

Nenhum item autoriza implementação, migração, escolha definitiva de biblioteca ou algoritmo, merge, mudança de onda ou declaração de conformidade jurídica.
