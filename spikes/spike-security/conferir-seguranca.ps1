# SPIKE-07: confere a configuração de segurança da casca Tauri v2 contra as regras do threat model
# (docs/handoffs/W01-CLAUDE-SECURITY-THREAT.md, §4). Não precisa de Rust nem do Tauri CLI.
# Saída: uma linha por violação, com o ID da regra; código 1 se houver violação.
param([string] $SrcTauri = (Join-Path $PSScriptRoot 'src-tauri'))

$ErrorActionPreference = 'Stop'
$violacoes = [System.Collections.Generic.List[string]]::new()
function Violar([string] $regra, [string] $texto) { $violacoes.Add("$regra $texto") }

$conf = Get-Content -Raw -LiteralPath (Join-Path $SrcTauri 'tauri.conf.json') | ConvertFrom-Json -AsHashtable
$app = $conf['app']
$seg = $app['security']

# T-CSP: política declarada, sem origem remota e sem execução dinâmica.
function Diretivas($csp) {
    $mapa = @{}
    if ($csp -is [string]) {
        foreach ($parte in $csp -split ';') {
            $t = $parte.Trim() -split '\s+', 2
            if ($t[0]) { $mapa[$t[0]] = if ($t.Count -gt 1) { $t[1] } else { '' } }
        }
    } elseif ($csp -is [System.Collections.IDictionary]) {
        foreach ($k in $csp.Keys) { $mapa[$k] = (@($csp[$k]) -join ' ') }
    }
    return $mapa
}

function ConferirCsp($csp, [string] $nome) {
    if ($null -eq $csp) { Violar 'R01' "$nome ausente: sem CSP o Tauri não injeta proteção"; return }
    $d = Diretivas $csp
    foreach ($obrigatoria in 'default-src', 'script-src', 'connect-src', 'object-src', 'base-uri', 'frame-ancestors') {
        if (-not $d.ContainsKey($obrigatoria)) { Violar 'R02' "$nome sem $obrigatoria" }
    }
    if ($d['default-src'] -and $d['default-src'] -notin "'none'", "'self'") { Violar 'R03' "$nome default-src deve ser 'none' ou 'self'" }
    foreach ($k in $d.Keys) {
        foreach ($fonte in ($d[$k] -split '\s+' | Where-Object { $_ })) {
            $ipc = $k -eq 'connect-src' -and $fonte -in 'ipc:', 'http://ipc.localhost'
            if (-not $ipc -and ($fonte -match '^(https?|wss?|ftp):' -or $fonte -match '^\*' -or $fonte -match '^[a-z0-9.-]+\.[a-z]{2,}' -or $fonte -match '^[a-z0-9.-]+:(\d+|\*)' -or $fonte -eq 'https:' -or $fonte -eq 'http:')) {
                Violar 'R04' "$nome $k permite origem remota: $fonte (SEC-50)"
            }
        }
    }
    # Sem script-src ou style-src, o navegador usa default-src: a regra vale para a política efetiva.
    $scripts = if ($d.ContainsKey('script-src')) { $d['script-src'] } else { $d['default-src'] }
    $estilos = if ($d.ContainsKey('style-src')) { $d['style-src'] } else { $d['default-src'] }
    foreach ($perigo in "'unsafe-eval'", "'unsafe-inline'", "'wasm-unsafe-eval'", 'data:', 'blob:') {
        if ($scripts -split '\s+' -contains $perigo) { Violar 'R05' "$nome scripts efetivos permitem $perigo" }
    }
    if ($estilos -split '\s+' -contains "'unsafe-inline'") { Violar 'R05' "$nome estilos efetivos permitem 'unsafe-inline'" }
    $conexoes = @($d['connect-src'] -split '\s+' | Where-Object { $_ })
    foreach ($c in $conexoes) { if ($c -notin 'ipc:', 'http://ipc.localhost') { Violar 'R06' "$nome connect-src só pode ter o IPC do Tauri: $c" } }
    foreach ($fechada in 'object-src', 'base-uri', 'frame-ancestors') {
        if ($d[$fechada] -and $d[$fechada] -ne "'none'") { Violar 'R07' "$nome $fechada deve ser 'none'" }
    }
}

ConferirCsp $seg['csp'] 'csp'
if ($null -ne $seg['devCsp']) { ConferirCsp $seg['devCsp'] 'devCsp' }

# Chave ausente vale o padrão do Tauri: false em dangerousDisableAssetCspModification e withGlobalTauri (seguro),
# false em freezePrototype (inseguro, por isso R09 exige true explícito).
if ($null -ne $seg['dangerousDisableAssetCspModification'] -and $seg['dangerousDisableAssetCspModification'] -ne $false) { Violar 'R08' 'dangerousDisableAssetCspModification precisa ser false' }
if ($seg['freezePrototype'] -ne $true) { Violar 'R09' 'freezePrototype precisa ser true (o padrão do Tauri é false)' }
if ($seg['assetProtocol'] -and $seg['assetProtocol']['enable'] -ne $false) { Violar 'R10' 'assetProtocol ligado: a WebView leria arquivos do usuário fora do Worker (SEC-20)' }
if ($null -ne $app['withGlobalTauri'] -and $app['withGlobalTauri'] -ne $false) { Violar 'R11' 'withGlobalTauri precisa ser false' }
foreach ($janela in @($app['windows'])) {
    if ($janela['dragDropEnabled'] -ne $false) { Violar 'R12' "janela $($janela['label']): dragDropEnabled entrega caminhos ao JavaScript (SEC-15); o drop é do núcleo Rust" }
    if ($janela['url'] -match '^(https?|wss?):') { Violar 'R04' "janela $($janela['label']) carrega URL remota" }
}
if ($conf['plugins'] -and $conf['plugins'].Count -gt 0) { Violar 'R13' "plugins configurados: $($conf['plugins'].Keys -join ', ')" }

# T-ACL: lista explícita de capabilities, sem conjuntos padrão nem plugins.
$lista = @($seg['capabilities'] | Where-Object { $null -ne $_ })
if ($lista.Count -eq 0) { Violar 'R14' 'app.security.capabilities vazio: o Tauri liga todos os arquivos de capabilities/' }

$permitidasCore = 'core:event:allow-listen', 'core:event:allow-unlisten', 'core:window:allow-start-dragging'
$permDir = Join-Path $SrcTauri 'permissions'
$permsApp = @{}
foreach ($toml in Get-ChildItem -LiteralPath $permDir -Filter *.toml -ErrorAction SilentlyContinue) {
    $atual = $null
    foreach ($linha in Get-Content -LiteralPath $toml.FullName) {
        if ($linha -match '^\s*identifier\s*=\s*"([^"]+)"') { $atual = $Matches[1]; $permsApp[$atual] = @() }
        elseif ($linha -match '^\s*commands\.allow\s*=\s*\[(.*)\]' -and $atual) { $permsApp[$atual] = @([regex]::Matches($Matches[1], '"([^"]+)"') | ForEach-Object { $_.Groups[1].Value }) }
        elseif ($linha -match '^\s*commands\.deny') { }
    }
}

foreach ($arquivo in Get-ChildItem -LiteralPath (Join-Path $SrcTauri 'capabilities') -Filter *.json) {
    $cap = Get-Content -Raw -LiteralPath $arquivo.FullName | ConvertFrom-Json -AsHashtable
    if ($cap['identifier'] -notin $lista) { Violar 'R14' "capability $($cap['identifier']) existe mas não está na lista explícita" }
    if ($cap.ContainsKey('remote')) { Violar 'R15' "capability $($cap['identifier']) concede IPC a URL remota" }
    foreach ($p in @($cap['permissions'])) {
        $id = if ($p -is [System.Collections.IDictionary]) { $p['identifier'] } else { $p }
        if ($id -match ':default$' -or $id -eq 'core:default') { Violar 'R16' "conjunto padrão $id é amplo demais" }
        elseif ($id -like 'core:*') { if ($id -notin $permitidasCore) { Violar 'R16' "permissão do núcleo fora da lista mínima: $id" } }
        elseif ($id -match ':') { Violar 'R17' "permissão de plugin $id (shell, fs, http, clipboard, global-shortcut e afins não entram)" }
        elseif (-not $permsApp.ContainsKey($id)) { Violar 'R18' "permissão de app sem definição em permissions/: $id" }
    }
}

# T-CMD: todo comando liberado está declarado no AppManifest, para nada ficar aberto por padrão.
$build = Get-Content -Raw -LiteralPath (Join-Path $SrcTauri 'build.rs')
$manifesto = @()
if ($build -match 'AppManifest::new\(\)\s*\.commands\(&\[([^\]]*)\]') { $manifesto = @([regex]::Matches($Matches[1], '"([^"]+)"') | ForEach-Object { $_.Groups[1].Value }) }
else { Violar 'R19' 'build.rs sem AppManifest::commands: todo comando registrado fica liberado a todas as janelas' }
foreach ($par in $permsApp.GetEnumerator()) {
    foreach ($c in $par.Value) { if ($c -notin $manifesto) { Violar 'R19' "comando $c da permissão $($par.Key) fora do AppManifest" } }
}

if ($violacoes.Count) { $violacoes | ForEach-Object { Write-Output $_ }; exit 1 }
Write-Output 'Configuração conforme: R01 a R19'
