# SPIKE-07 — configuração de referência da casca Tauri v2

Protótipo de **configuração**, não de aplicativo. O host não tem toolchain Rust nem Tauri CLI, então nada aqui foi compilado. O relatório completo está em `docs/handoffs/W01-CLAUDE-SECURITY-THREAT.md`.

| Arquivo | Papel |
| --- | --- |
| `src-tauri/tauri.conf.json` | CSP estrita, protótipo congelado, sem asset protocol, sem API global, drop desligado na WebView, lista explícita de capabilities |
| `src-tauri/capabilities/radial.json` | Única capability: ouvir eventos, arrastar a própria janela e três comandos do Pizza |
| `src-tauri/permissions/pizza.toml` | Os três comandos que a interface pode chamar |
| `src-tauri/build.rs` | `AppManifest::commands`, para nenhum outro comando ficar liberado por padrão |
| `deny.toml` | Política proposta do `cargo-deny`: licenças, fontes e plugins proibidos |
| `conferir-seguranca.ps1` | Verificador estático das regras R01 a R19 |
| `testar-conferir.ps1` | 26 ataques de configuração; cada um deve ser pego pela regra certa |

Para conferir:

```powershell
pwsh -NoProfile -File ./testar-conferir.ps1
```

O verificador aceita outra pasta `src-tauri` com `-SrcTauri`, para revisar a configuração de outro spike sem editá-la.
