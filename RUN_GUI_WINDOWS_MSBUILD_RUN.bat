@echo off
setlocal
cd /d "%~dp0"
title Studing GUI Windows MSBuild Run

echo [GUI] Running MAUI Windows target through MSBuild Run target...
dotnet build -t:Run -f net10.0-windows10.0.19041.0 -p:WindowsPackageType=None studing.csproj
if errorlevel 1 (
    echo.
    echo [GUI] Failed.
)
pause
