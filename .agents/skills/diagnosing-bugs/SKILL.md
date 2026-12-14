---
name: diagnosing-bugs
description: "Diagnóstico reproduzível de falhas, regressões, travamentos e desempenho no Pizza; construir sinal RED antes de propor correção."
---
# Diagnosing Bugs — Pizza
Adaptada de Matt Pocock, `skills/engineering/diagnosing-bugs`, versão dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf (MIT).

## Passos
1. **Autorizar e delimitar.** Determinar comportamento relatado, impacto, versão, ambiente, dados permitidos e gate aplicável. Se P0 BLOCKED, limitar-se à investigação documental ou experimento sintético especificamente autorizado.
2. **Construir sinal de falha.** Preferir teste público, fixture sintética, execução CLI controlada, comparação diferencial ou harness isolado. Um sinal é válido quando poderia acusar exatamente o defeito observado.
3. **Estabilizar.** Fixar versão, dependências, seed, tempo e ambiente; anotar comandos e saídas sanitizados; registrar o que não foi reproduzido.
4. **Isolar causa.** Uma hipótese por experimento; variar uma condição, coletar evidência antes/depois; registrar explicações concorrentes e lacunas NV.
5. **Corrigir somente após autorização.** Encaminhar para `tdd`; revisar regressões, efeitos colaterais, privacidade e rollback.

## Salvaguardas Pizza
- Nenhuma leitura/exposição não autorizada de nomes, caminhos, arquivos, credenciais, memórias ou transcrições.
- Nunca testar falhas de parser/preview com arquivos reais ou abrir conteúdo hostil fora de isolamento autorizado.
- Git: diagnóstico read-only, sem `gc`, `prune`, `reset`, correção de grafos, fetch ou manutenção automática.
- Não buscar rede, instalar dependências ou executar ferramentas auxiliares do repositório restaurado sem autorização.
- Se o sinal não puder ser construído, retornar NV com tentativa/evidência; não inventar causa.

Entrega: sintoma; mínimo reprodutor; hipótese; evidências; risco; impacto; proposta de teste e correção; itens NV.

Origem: `skills/engineering/diagnosing-bugs/SKILL.md`; licença em `../MATT-POCOCK-LICENSE.md`.
