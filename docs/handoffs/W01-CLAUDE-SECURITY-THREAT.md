# Handoff — Onda 01, SPIKE-07: Threat Model da casca Tauri v2 e DevSecOps

- **Data:** 28/11/2026
- **Agente:** Claude Code, arquitetura e DevSecOps
- **Worktree e ramo:** `2-ramos/projeto/spike-security`, ramo `spike/w01-security-threat`, a partir de `origin/main` em `4457c4c`
- **Plano da onda:** `docs/waves/ONDA-01.md` no checkout `1-main` (não rastreado). Ele pede a evidência em `W01-SPIKE-07-SECURITY.md`; o pedido do mantenedor fixou este arquivo.
- **Moldura:** a Onda 01 é estudo medido, sem compromisso de migrar (decisão D-01 de 28/11/2026). Nada aqui altera ADR vigente nem entra no código de produção.
- **Protótipo:** `spikes/spike-security/` (configuração de referência, verificador estático e política do `cargo-deny`)

Classes de evidência como no Dossiê: `[VERIFIED]`, `[PROPOSED]`, `[ASSUMPTION]`, `[BLOCKED]`, `[DEPRECATED]`.

## 1. Resumo

1. A casca Tauri v2 pode respeitar SEC-15, SEC-20, SEC-50 e PRIV-16 **se a WebView for tratada como a parte menos confiável do residente**: ela só recebe um ID opaco de sessão, o nome curto para o miolo e IDs do catálogo, e só devolve IDs. Arquivo, caminho, handle e conteúdo nunca chegam a ela. `[PROPOSED]`
2. A configuração de referência fecha os padrões perigosos do Tauri que a documentação oficial confirma: todos os comandos registrados ficam liberados para todas as janelas sem `AppManifest::commands`, `core:default` é amplo, a CSP só vale se declarada e `freezePrototype` vem desligado. `[VERIFIED]` na documentação de 28/11/2026
3. O verificador estático aplica 19 regras e pega 29 ataques de configuração, sem falso positivo nos padrões seguros (31 de 31 casos). `[VERIFIED]` em `spikes/spike-security/evidencias/`
4. Nada foi compilado nem atacado em tempo de execução: o host não tem `rustc`, `cargo` nem o Tauri CLI. Os três critérios de sucesso do SPIKE-07 ficam aprovados só no nível de configuração. `[BLOCKED]`
5. Quatro ameaças vêm do runtime WebView2, e não do Tauri: rede própria (SmartScreen e diagnósticos), dumps do Crashpad, pasta de dados persistente e o runtime fora do SBOM. Elas podem conflitar com SEC-50 e PRIV-05 e precisam de medição antes da Onda 02. `[ASSUMPTION]`
6. Revisão cruzada: **bloqueio** do SPIKE-01 (leitura contínua do teclado, coordenadas no log, sem OLE) e do SPIKE-02 (CSP malformada que libera script inline e evidência de memória inválida). Bloqueio de desenho no SPIKE-03 (Shift move arquivos; área de transferência fora do inventário LGPD). SPIKE-04, 05 e 06 com condições. `[VERIFIED]` no código dos ramos lido em 28/11/2026

## 2. Escopo e premissas

| Premissa | Classe |
| --- | --- |
| A arquitetura alvo é a da §9 do Dossiê: `pizza-platform` (gesto, drop, bandeja), `pizza-core`, `pizza-worker` isolado e `apps/pizza-ui` em Tauri v2 com Svelte 5 | `[PROPOSED]` |
| O gesto e o drop OLE continuam no Rust nativo do residente, não na WebView (SPIKE-01) | `[PROPOSED]` por este spike; condição de aprovação |
| A conversão continua num Worker em AppContainer sem capabilities e Job Object, recebendo handles (SEC-20 a SEC-29). A segurança de memória do Rust não substitui o sandbox do sistema | `[VERIFIED]` nas SPECS; obrigação para a V2.0 |
| A skill `security-audit` citada na ONDA-01 não existe nesta sessão nem no repositório. A `claude-red` só existe sem rastreamento no `1-main`. Substituí pela modelagem STRIDE da SPECS §4, pelo verificador estático e pela skill `security-review` desta sessão sobre o diff do ramo | `[VERIFIED]` |

## 3. Arquitetura de referência e fronteiras de confiança

```mermaid
flowchart LR
    E["Explorer"] -->|"Ctrl + arraste OLE (CF_HDROP)"| P["pizza-platform<br/>residente Rust, IL médio<br/>IDropTarget, só COPY"]
    P -->|"abre a origem só leitura<br/>cria o temporário"| F["Sistema de arquivos"]
    P --> C["pizza-core<br/>sessão, catálogo, fila"]
    C -->|"pipe sem nome + handles"| W["pizza-worker<br/>AppContainer + Job Object<br/>sem rede"]
    C <-->|"IPC Tauri: só IDs e estado"| UI["WebView2 (pizza-ui)<br/>menos confiável"]
    UI -.->|"proibido: caminho, handle,<br/>conteúdo, rede"| X(("✗"))
```

| Fronteira | O que atravessa | O que nunca atravessa |
| --- | --- | --- |
| Explorer → residente | `CF_HDROP` lido pelo Rust | Nada é devolvido além de `DROPEFFECT_COPY` ou `NONE` (SEC-05) |
| Residente → Worker | Handles duplicados, `converterId`, opções validadas | Caminho (SEC-15) |
| Núcleo → WebView | ID opaco da sessão (`u64`), nome curto para exibição, IDs de fatias, estado e progresso | Caminho completo, handle, bytes do arquivo, metadados, senha |
| WebView → núcleo | `estado_do_menu`, `escolher(sessão, conversor, nível)`, `cancelar(sessão)` | Comando de sistema, caminho, texto livre interpretado |
| WebView → rede | Nada (CSP `connect-src ipc: http://ipc.localhost`) | Qualquer origem remota (SEC-50) |

O nome curto aparece na tela, como no legado (PRIV-17), mas vira **texto**, nunca HTML (ameaça W-01).

## 4. Threat model STRIDE da casca

| ID | Categoria | Ameaça | Mitigação | Regra ou requisito | Classe |
| --- | --- | --- | --- | --- | --- |
| W-01 | Elevação | Nome de arquivo ou metadado com HTML ou script, renderizado na WebView (XSS) | Renderizar só como texto (sem `{@html}`, `innerHTML` ou `insertAdjacentHTML`); CSP sem inline e sem `eval`; `freezePrototype` | R04, R05, R09 | `[PROPOSED]`; teste de execução `[BLOCKED]` |
| W-02 | Elevação | Dependência npm comprometida chama o IPC (cadeia de suprimentos do frontend) | Três comandos apenas; `AppManifest::commands`; nenhum plugin; lockfile; `npm audit` no CI; avaliar o padrão de isolamento | R14 a R19 | `[PROPOSED]` |
| W-03 | Adulteração | Argumentos forjados no IPC: ID com `..\`, conversor inexistente, payload gigante | Tipos estritos no Rust (`u64`, enum do catálogo), `deny_unknown_fields`, teto de tamanho como o SEC-13, sessão expirada recusada | SEC-13 (análogo) | `[PROPOSED]` |
| W-04 | Divulgação | Caminhos entregues ao JavaScript pelo drop nativo do Tauri (`dragDropEnabled`, padrão `true`) | `dragDropEnabled: false` em toda janela; o drop é do `pizza-platform` | R12, SEC-15 | `[VERIFIED]` na configuração |
| W-05 | Elevação | A WebView decodifica arquivo do usuário (miniatura, `img src`, asset protocol): parser não confiável fora do AppContainer | `assetProtocol.enable: false`; `img-src 'self'` só com ícones do pacote; miniaturas, se existirem, geradas pelo Worker | R10, SEC-20 | `[VERIFIED]` na configuração |
| W-06 | Divulgação | Navegação para URL remota, `window.open` ou janela remota | CSP; `url` local; handler de navegação no Rust que só aceita a origem do app | R04; handler `[PROPOSED]` | `[PROPOSED]` |
| W-07 | Divulgação | O runtime WebView2 faz rede própria: SmartScreen de navegação, diagnósticos, atualização do Evergreen | Desligar a verificação de reputação (`IsReputationCheckingRequired = false`) e revisar os argumentos do ambiente; medir com TST-13 por 24 h | SEC-50, PRIV-02 | `[ASSUMPTION]`: não medido |
| W-08 | Divulgação | O Crashpad da WebView2 grava dumps na pasta de dados | Confirmar onde e quando grava e se dá para desligar. Se não der, é conflito com PRIV-05 e exige ADR | PRIV-05, ADR-032 | `[ASSUMPTION]`; possível `[BLOCKED]` |
| W-09 | Divulgação | Pasta de dados da WebView2 guarda cache, histórico e `localStorage` com nomes de arquivo | Pasta em `%LOCALAPPDATA%\Pizza` com a ACL da PRIV-15; nada de nome em `localStorage`; limpeza no início | PRIV-13 a PRIV-16 | `[PROPOSED]` |
| W-10 | Elevação | DevTools, menu de contexto, atalhos do navegador (F5, F12, Ctrl+P, Ctrl+F) no build de release | DevTools fora do build e sem `core:webview:allow-internal-toggle-devtools`; desligar menu de contexto e atalhos do navegador nas configurações da WebView2 | R16 | `[PROPOSED]` |
| W-11 | Divulgação | Atalho global de teclado para abrir a janela (a ONDA-01 cita "comando de atalho" no SPIKE-02) | Plugin `global-shortcut` proibido; teclado só na janela em foco | R17, SEC-01, `deny.toml` | `[VERIFIED]` na configuração |
| W-12 | Divulgação | Área de transferência lida pela interface | Plugin proibido; qualquer uso exige ADR, inventário LGPD e requisito `PRIV-` (D-09) | R17, SPECS §3 | `[VERIFIED]` na configuração |
| W-13 | Falsificação | O frontend emite eventos que listeners do núcleo tratam como confiáveis | Sem `core:event:allow-emit`; o núcleo só aceita comandos com permissão | R16 | `[VERIFIED]` na configuração |
| W-14 | Divulgação | Console da WebView encaminhado a log (`tauri-plugin-log`) | Plugin proibido; log só no Rust, com IDs e códigos | PRIV-16, `deny.toml` | `[VERIFIED]` na configuração |
| W-15 | Elevação | DLL plantada (`WebView2Loader.dll` e outras) | `SetDefaultDllDirectories` como no SEC-80; conferir se o loader é estático | SEC-80 | `[ASSUMPTION]` |
| W-16 | Adulteração | Runtime WebView2 Evergreen atualizado pelo Windows, fora do SBOM e da proveniência do Pizza | Registrar como risco residual ou avaliar o Fixed Version Runtime (tamanho e atualizações de segurança por conta do Pizza) | R-11 do Dossiê | `[ASSUMPTION]` |
| W-17 | Negação de serviço | Inundação de eventos ou de chamadas IPC trava o residente | Um pedido por sessão; fila com teto (R-04 do Dossiê) | SEC-46 | `[PROPOSED]` |
| W-18 | Elevação | Plugins com acesso amplo entram aos poucos (shell, fs, http, opener, updater) | Banidos no `deny.toml`; R13 e R17 no verificador | `deny.toml` | `[VERIFIED]` na configuração; `cargo deny` não executado |

## 5. Políticas propostas

### 5.1 CSP (`app.security.csp`)

| Diretiva | Valor | Motivo |
| --- | --- | --- |
| `default-src` | `'none'` | Tudo fechado por padrão |
| `script-src` | `'self'` | Só o pacote; o Tauri acrescenta hashes e nonces próprios na compilação. Sem `unsafe-inline`, `unsafe-eval` ou `wasm-unsafe-eval` |
| `style-src` | `'self'` | Sem estilo inline; os nonces do Tauri cobrem os seus |
| `img-src`, `font-src` | `'self'` | Ícones e fontes do pacote; nada de arquivo do usuário (W-05) |
| `connect-src` | `ipc: http://ipc.localhost` | Só o IPC do Tauri (SEC-50) |
| `media-src`, `object-src`, `frame-src`, `worker-src`, `manifest-src` | `'none'` | Sem uso |
| `base-uri`, `form-action`, `frame-ancestors` | `'none'` | Sem desvio de base, formulário ou embutimento |

O `devCsp` fica nulo, para o desenvolvimento usar a mesma política. Um servidor de desenvolvimento com `ws://` reprova em R04, de propósito. Se o time precisar de recarga ao vivo, a exceção vai num perfil de desenvolvimento separado e nunca num build publicado.

### 5.2 Capabilities e comandos

| Permissão | Para quê |
| --- | --- |
| `core:event:allow-listen`, `core:event:allow-unlisten` | Receber estado e progresso do núcleo |
| `core:window:allow-start-dragging` | Mover a própria janela (ADR-037) |
| `allow-estado-do-menu`, `allow-escolher`, `allow-cancelar` | Os três comandos do Pizza |

Ficam de fora: `core:default` e todos os `*:default`, emitir eventos, devtools, mudar menu ou bandeja pela interface, `image:from-path`, `path:*` e qualquer plugin. A capability é só para `windows` e não tem `remote`. O `build.rs` lista os três comandos no `AppManifest`.

Contrato proposto dos comandos (o núcleo valida tudo e nunca confia na interface):

| Comando | Entrada | Saída | Validação |
| --- | --- | --- | --- |
| `estado_do_menu` | nenhuma | `{ sessao: u64, nome: string (≤ 80 caracteres, sem caminho), fatias: [id do catálogo], aba: id }` | Só a sessão ativa do gesto |
| `escolher` | `sessao: u64`, `conversor: id`, `nivel: id opcional` | `ok` ou código de erro da SPECS §10.4 | Sessão viva; conversor existente no catálogo e compatível com o arquivo; nível entre os do conversor |
| `cancelar` | `sessao: u64` | `ok` | Idempotente |

### 5.3 Endurecimento da WebView2 a confirmar na Onda 02 `[PROPOSED]`

Desligar a verificação de reputação, o menu de contexto, os atalhos do navegador, o salvamento de senha e o preenchimento automático. Pasta de dados própria com ACL. DevTools fora do release. Handler de navegação e de nova janela no Rust, recusando tudo que não for a origem do app. Avaliar o padrão de isolamento do Tauri: a documentação o recomenda, mas no Windows o iframe de isolamento não carrega módulos ES e exige script embutido na compilação.

### 5.4 DevSecOps

| Controle | Estado |
| --- | --- |
| `cargo deny check` com a política de `spikes/spike-security/deny.toml`: licenças compatíveis com GPL-3.0 e sem AGPL, só crates.io, sem git, plugins proibidos | `[PROPOSED]`; não executado `[BLOCKED]` |
| `cargo audit` no CI, falhando em aviso com correção | `[PROPOSED]` |
| `npm ci` com lockfile e `npm audit --omit=dev` no CI; nenhuma dependência de runtime além do Svelte compilado | `[PROPOSED]` |
| `conferir-seguranca.ps1` no CI para toda mudança em `src-tauri/` | `[VERIFIED]` localmente; integração ao CI `[PROPOSED]` |
| SBOM CycloneDX também para Rust e npm; registrar a versão da WebView2 usada nos testes | `[PROPOSED]` |
| Toolchain fixada (`rust-toolchain.toml`) e CodeQL para Rust | `[PROPOSED]` |
| Só o CI publica (SPECS §11), mantido para a V2.0 | `[VERIFIED]` como requisito vigente |

## 6. Conformidade

| Requisito | Veredito para a casca proposta | Classe |
| --- | --- | --- |
| SEC-15, caminho fora do IPC | Atendido no desenho: drop no Rust, `dragDropEnabled: false`, comandos só com IDs, nada de `path:*` ou `fs:*` | `[VERIFIED]` na configuração; execução `[BLOCKED]` |
| SEC-20, parser só no Worker isolado | Atendido no desenho: `assetProtocol` desligado e `img-src 'self'`. Depende de o `pizza-worker` manter AppContainer e Job Object; o SPIKE-05 e o SPIKE-06 não podem mover parsing para o processo da casca | `[VERIFIED]` na configuração; o executor V2.0 `[BLOCKED]` |
| PRIV-16, log sem dado do usuário | Atendido na casca: sem plugin de log e sem console encaminhado. **Violado no SPIKE-01** (coordenadas do cursor impressas) | Casca `[VERIFIED]` na configuração; SPIKE-01 `[VERIFIED]` como violação |
| SEC-50, sem rede | Atendido para o conteúdo (CSP e capabilities). Rede do runtime WebView2 não medida (W-07) | Parcial; `[ASSUMPTION]` |
| SEC-01, sem hook de teclado | Atendido na casca (sem `global-shortcut`). **Violado no espírito pelo SPIKE-01**, que lê o teclado a cada 10 ms contra o SEC-02 | `[VERIFIED]` |
| PRIV-05, sem dump | Depende do Crashpad da WebView2 (W-08) | `[ASSUMPTION]` |

### Critérios de sucesso do SPIKE-07 (ONDA-01)

| Critério | Resultado |
| --- | --- |
| 1. O frontend não consegue pedir shell nem ler arquivo arbitrário | Garantido pela configuração (R10, R12, R16 a R19). Ataque real pelo IPC `[BLOCKED]` sem toolchain |
| 2. CSP bloqueia script remoto | Garantido pela configuração (R04 a R06). Teste no navegador da WebView `[BLOCKED]` |
| 3. `security-audit` sem achado alto ou crítico | A skill não existe nesta sessão. A `security-review` falhou ao iniciar neste ambiente (erro do shell interno da skill). Substituída pelo verificador estático (31/31) e por revisão manual do diff (§8). `[BLOCKED]` até uma auditoria real |

## 7. Revisão cruzada dos spikes

Nenhum spike entregou handoff até 28/11/2026. Revisei o código já commitado nos ramos, só lendo, e os planos da ONDA-01.

| Spike | Veredito | Motivos | O que libera |
| --- | --- | --- | --- |
| SPIKE-01 Win32 Drag (`spike/w01-win32-drag` em `654766a`) | **Bloqueado** | (a) Lê `GetAsyncKeyState(VK_CONTROL)` e `VK_LBUTTON` a cada 10 ms, o tempo todo: contraria o SEC-02 (Ctrl lido só no início do arraste) e o NFR-02 (CPU 0%, sem polling), e é o padrão que a T-13 da SPECS quer evitar. (b) Lê `GetCursorPos` em laço e imprime `cursor_pos` no `Debug` do evento: coordenadas em log (PRIV-16). (c) Não há `IDropTarget` nem leitura de `CF_HDROP`; `file_count = 1` é fixo, e qualquer Ctrl + clique dispara. (d) A latência é medida logo depois de `Instant::now()` e o teste dorme 12 ms e confere `< 50` ms: tautológico. (e) O `RESULTADO.md` declara "Validado", p95 ≤ 25 ms e SEC-05/31 respeitados sem medição e sem drop target | Gesto pelo OLE `IDropTarget` com Ctrl lido uma vez no `DragEnter`, como no legado; nenhuma coordenada ou caminho em log; latência medida com 50 repetições reais |
| SPIKE-02 Tauri Shell (`spike/w01-tauri-shell` em `95784dd`) | **Bloqueado** | (a) CSP sem `;`: o `style-src` vira fonte do `default-src`, e a política efetiva permite script inline. O verificador aponta 12 violações (`evidencias/spike-02-95784dd.txt`). (b) Sem capabilities, sem `build.rs`, `dragDropEnabled` no padrão `true`, `freezePrototype` no padrão `false`. (c) `main.rs` sem `fn main` nem `tauri::Builder`: não é uma aplicação Tauri. (d) O teste de memória mede o próprio processo de teste, não a árvore da WebView2, contra o método da ONDA-01; fora do Windows devolve 45/32 MB fixos. (e) `window-vibrancy` sem justificativa no PR. (f) O "comando de atalho" do plano não pode ser atalho global (SEC-01) | Adotar a configuração de `spikes/spike-security/src-tauri/` e passar no `conferir-seguranca.ps1`; medir a memória privada somando os PIDs do app e da WebView2 |
| SPIKE-03 Clipboard | **Bloqueado no desenho** | (a) "Shift + Clique / Soltar": no arraste do Windows, Shift **move** o arquivo (PIZZA-PROJETO §2.2, ADR-001); um erro do app passa a mover o original (SEC-05, SEC-31). (b) Ler e gravar a área de transferência contraria a SPECS §3 ("não coleta área de transferência") e o PRIV-16, e não tem ADR (D-09) | Decisão do mantenedor sobre D-09, ADR com caso de uso, item no inventário LGPD e requisito `PRIV-` próprio; gesto que nunca dependa de Shift |
| SPIKE-04 A11y | Aprovável com condições | Sem superfície nova de segurança. Condições: tokens e CSS sob a CSP da §5.1 (sem estilo inline); nada de fonte ou imagem remota; o protótipo de navegador do Playwright não pode usar origem remota | Passar no verificador quando virar `src-tauri` |
| SPIKE-05 WASM | Aprovável só como estudo, risco alto | Cartuchos de terceiros abrem distribuição de código (R-12 do Dossiê, D-10). Condições: WASI sem `preopens` de diretório, sem sockets e sem variáveis de ambiente; memória e fuel limitados; o host roda **dentro** do Worker em AppContainer, nunca no processo da casca; origem e assinatura dos cartuchos antes de qualquer distribuição | ADR próprio com modelo de ameaças antes da Onda 02 |
| SPIKE-06 Formatos (`spike/w01-formats-parity`, trabalho ainda não commitado) | Aprovável com condições | Crates em Rust puro ainda interpretam arquivo não confiável: o código roda no Worker isolado (SEC-20). Condições: features mínimas dos crates (o `image` decodifica muitos formatos por padrão, contra a lista explícita do SEC-45); limites do SEC-40 a 44 antes de alocar; PRIV-30/31 conferidos com verificador independente; licenças pelo `deny.toml` | Matriz de paridade com features e licenças por crate |

Observação de governança: a ONDA-01 manda consolidar em `docs/adr/002-*` a `008-*`. Os números 002 a 008 já existem em `docs/2-decisoes/`, e `docs/adr/` está fora da cascata (M-10 e D-06 do registro da Onda 00).

## 8. Evidências

| Evidência | Resultado |
| --- | --- |
| `spikes/spike-security/evidencias/testar-conferir.txt` | 31 casos: a referência passa, os padrões seguros omitidos passam e 29 ataques de configuração são pegos pela regra esperada |
| `spikes/spike-security/evidencias/referencia.txt` | "Configuração conforme: R01 a R19" |
| `spikes/spike-security/evidencias/spike-02-95784dd.txt` | 12 violações na configuração do SPIKE-02 |
| Documentação oficial do Tauri v2 (security, capabilities, permissions, csp, isolation, core-permissions e config), lida em 28/11/2026 | Fatos citados nas §4 e §5 |
| Skill `security-review` sobre o diff deste ramo | Falhou ao iniciar (erro do shell interno da skill, `claude-*-cwd` inexistente). Revisão manual do diff no lugar: os scripts não acessam rede, só removem as próprias pastas temporárias por caminho literal e não executam conteúdo lido. Ela achou uma lacuna no verificador (origem sem esquema, como `localhost:1420`), corrigida com caso de teste |

**Não executado:** compilação, ataque XSS ou de injeção no IPC em tempo de execução, `cargo deny`, `cargo audit`, `npm audit`, medição de rede e de dumps da WebView2. Todos dependem do toolchain Rust e do Tauri CLI no host.

## 9. Pendências e decisões

| Item | Dono sugerido |
| --- | --- |
| Instalar o toolchain Rust e o Tauri CLI com avaliação de risco escrita, para rodar os ataques do §6 e o `cargo deny` | Mantenedor |
| Medir W-07 (rede da WebView2) com TST-13 e W-08 (Crashpad) com o TST-20 | Antigravity, no SPIKE-02 |
| D-09: área de transferência (SPIKE-03) | Mantenedor |
| D-10: cartuchos WASM (SPIKE-05) | Mantenedor |
| Corrigir o SPIKE-01 e o SPIKE-02 antes de qualquer recomendação para a Onda 02 | Antigravity |
| Decidir entre o padrão de isolamento do Tauri e o `brownfield` com a lista mínima de comandos | Onda 02, por ADR |
| Local e numeração dos ADRs da Onda 01 | Mantenedor (D-06) |

## 10. Arquivos e versionamento

| Arquivo | Ação |
| --- | --- |
| `spikes/spike-security/README.md` | Criado |
| `spikes/spike-security/src-tauri/tauri.conf.json` | Criado |
| `spikes/spike-security/src-tauri/capabilities/radial.json` | Criado |
| `spikes/spike-security/src-tauri/permissions/pizza.toml` | Criado |
| `spikes/spike-security/src-tauri/build.rs` | Criado |
| `spikes/spike-security/deny.toml` | Criado |
| `spikes/spike-security/conferir-seguranca.ps1` e `testar-conferir.ps1` | Criados |
| `spikes/spike-security/evidencias/` | Criado |
| `docs/handoffs/W01-CLAUDE-SECURITY-THREAT.md` | Este relatório |

Ramo `spike/w01-security-threat`. Conforme a ONDA-01, nada deste ramo deve ser integrado ao código definitivo; o PR existe para revisão.
