# Seleção de skills de Matt Pocock para o Pizza — proposta em PR

**Estado:** DRAFT / NÃO HOMOLOGADO / NÃO ATIVO NO PROJETO LOCAL.

Fonte: https://github.com/mattpocock/skills no commit `dc4eb4d7e5e8c7a6720fb10d7823984ad11b49bf`; MIT, licença em `MATT-POCOCK-LICENSE.md`.

## Selecionadas (7)
| Skill | Por que cabe no Pizza | Quando acionar |
| --- | --- | --- |
| `tdd` | Corrigir bugs e desenvolver comportamento comprovado com testes nos seams | Implementação explicitamente autorizada |
| `code-review` | Conformidade técnica + conformidade com requisitos em análises independentes | Revisão de diff/PR |
| `diagnosing-bugs` | Reproduzir falhas e regressões sem alterar material original | Debug autorizado ou diagnóstico read-only |
| `codebase-design` | Simplificar .NET legado e futura arquitetura Rust/Tauri sem criar módulos artificiais | Arquitetura e PCG |
| `handoff` | Evitar perda de referências, quotas, permissões e ownership entre agentes | Transferência manual |
| `prototype` | Validar Orbit/Workspace/previews com dados sintéticos antes do produto | Discovery de UI |
| `writing-for-agents` | Evitar instruções duplicadas e expansão da pasta .agents sem controle | Revisão de skills |

## Não incorporadas neste lote
`implement-spec`, `implement`, `to-spec`, `to-tickets`, `triage`: o fluxo upstream pode criar branches, tickets, subagentes, merges ou escrever automaticamente. Incompatível com gates/PAC/P0 sem adaptação profunda e autorização adicional. `research` requer subagente em background e gravação automática; excluída. `setup-matt-pocock-skills` altera configuração de tracker; excluída. `git-guardrails-claude-code` instala hooks; excluída. `ask-matt`, `wizard`, skills deprecated/in-progress: baixo ganho ou estágio não adequado. Reavaliar por evidência, não por popularidade.

## Precedência e contenção
- Security Shield V2.0, deliberações do PO, P0, documentos e `.agents/rules/` têm precedência.
- Este PR não altera o P0, contrato do verificador, CANAL, MASTERPLAN, código de produção ou gestão dos agentes.
- Nenhuma skill executa ações automaticamente, delega execução, instala dependências ou expande permissões.
- P0 permanece BLOCKED. Nenhum merge sem verificação do estado local remoto/branches e autorização específica do PO.
- O repositório GitHub remoto pode estar atrás de worktrees e alterações locais; **não fazer checkout, pull, reset, push forçado, merge ou resolver conflitos automaticamente**.
- Após autorização, testar reconhecimento das skills em cada agente usado e verificar que não conflitam com `caveman` e `tarefa-worktree`.
