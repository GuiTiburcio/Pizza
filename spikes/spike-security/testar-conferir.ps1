# Prova o verificador nos dois sentidos: a configuração de referência passa e cada ataque de configuração é pego
# pela regra esperada. Cada caso copia src-tauri para uma pasta temporária e aplica uma mutação.
$ErrorActionPreference = 'Stop'
$base = Join-Path $PSScriptRoot 'src-tauri'
$conferir = Join-Path $PSScriptRoot 'conferir-seguranca.ps1'

function Rodar([string] $pasta) {
    $saida = & pwsh -NoProfile -File $conferir -SrcTauri $pasta 2>&1
    return [pscustomobject]@{ Codigo = $LASTEXITCODE; Saida = ($saida -join "`n") }
}

function ComConf([scriptblock] $mutar) {
    $tmp = Join-Path ([IO.Path]::GetTempPath()) ('pizza-s07-' + [guid]::NewGuid().ToString('N'))
    Copy-Item -Recurse -LiteralPath $base -Destination $tmp
    & $mutar $tmp
    return $tmp
}

function Json([string] $arquivo, [scriptblock] $mudar) {
    $o = Get-Content -Raw -LiteralPath $arquivo | ConvertFrom-Json -AsHashtable
    & $mudar $o
    $o | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $arquivo -Encoding utf8
}

$casos = @(
    @{ Nome = 'CSP removida'; Regra = 'R01'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.csp = $null } } },
    @{ Nome = 'script remoto (CDN)'; Regra = 'R04'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.csp['script-src'] = "'self' https://cdn.jsdelivr.net" } } },
    @{ Nome = 'connect-src para servidor'; Regra = 'R06'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.csp['connect-src'] = 'ipc: http://ipc.localhost https://api.exemplo.com' } } },
    @{ Nome = 'script inline'; Regra = 'R05'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.csp['script-src'] = "'self' 'unsafe-inline'" } } },
    @{ Nome = 'CSP sem ponto e vírgula (caso do SPIKE-02)'; Regra = 'R05'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.csp = "default-src 'self' 'unsafe-inline' style-src 'self' 'unsafe-inline'" } } },
    @{ Nome = 'capabilities ausentes'; Regra = 'R14'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.Remove('capabilities') } } },
    @{ Nome = 'eval'; Regra = 'R05'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.csp['script-src'] = "'self' 'unsafe-eval'" } } },
    @{ Nome = 'servidor local sem esquema'; Regra = 'R04'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.csp['script-src'] = "'self' localhost:1420" } } },
    @{ Nome = 'curinga'; Regra = 'R04'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.csp['img-src'] = '*' } } },
    @{ Nome = 'devCsp frouxa'; Regra = 'R04'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.devCsp = "default-src 'self'; script-src 'self'; connect-src ipc: http://ipc.localhost ws://localhost:1420; object-src 'none'; base-uri 'none'; frame-ancestors 'none'" } } },
    @{ Nome = 'injeção de CSP desligada'; Regra = 'R08'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.dangerousDisableAssetCspModification = $true } } },
    @{ Nome = 'protótipo mutável'; Regra = 'R09'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.freezePrototype = $false } } },
    @{ Nome = 'asset protocol'; Regra = 'R10'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.assetProtocol = @{ enable = $true; scope = @('$HOME/**') } } } },
    @{ Nome = 'API global'; Regra = 'R11'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.withGlobalTauri = $true } } },
    @{ Nome = 'drop na WebView'; Regra = 'R12'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.windows[0].dragDropEnabled = $true } } },
    @{ Nome = 'janela remota'; Regra = 'R04'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.windows[0].url = 'https://pizza.exemplo.com' } } },
    @{ Nome = 'plugin configurado'; Regra = 'R13'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.plugins = @{ updater = @{ endpoints = @('https://x') } } } } },
    @{ Nome = 'capabilities implícitas'; Regra = 'R14'; Mutar = { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.security.capabilities = @() } } },
    @{ Nome = 'capability remota'; Regra = 'R15'; Mutar = { param($p) Json "$p/capabilities/radial.json" { param($o) $o.remote = @{ urls = @('https://*.exemplo.com') } } } },
    @{ Nome = 'core:default'; Regra = 'R16'; Mutar = { param($p) Json "$p/capabilities/radial.json" { param($o) $o.permissions += 'core:default' } } },
    @{ Nome = 'webview devtools'; Regra = 'R16'; Mutar = { param($p) Json "$p/capabilities/radial.json" { param($o) $o.permissions += 'core:webview:allow-internal-toggle-devtools' } } },
    @{ Nome = 'emitir evento ao núcleo'; Regra = 'R16'; Mutar = { param($p) Json "$p/capabilities/radial.json" { param($o) $o.permissions += 'core:event:allow-emit' } } },
    @{ Nome = 'shell'; Regra = 'R17'; Mutar = { param($p) Json "$p/capabilities/radial.json" { param($o) $o.permissions += 'shell:allow-execute' } } },
    @{ Nome = 'fs'; Regra = 'R16'; Mutar = { param($p) Json "$p/capabilities/radial.json" { param($o) $o.permissions += 'fs:default' } } },
    @{ Nome = 'área de transferência'; Regra = 'R17'; Mutar = { param($p) Json "$p/capabilities/radial.json" { param($o) $o.permissions += 'clipboard-manager:allow-read-text' } } },
    @{ Nome = 'atalho global'; Regra = 'R17'; Mutar = { param($p) Json "$p/capabilities/radial.json" { param($o) $o.permissions += 'global-shortcut:allow-register' } } },
    @{ Nome = 'permissão de app inexistente'; Regra = 'R18'; Mutar = { param($p) Json "$p/capabilities/radial.json" { param($o) $o.permissions += 'allow-ler-arquivo' } } },
    @{ Nome = 'sem AppManifest'; Regra = 'R19'; Mutar = { param($p) Set-Content -LiteralPath "$p/build.rs" -Value 'fn main() { tauri_build::build() }' } },
    @{ Nome = 'comando fora do AppManifest'; Regra = 'R19'; Mutar = { param($p) Add-Content -LiteralPath "$p/permissions/pizza.toml" -Value "`n[[permission]]`nidentifier = ""allow-ler""`ncommands.allow = [""ler_arquivo""]" } }
)

$falhas = 0
$ok = Rodar $base
if ($ok.Codigo -ne 0) { $falhas++; Write-Output "FALHA referência deveria passar:`n$($ok.Saida)" } else { Write-Output "ok   referência passa" }

# Chaves omitidas cujo padrão do Tauri é seguro não podem reprovar.
$omitidas = ComConf { param($p) Json "$p/tauri.conf.json" { param($o) $o.app.Remove('withGlobalTauri'); $o.app.security.Remove('dangerousDisableAssetCspModification') } }
try {
    $r = Rodar $omitidas
    if ($r.Codigo -ne 0) { $falhas++; Write-Output "FALHA padrões seguros omitidos deveriam passar:`n$($r.Saida)" } else { Write-Output "ok   padrões seguros omitidos passam" }
} finally { Remove-Item -Recurse -Force -LiteralPath $omitidas }

foreach ($c in $casos) {
    $pasta = ComConf $c.Mutar
    try {
        $r = Rodar $pasta
        if ($r.Codigo -eq 1 -and $r.Saida -match "(^|\n)$($c.Regra) ") { Write-Output "ok   $($c.Nome) -> $($c.Regra)" }
        else { $falhas++; Write-Output "FALHA $($c.Nome): esperado $($c.Regra), código $($r.Codigo)`n$($r.Saida)" }
    } finally { Remove-Item -Recurse -Force -LiteralPath $pasta }
}

Write-Output "Casos: $($casos.Count + 2), falhas: $falhas"
exit ([int]($falhas -gt 0))
