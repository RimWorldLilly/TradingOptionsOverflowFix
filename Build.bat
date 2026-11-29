@echo off
setlocal
cd /d "%~dp0"

where dotnet >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK 10 is required to build Trading Options Overflow Fix.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

if not exist "%~dp0Source\TradingOptionsOverflowFix.csproj" (
    echo ERROR: Source project was not found.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

dotnet build "%~dp0Source\TradingOptionsOverflowFix.csproj" --configuration Release --nologo
set "BUILD_EXIT_CODE=%ERRORLEVEL%"

if "%BUILD_EXIT_CODE%"=="0" (
    echo.
    echo Build succeeded: "%~dp0Assemblies\TradingOptionsOverflowFix.dll"
)

:finish
if not "%BUILD_EXIT_CODE%"=="0" echo Build failed with exit code %BUILD_EXIT_CODE%.
if /I not "%~1"=="/nopause" pause
exit /b %BUILD_EXIT_CODE%
