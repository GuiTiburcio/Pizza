# Mudanças no Dossiê e desejos de implementação

Registro das mudanças visuais e de mecânica feitas no artefato do Dossiê a partir dos comentários do mantenedor. Cada item diz o que mudou na prancha e o que falta para virar código.

**Regra:** nada aqui é requisito. Valem as [SPECS](../../1-produto/SPECS.md) e os [ADRs](../../2-decisoes/). Cada desejo de implementação precisa de requisito na SPECS (e de ADR quando mexe em segurança) **antes** do código, como pede o `CLAUDE.md`.

Artefato: [Pizza — Dossiê do Projeto](https://claude.ai/artifact/LMrbTPnaY6EbVK1UPjcVDs) (exige login no Claude).

---

## 30/11/2026 · versões v105 a v112

### Direção geral

- Animação, transição e gestos funcionais em todas as pranchas, com carga cognitiva baixa (lei de Jakob): inovar só onde ajuda.
- Nada colorido: vidro e azul (`#2f6bff`) em todas as pranchas, um sistema visual só.
- Todas as pranchas respeitam `prefers-reduced-motion` (só opacidade), como a opção Animações do [ADR-015](../../2-decisoes/015-opcao-de-animacoes.md) e o NFR-06.

### Ícone-mestre

- **Na prancha:** um símbolo único, a pizza de vidro a 45° com uma fatia azul levantada e fios de queijo de vidro. Referência: fotos de pizza de lado com uma fatia levantada. Usado na 4D-1, BRD-1, WF-6, Ref-Imagem, DOC-1 e WF-5.
- **Arquivos:** [propostas/icone-mestre/](../propostas/icone-mestre/).
- **Para virar código:** decidir a marca (BRD-1) e testar a legibilidade em 16 px e 32 px. Troca o `.ico` do app; sem efeito em segurança.

### BRD-1 · Marca (v2)

- **Logotipo:** "PIZZ" em Fredoka e o A desenhado como fatia de vidro, ligado por um fio de queijo.
- **Nominativa:** Fraunces 900 itálico, letras animadas e um traço azul.
- **Isologo:** "P I Z Z A" gravado na borda da pizza, com a fatia levantada atrás.
- **Símbolo:** monta fatia por fatia, sem girar.
- **Emblema:** com cores e tradicional (1 cor), lado a lado.
- **Emblema (v114):** a pizza fica centralizada no selo, com uma fatia sendo puxada do buraco e fios de queijo esticando. A versão de uma cor usa só papel e tinta, sem contorno vazado. O texto do anel foi afastado das linhas pontilhadas.
- **BRD-1 v3 (v115):** o símbolo virou uma pizza "ícone cartoon", seguindo as referências de pizza de lado com uma fatia levantada:
  - borda gorda, queijo ondulado, calabresa, azeitona e orégano;
  - corte mostrando as camadas (massa, molho e queijo);
  - a fatia sendo puxada para fora, com fios de queijo esticando até o miolo e queijo pingando.
  - Ele aparece em vidro azul no Logo, Marca, Isologo, Imagótipo e Símbolo; no emblema, em cores de pizza e em uma cor.
- **Logotipo refeito:** "pizza" em minúsculas, em letra redonda e gorda (Fredoka 700), com uma cobertura de queijo de vidro azul derretendo por cima das letras. O pingo do i fica azul.
- **Nominativa refeita:** "Pizza" em Fredoka, a mesma letra do logotipo sem o desenho, com a linha "CONVERSOR OFFLINE" em Space Grotesk.
- Aprovado o símbolo v3, ele substitui o ícone-mestre nas outras pranchas e em `propostas/icone-mestre/`.
- **Pendente:** escolher o tipo de marca. Sugestão: Imagótipo (símbolo + logotipo).

### 4D-1 · Pino da fatia

- **Na prancha:** o pino é o ícone-mestre com borda esmaecida (máscara radial), sem anel, e sobe ao aparecer.
- **Para virar código:** desenhar o vidro em GDI+ ([ADR-023](../../2-decisoes/023-vidro-gdiplus-desfoque-proprio.md)); conferir se o desfoque próprio aguenta a transparência do pino.

### Ref-Imagem · Caixa

- **Na prancha:** caixa de pizza que abre por toque ou clique, com a pizza de vidro dentro e um véu opaco escuro para não "escrachar" o design na transição. A paleta da caixa mostra só os tipos de marca (Logo, Logotipo, Marca, Isologo, Imagótipo, Símbolo, Nominativa, Emblema).
- **Para virar código:** nada; é referência visual.

### WF-3 · Painel de opções

- **Na prancha:** um esqueleto com brilho vira o conteúdo; selos numerados e notas acendem em sincronia; o código aparece digitado.
- **Para virar código:** o esqueleto só faz sentido se o painel demorar a carregar; hoje não há requisito. Transições seguem o ADR-015.

### WF-4 · Notificações

- **Na prancha:** colunas em cascata; avisos entram pela direita (erro treme, sucesso brilha); a barra de progresso enche.
- **Para virar código:** o tremor de erro precisa de requisito na SPECS e respeita "Reduzir animações".

### WF-5 · Bandeja

- **Na prancha:** cursor, anel do clique direito, menu que nasce do ícone, hover sincronizado com o cursor, estados da bandeja animados.
- **Ideia nova, "Pizza fixa na área de trabalho":** um ícone do Pizza fixo na área de trabalho que aceita arquivos soltos e oferece PNG, WEBP, PDF etc., como o atalho do Ultimate Converter (Microsoft Store).
  - **Toca:** SEC-05 e SEC-31 (o drop nunca devolve `DROPEFFECT_MOVE`; origem só leitura), SEC-01 (sem hook de teclado) e o FR-50/51 (menu do ícone).
  - **Para virar código:** requisito novo na SPECS e ADR, decidindo se é atalho com `IDropTarget` próprio ou janela fixa do Pizza.

### WF-6 · Configuração (v3)

- **Na prancha:** paleta do projeto (vidro azul em vez de bege), engrenagem Lucide, ícone de fatia 3D em linha, mais espaço. O Sobre mostra o ícone-mestre parado; o ícone pequeno vai na barra de título.
- **Para virar código:** Fase 8 (tela de Configuração, Sobre, temas do vidro), já prevista na SPECS §2.1.

### DOC-1 · Pacotes

- **Na prancha:** ícones próprios: Brotinho é uma pizza pequena de 4 fatias com traço verde; Jumbo é uma pizza com uma fatia roxa levantada. Colunas entram com wipe e os cartões alternam o destaque.
- **Para virar código:** os ícones dos instaladores dependem da decisão da marca. Pacotes conforme o ADR-039.

### ENG-3 · Módulos

- **Na prancha:** árvore impressa passo a passo, código digitado, dependências deslizando, respostas virando linha a linha, mensagens indo como pacotes, tudo mais lento.
- **Para virar código:** nada; documentação.

### AU-1 e AU-2 · Áudio

- **AU-1:** os 6 cartões laterais entram em cascata depois do painel.
- **AU-2:** os chips de qualidade ativos voltam a ter fundo (`rgba(47,106,255,.30)`, borda `#2f6bff`), com animação de escolha.
- **Para virar código:** nada além do que a SPECS já pede para o painel.

### Fluxo e Ref-PDF

- **Fluxo-2 a Fluxo-6 saíram do canvas;** o Fluxo-1 é o único. A Ref-PDF também saiu.
- **Para o repositório:** as exportações `fluxo-2.png` a `fluxo-6.png` e `ref-pdf.png` desta pasta ficam obsoletas. Mantidas até a próxima exportação completa das pranchas.
