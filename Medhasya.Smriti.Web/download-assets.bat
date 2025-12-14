@echo off
REM Download all asset files for Medhasya.Smriti.Web
REM Run this script from the Medhasya.Smriti.Web directory

echo.
echo ================================================
echo   Downloading Local Asset Files
echo   Bootstrap 5.3.0 - SignalR 8.0.0
echo ================================================
echo.

cd /d "%~dp0"

REM Create directories if they don't exist
if not exist "wwwroot\lib\bootstrap" mkdir "wwwroot\lib\bootstrap"
if not exist "wwwroot\lib\bootstrap-icons" mkdir "wwwroot\lib\bootstrap-icons"
if not exist "wwwroot\lib\signalr" mkdir "wwwroot\lib\signalr"
if not exist "wwwroot\fonts" mkdir "wwwroot\fonts"

echo Directories created/verified.
echo.

REM Check if curl is available
where curl >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: curl is not installed or not in PATH
    echo Please install curl from https://curl.se/windows/
    echo Or use PowerShell instead:
    echo.
    echo   powershell -ExecutionPolicy Bypass -File download-assets.ps1
    echo.
    pause
    exit /b 1
)

echo Starting downloads...
echo.

REM Bootstrap CSS
echo Downloading Bootstrap CSS (195 KB)...
curl -o "wwwroot\lib\bootstrap\bootstrap.min.css" ^
  "https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" ^
  --progress-bar
if %ERRORLEVEL% EQU 0 (
    echo ? Bootstrap CSS downloaded
) else (
    echo ? Failed to download Bootstrap CSS
)
echo.

REM Bootstrap JS
echo Downloading Bootstrap JS Bundle (85 KB)...
curl -o "wwwroot\lib\bootstrap\bootstrap.bundle.min.js" ^
  "https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js" ^
  --progress-bar
if %ERRORLEVEL% EQU 0 (
    echo ? Bootstrap JS downloaded
) else (
    echo ? Failed to download Bootstrap JS
)
echo.

REM Bootstrap Icons CSS
echo Downloading Bootstrap Icons CSS (15 KB)...
curl -o "wwwroot\lib\bootstrap-icons\bootstrap-icons.min.css" ^
  "https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/bootstrap-icons.css" ^
  --progress-bar
if %ERRORLEVEL% EQU 0 (
    echo ? Bootstrap Icons CSS downloaded
) else (
    echo ? Failed to download Bootstrap Icons CSS
)
echo.

REM Bootstrap Icons Font (WOFF2)
echo Downloading Bootstrap Icons Font (45 KB)...
curl -o "wwwroot\lib\bootstrap-icons\bootstrap-icons.woff2" ^
  "https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/fonts/bootstrap-icons.woff2" ^
  --progress-bar
if %ERRORLEVEL% EQU 0 (
    echo ? Bootstrap Icons Font downloaded
) else (
    echo ? Failed to download Bootstrap Icons Font
)
echo.

REM SignalR JS
echo Downloading SignalR JS (280 KB)...
curl -o "wwwroot\lib\signalr\signalr.min.js" ^
  "https://cdn.jsdelivr.net/npm/@microsoft/signalr@8.0.0/signalr.min.js" ^
  --progress-bar
if %ERRORLEVEL% EQU 0 (
    echo ? SignalR JS downloaded
) else (
    echo ? Failed to download SignalR JS
)
echo.

REM SignalR MessagePack Protocol
echo Downloading SignalR MessagePack Protocol (45 KB)...
curl -o "wwwroot\lib\signalr\signalr-protocol-msgpack.min.js" ^
  "https://cdn.jsdelivr.net/npm/@microsoft/signalr-protocol-msgpack@8.0.0/signalr-protocol-msgpack.min.js" ^
  --progress-bar
if %ERRORLEVEL% EQU 0 (
    echo ? SignalR MessagePack Protocol downloaded
) else (
    echo ? Failed to download SignalR MessagePack Protocol
)
echo.

REM Summary
echo.
echo ================================================
echo   Download Complete!
echo ================================================
echo.
echo Downloaded files are now in:
echo   - wwwroot\lib\bootstrap\
echo   - wwwroot\lib\bootstrap-icons\
echo   - wwwroot\lib\signalr\
echo.
echo Next steps:
echo   1. Rebuild the solution: dotnet clean && dotnet build
echo   2. Run the application: dotnet run
echo   3. Open browser and verify no 404 errors
echo   4. Check Network tab in DevTools (F12)
echo.
pause
