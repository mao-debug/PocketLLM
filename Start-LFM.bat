@echo off
setlocal
cd /d "%~dp0"
set "model="
if not exist "Models\" goto missing
for /r "Models" %%F in (LFM2.5-8B-A1B*Q4_K_M*.gguf) do if exist "%%F" set "model=%%F"
if not defined model goto missing
if /i "%~1"=="check" echo Found "%model%"
if /i "%~1"=="check" exit /b 0
set "AI_PORT="
for /f %%P in ('powershell.exe -NoProfile -Command "$s=[Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,0);$s.Start();$s.LocalEndpoint.Port;$s.Stop()"') do set "AI_PORT=%%P"
if not defined AI_PORT (
 echo Could not select a local port.
 goto fail
)
if /i "%~1"=="portcheck" echo Selected %AI_PORT%
if /i "%~1"=="portcheck" exit /b 0
if not exist "Portable\llama-server.exe" (
 echo Missing Portable\llama-server.exe. Check the extracted runtime folder.
 goto fail
)
echo Loading "%model%"
echo Leave this window open. Press Ctrl+C to stop before ejecting.
echo If needed open http://127.0.0.1:%AI_PORT% after loading.
start "" /b powershell.exe -NoProfile -Command "for($i=0;$i -lt 120;$i++){try{if((Invoke-WebRequest -UseBasicParsing -TimeoutSec 2 'http://127.0.0.1:%AI_PORT%/health').StatusCode -eq 200){Start-Process 'http://127.0.0.1:%AI_PORT%';break}}catch{};Start-Sleep 2}"
"Portable\llama-server.exe" -m "%model%" -c 4096 -t 4 --host 127.0.0.1 --port %AI_PORT%
if errorlevel 1 goto fail
exit /b 0
:missing
echo Could not find LFM2.5-8B-A1B Q4_K_M GGUF under Models. Put this launcher beside Models and Portable.
:fail
pause
exit /b 1
