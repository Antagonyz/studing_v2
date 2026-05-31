@echo off
setlocal
cd /d "%~dp0"
echo [CLEAN] Removing bin/obj folders...
for %%D in ("bin" "obj" "studing.Api\bin" "studing.Api\obj" "studing.ClientTest\bin" "studing.ClientTest\obj") do (
    if exist "%%~D" (
        echo Removing %%~D
        rmdir /s /q "%%~D"
    )
)
echo [CLEAN] Done.
pause
