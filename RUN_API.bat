@echo off
setlocal
cd /d "%~dp0"
title Studing API
echo [API] Starting local server...
echo [API] Browser URL: http://localhost:5169
echo [API] Ping URL:    http://localhost:5169/api/ping
echo.
dotnet run --project studing.Api\studing.Api.csproj
if errorlevel 1 (
    echo.
    echo [API] Failed.
)
pause
