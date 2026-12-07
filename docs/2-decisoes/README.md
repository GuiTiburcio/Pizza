# ADRs do Pizza

Uma decisão por arquivo, numerada. Para mudar uma decisão, crie um ADR novo que substitui o antigo e marque o antigo como "Substituída por ADR-XXX". O resumo de todas fica no Anexo A de [`PIZZA-PROJETO.md`](../1-produto/PIZZA-PROJETO.md).

| ADR | Decisão | Situação |
| --- | --- | --- |
| 001 | [Gesto Ctrl + arrastar](001-gesto-ctrl-arrastar.md) | Aceita |
| 002 | [Dois processos (residente + Worker)](002-dois-processos.md) | Aceita |
| 003 | [NativeAOT + Win32/Direct2D no residente](003-nativeaot-win32-direct2d.md) | Aceita; o desenho com Direct2D foi substituído pelo ADR-023 |
| 004 | [NetVips para imagens](004-netvips-imagens.md) | Aceita |
| 005 | [Sem dependências AGPL](005-sem-agpl.md) | Aceita |
| 006 | [Qualidade escolhida depois de soltar, num painel](006-qualidade-no-painel.md) | Aceita |
| 007 | [Fatias de pizza separadas, com cantos arredondados](007-fatias-arredondadas.md) | Aceita |
| 008 | [Abas indicadas por barra no topo + 4 traços no miolo](008-indicador-de-abas.md) | Aceita |
| 009 | [Saída ao lado do original, sem sobrescrever](009-saida-ao-lado.md) | Aceita |
| 010 | [Instalação por usuário, sem admin](010-instalacao-por-usuario.md) | Aceita |
| 011 | [.NET 10 em vez de .NET 8](011-dotnet-10.md) | Aceita |
| 012 | [Ordem das fatias da aba Imagem](012-ordem-fatias-imagem.md) | Aceita; alterada pelo ADR-024 |
| 013 | [Repositório privado até o v1.0](013-repositorio-privado.md) | Substituída por ADR-014 |
| 014 | [Gratuito e GPL-3.0 (substitui o ADR-013)](014-gratuito-gpl.md) | Aceita |
| 015 | [Opção de animações, com Sempre como padrão](015-opcao-de-animacoes.md) | Aceita |
| 016 | [Esc sem hook de teclado](016-esc-sem-hook-de-teclado.md) | Aceita |
| 017 | [Lote na v1.x, sem teto de arquivos](017-lote-na-v1x.md) | Aceita |
| 018 | [Notificação e painel próprios](018-notificacao-e-painel-proprios.md) | Aceita |
| 019 | [Simplificações do v1 (S-01 a S-05)](019-simplificacoes-do-v1.md) | Aceita |
| 020 | [Menu do ícone](020-menu-do-icone.md) | Aceita |
| 021 | [Pipe sem nome entre o residente e o Worker](021-pipe-sem-nome.md) | Aceita |
| 022 | [Imagem → PDF com gerador próprio](022-imagem-pdf-gerador-proprio.md) | Aceita |
| 023 | [Vidro com GDI+ e desfoque próprio](023-vidro-gdiplus-desfoque-proprio.md) | Aceita |
| 024 | [AVIF e voltas de fatias](024-avif-e-voltas-de-fatias.md) | Aceita |
| 025 | [Escolher por clique depois do gesto](025-escolha-por-clique-apos-o-gesto.md) | Aceita |
| 026 | [Aba Vídeo separada e dois motores de vídeo](026-aba-video-e-motores.md) | Aceita |
| 027 | [Faixa de níveis e bolha de vidro (Fase 4b)](027-faixa-de-niveis-e-bolha-de-vidro.md) | Aceita |
| 027 | [Faixa de níveis da etapa 4b](027-faixa-de-niveis.md) | Aceita |
| 028 | [Avisos e Arquivos em vidro translúcido (Fase 4c)](028-avisos-e-arquivos-em-vidro.md) | Aceita |
| 029 | [Progresso real, tempo e pausa no aviso (Fase 4c)](029-progresso-real-e-pausa.md) | Aceita |
| 030 | [Régua de resolução no painel (Fase 4d)](030-regua-de-resolucao.md) | Aceita |
| 031 | [Prévia 0.x publicada pelo CI](031-previa-pelo-ci.md) | Aceita |
| 032 | [Sem dump: modo de erro do processo e exclusão do WER](032-sem-dump-modo-de-erro.md) | Aceita |
| 033 | [PDF com QPDF e PDFium](033-pdfium-e-qpdf.md) | Aceita |
| 034 | [Pizza Brotinho e Pizza Jumbo: motor de documentos isolado](034-brotinho-jumbo-motor-de-documentos.md) | Aceita |
| 035 | [Aba Áudio com o Media Foundation do Windows](035-aba-audio-media-foundation.md) | Aceita |
| 036 | [Limites de saída e de metadados no residente](036-limites-de-saida-e-metadados.md) | Aceita |
| 037 | [Menus menores, móveis e redimensionáveis](037-menus-menores-moveis-e-redimensionaveis.md) | Aceita |
| 038 | [Pacote de saídas com um formato por parte](038-pacote-de-saidas-com-formatos.md) | Aceita |
| 039 | [Formatos por pacote e fatias incompatíveis](039-formatos-por-pacote-e-fatias-incompativeis.md) | Aceita |
| 040 | [JPEG XL com a libjxl no Worker](040-jpeg-xl.md) | Aceita |
| 041 | [Codificação ALAC pela referência Apple](041-alac-referencia-apple.md) | Aceita |

O 027 tem dois arquivos: as regras da faixa e a decisão completa, que prevalece.

Modelo: Status · Data · Contexto · Decisão · Consequências · Alternativas descartadas.

[ADR-041 — Codificação ALAC pela referência Apple](041-alac-referencia-apple.md): decisão de 22/11/2026 para #101; implementação e validação em andamento.
