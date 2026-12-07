@echo off
setlocal
set "shell=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
if exist "%ProgramFiles%\PowerShell\7\pwsh.exe" set "shell=%ProgramFiles%\PowerShell\7\pwsh.exe"
"%shell%" -NoProfile -File "%~dp0PocketLLM.ps1" -Family Qwen %*
if errorlevel 1 (
  echo Read README.md for setup and troubleshooting.
  if "%~1"=="" pause
  exit /b 1
)
exit /b 0
