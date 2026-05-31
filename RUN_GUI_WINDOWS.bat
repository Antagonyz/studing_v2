@echo off
setlocal
cd /d "%~dp0"
title Studing GUI Windows

echo [GUI] Restore main MAUI project...
dotnet restore studing.csproj
if errorlevel 1 goto fail

echo.
echo [GUI] Build Windows target...
dotnet build studing.csproj -f net10.0-windows10.0.19041.0 -p:WindowsPackageType=None
if errorlevel 1 goto fail

echo.
echo [GUI] Starting app...
set "APP1=%CD%\bin\Debug\net10.0-windows10.0.19041.0\win-x64\studing.exe"
set "APP2=%CD%\bin\Debug\net10.0-windows10.0.19041.0\studing.exe"

if exist "%APP1%" (
    start "" "%APP1%"
    goto done
)

if exist "%APP2%" (
    start "" "%APP2%"
    goto done
)

echo [ERROR] studing.exe was not found after build.
echo Checked:
echo %APP1%
echo %APP2%
goto fail

:fail
echo.
echo [GUI] Failed.
pause
exit /b 1

:done
echo [GUI] Started.
pause
exit /b 0
