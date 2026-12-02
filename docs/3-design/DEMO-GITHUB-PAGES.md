# Demonstração interativa — GitHub Pages

Status: proposta de apresentação, sem implementação, deploy ou aprovação de release.

## Objetivo

Reproduzir a referência “Ref · Fluxo completo, do arquivo ao arquivo novo (claro e escuro, ao vivo)” do Dossiê em uma experiência navegável. A demonstração será explicitamente uma simulação, não o conversor real.

## Escopo

- Seis etapas: seleção de fachada.jpg fictício, Ctrl e arrastar simulado, menu, hover/escolha PNG, opções, progresso e resultado fictício.
- Temas claro e escuro sincronizados com a paleta do Dossiê; alternância manual, opção de seguir o sistema.
- Teclado, toque, foco visível, texto alternativo, contraste WCAG AA e redução de movimento. Controle de iniciar, pausar, reiniciar e avançar etapas.
- HTML, CSS, SVG e JavaScript estáticos, sem dependências externas por padrão. Sem upload, leitura de arquivos reais, execução de conversores, telemetria, cookies ou coleta de dados. A hospedagem pode registrar acessos conforme sua política.
- Identificar visualmente recursos de referência que não estão na prévia atual. Não prometer datas, segurança certificada ou suporte a formatos não entregues.

## Entrega proposta

1. Validar a referência e o escopo com o mantenedor.
2. Criar protótipo em branch dedicada, com arquivos fictícios e assets revisados.
3. Revisar código e acessibilidade independentemente; testar navegação, dispositivos, temas, redução de movimento e ausência de solicitações externas originadas pela demo.
4. Submeter PR separado. Após aprovação humana, configurar Pages para publicar somente o diretório estático revisado, sem expor outros arquivos do repositório.
5. Validar URL real, conteúdo e cabeçalhos disponíveis; só então adicionar link “Experimente o Pizza” ao README e ao campo Website.

Não habilitar Pages, Actions de deploy ou permissões nesta entrega. Não alterar roadmap abas → auditoria 5c → estética. A demo não substitui os gates de segurança do produto.

## Metadados sugeridos para revisão

Descrição: Conversor de arquivos para Windows com menu circular, processamento local e segurança desde o projeto. Ctrl + arrastar, escolha e converta.

Topics: file-converter, windows, csharp, dotnet, nativeaot, offline, local-first, privacy-first, radial-menu, desktop-app, image-converter, pdf-tools, audio-converter, open-source, liquid-glass.

Apresentação: fixar Pizza no perfil; usar imagem social estática revisada; manter Website vazio até existir uma URL pública validada. Aplicar manualmente as configurações About, Topics e Social preview após revisão, pois não fazem parte de um PR de arquivos. Não publicar dados pessoais ou imagens de arquivos reais.

## Checklist da apresentação consolidada

- Conferir README em GitHub desktop/mobile e temas claro/escuro.
- Conferir ícones vetoriais, ciclo de 28 s, fallback e redução de movimento.
- Conferir a captura estática disponível na main, links internos e textos alternativos. As capturas adicionais geradas pelo aplicativo permanecem nos PRs #135/#137, fora deste polimento.
- PR #135/#137: capturas geradas e alterações do Pizza.UiPreview continuam propostas separadas. Não importar ou regenerar a capa sem revisão da divergência entre o gerador raster e a capa vetorial publicada.
- Conferir CI e CodeQL no SHA final; revisão independente e aprovação humana antes de merge.
- Após merge aprovado, verificar perfil e README principal; #136 já foi integrado. Decidir destino dos PRs #135 e #137 sem fechá-los automaticamente.
