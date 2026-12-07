param([ValidateSet('Any','LFM','Qwen')][string]$Family='Any',[switch]$Check,[switch]$NoBrowser)
$ErrorActionPreference='Stop'
function Get-Port {
    $listener=[Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,0)
    try { $listener.Start(); $listener.LocalEndpoint.Port } finally { $listener.Stop() }
}
function Find-Models($directory) {
    $pattern=@{Any='*.gguf';LFM='LFM2.5-8B-A1B*.gguf';Qwen='Qwen3.5-9B*.gguf'}[$Family]
    Get-ChildItem -LiteralPath $directory -File -Recurse -Filter $pattern |
        Where-Object { $_.Name -notmatch '^(mmproj|imatrix)|-\d{5}-of-\d{5}\.gguf$' } |
        Sort-Object FullName
}
$server=$null
try {
    Write-Host "PocketLLM 0.2.0 | Windows CPU | $Family" -ForegroundColor Cyan
    $dir=Join-Path $PSScriptRoot 'Models'
    $exe=Join-Path $PSScriptRoot 'Portable\llama-server.exe'
    if (!(Test-Path -LiteralPath $dir -PathType Container)) { throw 'Create a Models folder beside PocketLLM.bat.' }
    $models=@(Find-Models $dir)
    if (!$models.Count) { throw "No $Family model found. Copy a single-file text GGUF into Models and try PocketLLM.bat." }
    for ($i=0;$i -lt $models.Count;$i++) {
        Write-Host ('[{0}] {1} ({2:N2} GiB)' -f ($i+1),$models[$i].FullName.Substring($dir.Length+1),($models[$i].Length/1GB))
    }
    $port=Get-Port
    if ($Check) { Write-Host "Found $($models.Count) model(s). Selected port $port. Discovery only."; exit 0 }
    if (!(Test-Path -LiteralPath $exe -PathType Leaf)) { throw 'Extract the llama.cpp Windows CPU ZIP into Portable. See README.md.' }
    $choice=1
    if ($models.Count -gt 1) {
        do {
            $inputText=Read-Host 'Choose a number or Q to quit'
            if ($inputText -eq 'q') { exit 0 }
        } until ([int]::TryParse($inputText,[ref]$choice) -and $choice -ge 1 -and $choice -le $models.Count)
    }
    $model=$models[$choice-1]
    $stream=$model.OpenRead()
    try { $magic=New-Object byte[] 4; $null=$stream.Read($magic,0,4) } finally { $stream.Dispose() }
    if ([Text.Encoding]::ASCII.GetString($magic) -ne 'GGUF') { throw 'Invalid GGUF header. Check that your download finished.' }
    $port=Get-Port
    $url="http://127.0.0.1:$port"
    $threads=[Math]::Max(1,[Math]::Min(4,[Environment]::ProcessorCount))
    $options=@('-m',('"'+$model.FullName+'"'),'-c','4096','-t',$threads,'--offline','--host','127.0.0.1','--port',$port,'--cors-origins',$url)
    Write-Host "Loading $($model.Name). Keep this window open. Use Ctrl+C to stop."
    $server=Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) -ArgumentList $options -NoNewWindow -PassThru
    $deadline=(Get-Date).AddMinutes(5)
    while (!$server.HasExited) {
        $ready=$false
        try { $ready=(Invoke-WebRequest -UseBasicParsing -Uri "$url/health" -TimeoutSec 2).StatusCode -eq 200 } catch {}
        if ($ready -and !$server.HasExited) {
            Write-Host "Chat ready at $url" -ForegroundColor Green
            if (!$NoBrowser) { try { Start-Process $url } catch { Write-Warning "Open $url manually." } }
            break
        }
        if ((Get-Date) -gt $deadline) { Write-Warning "Still loading. Open $url manually when ready."; break }
        Start-Sleep -Milliseconds 750
    }
    while (!$server.HasExited) { Start-Sleep -Milliseconds 500 }
    if ($server.ExitCode -ne 0) { throw "Server exited ($($server.ExitCode)). Check the runtime build, RAM and model. See the server output above." }
} catch { Write-Host $_.Exception.Message -ForegroundColor Red; exit 1 }
finally { if ($server -and !$server.HasExited) { $server.Kill(); $server.WaitForExit() } }
