# ADR-050 — Proteger o arquivo de saída com senha

- **Status:** Aceita pelo mantenedor em 04/12/2026. Sem código. Complementa o ADR-033 (PDF com QPDF e PDFium) e a §6.7 da SPECS. Ajusta o ADR-025 em um ponto: o botão direito em Juntar e Word para PDF.
- **Data:** 2026-12-04

## Contexto

A SPECS já trata o PDF que **chega** com senha (FR-24, FR-25 e SEC-70 a SEC-75). Faltava o caso oposto: pôr senha numa saída cujo original não tinha, como uma foto de laudo que vira PDF.

Hoje o app não tem nenhuma das duas partes. Um PDF protegido recebe o erro `PASSWORD`.

O desenho está no Dossiê: Fluxo-Protecao (ao vivo), SEN-1 (estados da tela) e SEN-2 (formatos e critérios de aceite).

## Decisão

- **Opção "Proteger arquivo de saída":** última linha do painel de opções, com a descrição "Adicionar criptografia e senha". Vem desligada. Soltar direto na fatia continua convertendo sem senha (FR-20, FR-21).
- **Juntar e Word para PDF:** não têm opções e hoje não abrem painel (FR-21). Neles, o botão direito passa a abrir um painel só com a linha da proteção. Soltar ou clicar na fatia continua convertendo direto, sem senha. As outras conversões sem opções, como TIFF e GIF, não mudam.
- **Só PDF, por enquanto:** vale para toda saída em PDF, com a senha do próprio formato em AES-256, pela QPDF que já vem no app. A pessoa não escolhe algoritmo, e RC4 nunca é usado (SEC-74).
- **Formato que não guarda senha:** a linha aparece desligada, com o motivo. Se o arquivo também pode virar PDF, o painel oferece essa conversão.
- **Uma senha só, para abrir:** sem senha separada de permissões. Bloquear impressão ou cópia depende da boa vontade do leitor de PDF e não protege o conteúdo. No arquivo, a senha de dono é igual à de abrir e nunca fica vazia: com a de dono vazia, um PDF em AES-256 pode ser aberto sem senha.
- **Senha mínima:** qualquer senha não vazia é aceita, digitada duas vezes. Com menos de 12 caracteres, o painel avisa e deixa continuar. Não exige símbolos nem mostra medidor de força.
- **Sem recuperação:** o Pizza não guarda, não envia e não recupera a senha. O painel diz isso antes de converter. O original continua na pasta, sem senha, e a pessoa pode converter de novo.
- **Configurações e "Usar sempre":** gravam só o interruptor. A senha é pedida em cada conversão (SEC-70).

## Consequências

- Requisitos novos: FR-33, SEC-77 e SEC-78. A entrada protegida e a saída protegida usam o mesmo campo, com as mesmas regras de memória e de log (SEC-70 a SEC-73 e SEC-84).
- A mensagem `convert` passa a levar a senha ao Worker. Ela não pode entrar em `options`, que é conferido e pode ser registrado; o contrato é definido na implementação.
- Todo conversor que gera PDF termina pela QPDF quando a proteção está ligada, inclusive Imagem → PDF, que hoje usa o gerador próprio (ADR-022).
- Nenhuma dependência nova.
- O interruptor aparece só depois de a implementação passar pelos critérios da SEN-2. Até lá, nenhum texto público pode dizer que o Pizza protege arquivos com senha.

## Alternativas descartadas

- **Contêiner criptografado para imagem, áudio e texto, agora:** adiado. Pede formato, cifra e talvez uma biblioteca, e quem recebe precisa de um programa que abra o pacote. Se voltar, ganha ADR próprio.
- **Senha de abrir e senha de permissões:** dois campos, e a segunda não protege de verdade.
- **Exigir letras, números e símbolos:** leva a senhas curtas e previsíveis. O comprimento importa mais.
- **Guardar a senha no cofre do Windows:** contraria o SEC-70.
- **Proteger por padrão:** quem esquecer a senha perde o arquivo novo.
