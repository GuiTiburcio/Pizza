# Dossiê do projeto

**[Abrir o artefato original no Claude Design](https://claude.ai/artifact/LMrbTPnaY6EbVK1UPjcVDs#page-dcb81aee8d83)** (exige login no Claude). As imagens abaixo são exportações antigas das pranchas, para quem não usa o Claude. O texto consolidado do planejamento está em [PIZZA-PROJETO.md](../../1-produto/PIZZA-PROJETO.md).

## O Dossiê hoje (04/12/2026)

O artefato tem 42 pranchas, unidas por assunto e conferidas com a `main` (`d30d899`). **As imagens desta página são de 10 e 11/11/2026** e ainda não foram exportadas de novo: use-as como histórico e o artefato como referência atual.

| Seção | Pranchas |
| --- | --- |
| 0 · Capa | Main |
| 1 · Produto, escopo e sistema visual | MKT-1, MKT-2, ESC-1, PKG-1, DES-1, Ref-Imagem, MOT-1, BRD-1 |
| 2 · Arquitetura, segurança e LGPD | ARQ-1, SEG-1, LGPD-1 |
| 3 · TI, engenharia e decisões | TI-1, ENG-0, DEC-1, ENG-1 a ENG-4 |
| 4 · Fluxos, um após o outro | 4.1 Fluxo-1, 4.2 Fluxo-Menu, 4.3 Fluxo-Painel, 4.4 Fluxo-Avisos, 4.5 Fluxo-Imagem (proposta), 4.6 Fluxo-PDF, 4.7 Fluxo-Audio, 4.8 WF-6 Configurações (proposta), 4.9 DOC-1 |
| 5 · Aparência e tema (proposta) | 5B-2, NEO-1 |
| 6 · Medidas para o código | WF-1, WF-2 |
| 7 · Conceitos novos e catálogo (proposta) | 7.1 SHD-1, 7.2 CRY-1, 7.3 PQ-1, 7.4 SEN-1, 7.5 RE-1, 7.6 AGI-1, 7.7 CMP-1, 7.8 BRJ-1, 7.9 EVO-1, 7.10 CAT-1 |

Códigos antigos, citados em ADRs e documentos:

| Código antigo | Onde está hoje |
| --- | --- |
| 4B-1, 4B-2, 4B-4, MOV-1, Ref-Barra-Abas, Ref-Texto-Fatias | Fluxo-Menu |
| 4B-3, 4B-5, 4D-1, WF-3 | Fluxo-Painel |
| 4C-1 a 4C-3, 4D-2, WF-4, WF-5 | Fluxo-Avisos |
| 5B-1, 5B-3, 6A-2, APR-1 | 5B-2 |
| 6A-1, 6A-3, 6B-1 | Fluxo-PDF |
| AU-1 a AU-5 | Fluxo-Audio |
| CAT-1 a CAT-10 | CAT-1 |

## Histórico: as pranchas do planejamento

Pranchas do planejamento do Pizza, feitas antes do código, em 08/11/2026 e 09/11/2026. Elas mostram:

- público e posicionamento;
- sistema visual;
- arquitetura;
- segurança e LGPD;
- implantação;
- wireframes.

> **Padrão desde 11/11/2026:** pranchas de documentação em tema claro, 1600 × 1000, fundo único; telas do Pizza em claro e escuro lado a lado.
>
> **Revisão de 10/11/2026:** as pranchas foram atualizadas para bater com a SPECS v1.2. Se alguma ainda divergir, valem as [SPECS](../../1-produto/SPECS.md) (em especial a §2.1, com as emendas) e os [ADRs](../../2-decisoes/).
>
> As principais mudanças desde o planejamento são estas:
>
> - **Gesto:** soltar fora de uma fatia deixa o menu aberto para escolher com um clique ([ADR-025](../../2-decisoes/025-escolha-por-clique-apos-o-gesto.md)).
> - **Vidro:** desenhado com GDI+ e um desfoque próprio ([ADR-023](../../2-decisoes/023-vidro-gdiplus-desfoque-proprio.md)).
> - **Notificações:** são janelas do próprio Pizza ([ADR-018](../../2-decisoes/018-notificacao-e-painel-proprios.md)).
> - **Simplificações do v1** ([ADR-019](../../2-decisoes/019-simplificacoes-do-v1.md)):
>   - um Worker por arquivo;
>   - documentos do Office só pelo LibreOffice isolado;
>   - nenhum download além da atualização.
> - **Canal com o Worker:** pipes sem nome ([ADR-021](../../2-decisoes/021-pipe-sem-nome.md)).
> - **Imagem para PDF:** um gerador próprio, sem dependência nova ([ADR-022](../../2-decisoes/022-imagem-pdf-gerador-proprio.md)).

## Visão geral

![Visão geral](00-visao-geral.png)

## Produto e marketing

### MKT-1 · Posicionamento

![Posicionamento](mkt-1-posicionamento.png)

### MKT-2 · Confiança

![Confiança](mkt-2-confianca.png)

## Design

### DES-1 · Sistema visual

![Sistema visual](des-1-sistema-visual.png)

### Referência · texto das fatias

Decidido em 10/11/2026: **B · Curva completa**, mostrada nos temas claro e escuro. A versão A, sem girar, foi descartada porque a descrição longa não cabia nas fatias laterais sem quebrar a linha.

![Texto das fatias](ref-texto-fatias.png)

### Referência · barra de abas para seis abas

Decidido em 11/11/2026: **B · ícone e nome, 44 px**, para a Fase 4d. A versão A (texto curto, 38 px) foi descartada porque deixa os alvos abaixo dos 44 px de acessibilidade (NFR-06).

![Barra de abas](ref-barra-abas.png)

## Arquitetura

### ARQ-1 · Fronteiras de confiança

![Fronteiras de confiança](arq-1-fronteiras.png)

## Segurança e LGPD

### SEG-1 · Revisão de segurança do projeto

![Revisão de segurança](seg-1-auditoria.png)

### LGPD-1 · Para onde vão os dados

![LGPD](lgpd-1-dados.png)

## TI

### TI-1 · Implantação

![Implantação](ti-1-implantacao.png)

## Engenharia

### ENG-0 · Roteiro em fases

![Roteiro](eng-0-roteiro.png)

### ENG-1 · Arquitetura em dois processos

![Arquitetura](eng-1-arquitetura.png)

### ENG-2 · Máquina de estados

![Estados](eng-2-estados.png)

### ENG-3 · Módulos e contratos

![Módulos](eng-3-modulos.png)

### ENG-4 · Sequência de uma conversão

![Sequência](eng-4-sequencia.png)

## Decisões recentes

### DEC-1 · O que mudou no caminho, e o que vem depois

![Decisões recentes e próximos passos](dec-1-decisoes.png)

## Telas de referência

Telas do design aprovado, nos temas claro e escuro. No Claude Design, a Ref-Imagem e a Ref-PDF são interativas: passar o mouse nas fatias e clicar num nível muda os dois temas juntos. Aqui, a imagem mostra o estado inicial.

### Design aprovado · aba Imagem

![Design aprovado da aba Imagem](ref-imagem.png)

### Design aprovado · aba PDF

![Design aprovado da aba PDF](ref-pdf.png)

### Fluxo do gesto, passo a passo

![Fluxo 1 · seleciona o arquivo](fluxo-1.png)

![Fluxo 2 · Ctrl e arrasta](fluxo-2.png)

![Fluxo 3 · passa o mouse no PNG](fluxo-3.png)

![Fluxo 4 · abrem as opções](fluxo-4.png)

![Fluxo 5 · escolhe e converte](fluxo-5.png)

![Fluxo 6 · pronto](fluxo-6.png)

## Fase 4b · aprovado e implementado

Aprovado pelo mantenedor em 11/11/2026, com a bolha de vidro B (franjas coloridas) também no painel de opções e entre as fatias. Detalhes no [ADR-027](../../2-decisoes/027-faixa-de-niveis-e-bolha-de-vidro.md).

### Faixa de níveis acima do disco

![Faixa de níveis](4b-1-faixa-niveis.png)

### Bolha de vidro (liquid glass), sem e com franjas

![Bolha de vidro](4b-2-bolha-vidro.png)

### Painel de opções em vidro

![Painel de opções em vidro](4b-3-painel-vidro.png)

### Menu implementado, nos dois temas

Captura do Pizza com a faixa de níveis e a bolha de vidro (PRs #46 e #47).

![Menu implementado](4b-4-menu-implementado.png)

### Painel implementado, nos dois temas

Captura do painel de opções em vidro, com a bolha nas opções (PR #49).

![Painel implementado](4b-5-painel-implementado.png)

## Fase 4c · aprovado e implementado

Aprovado pelo mantenedor em 11/11/2026. Avisos e Arquivos em vidro translúcido, sem cópia da tela ([ADR-028](../../2-decisoes/028-avisos-e-arquivos-em-vidro.md)), e progresso real com tempo e pausa ([ADR-029](../../2-decisoes/029-progresso-real-e-pausa.md)).

### Avisos em vidro

A janela Arquivos desta prancha foi substituída pela versão compacta, mais abaixo.

![Avisos em vidro](4c-1-avisos-vidro.png)

### Progresso com porcentagem e tempo

![Progresso](4c-2-progresso.png)

### Arquivos compacto, botões no foco

![Arquivos compacto](4c-3-arquivos-compacto.png)

## Wireframes

### WF-1 · Anatomia do menu radial

![Anatomia do menu](wf-1-anatomia.png)

### WF-2 · Fatia em hover

![Fatia](wf-2-fatia.png)

### WF-3 · Painel de opções

![Painel](wf-3-painel.png)

### WF-4 · Notificações

![Notificações](wf-4-notificacoes.png)

### WF-5 · Ícone da bandeja

![Bandeja](wf-5-bandeja.png)

### WF-6 · Configuração (v1.0)

![Configuração](wf-6-configuracoes.png)
