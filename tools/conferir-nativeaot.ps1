# ADR-043: confere que a pasta publicada não depende do .NET instalado na estação.
# Falha se sobrar arquivo do runtime ou assembly gerenciado de um executável do Pizza, ou se o Worker não abrir.
param([Parameter(Mandatory = $true)][string] $Pasta)

$ErrorActionPreference = 'Stop'
$pasta = (Resolve-Path -LiteralPath $Pasta).Path
$problemas = @()

foreach ($proibido in 'coreclr.dll', 'hostfxr.dll', 'hostpolicy.dll', 'clrjit.dll', 'System.Private.CoreLib.dll') {
    if (Test-Path -LiteralPath (Join-Path $pasta $proibido)) { $problemas += "runtime do .NET no pacote: $proibido" }
}

foreach ($exe in Get-ChildItem -LiteralPath $pasta -Filter 'Pizza*.exe') {
    $nome = $exe.BaseName
    foreach ($sobra in "$nome.runtimeconfig.json", "$nome.deps.json", "$nome.dll") {
        if (Test-Path -LiteralPath (Join-Path $pasta $sobra)) { $problemas += "$($exe.Name) não é NativeAOT: existe $sobra" }
    }
}

# Sem argumentos o Worker liga o modo sem dump e devolve 2 (Program.InvalidArguments).
$worker = Join-Path $pasta 'Pizza.Worker.exe'
if (Test-Path -LiteralPath $worker) {
    $processo = Start-Process -FilePath $worker -PassThru -WindowStyle Hidden
    if (-not $processo.WaitForExit(30000)) { $processo.Kill(); $problemas += 'Pizza.Worker.exe não terminou em 30 s' }
    elseif ($processo.ExitCode -ne 2) { $problemas += "Pizza.Worker.exe sem argumentos devolveu $($processo.ExitCode), esperado 2" }
}

if ($problemas) {
    $problemas | ForEach-Object { Write-Error $_ -ErrorAction Continue }
    exit 1
}

Write-Host "NativeAOT conferido em $pasta"
