@echo off
cd /d "%~dp0"
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /out:PocketLLM.exe /r:System.Windows.Forms.dll /r:Microsoft.CSharp.dll /r:System.Drawing.dll /r:System.Management.dll /r:System.IO.Compression.FileSystem.dll /r:System.Web.Extensions.dll src\*.cs
exit /b %errorlevel%
