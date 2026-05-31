@echo off
setlocal
cd /d "%~dp0"
title Studing Client Test
echo [CLIENT] Starting console client test...
echo [CLIENT] Start RUN_API.bat first.
echo.
dotnet run --project studing.ClientTest\studing.ClientTest.csproj
if errorlevel 1 (
    echo.
    echo [CLIENT] Failed.
)
pause
