@echo off
setlocal
cd /d "%~dp0"
title Studing API and GUI

echo [ALL] Starting API in a separate window...
start "Studing API" cmd /k "cd /d %CD% && dotnet run --project studing.Api\studing.Api.csproj"

echo [ALL] Waiting for API ping...
powershell -NoProfile -ExecutionPolicy Bypass -Command "$ok=$false; for($i=0; $i -lt 30; $i++){ try { Invoke-WebRequest -Uri 'http://localhost:5169/api/ping' -UseBasicParsing -TimeoutSec 1 | Out-Null; $ok=$true; break } catch { Start-Sleep -Seconds 1 } }; if($ok){ exit 0 } else { exit 1 }"
if errorlevel 1 (
    echo [ALL] API did not answer in time. GUI will still start and use local DB if needed.
) else (
    echo [ALL] API is online.
)

echo [ALL] Starting GUI...
call RUN_GUI_WINDOWS.bat
