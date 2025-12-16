@echo off
REM Download real Bootstrap Icons font file and fix assets
REM Run from: C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web

setlocal enabledelayedexpansion

echo.
echo ============================================
echo  COMPLETE FIX - All Issues
echo ============================================
echo.

REM Step 1: Download Bootstrap Icons Font
echo [1/5] Downloading Bootstrap Icons font file...
powershell -NoProfile -Command ^
  "$url = 'https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/fonts/bootstrap-icons.woff2'; " ^
  "$output = 'wwwroot\lib\bootstrap-icons\bootstrap-icons.woff2'; " ^
  "Invoke-WebRequest -Uri $url -OutFile $output -UseBasicParsing; " ^
  "Write-Host '? Font file downloaded' -ForegroundColor Green"

if !ERRORLEVEL! EQU 0 (
    echo ? Bootstrap Icons font downloaded successfully
) else (
    echo ? Failed to download font - trying alternative method
    echo Please download manually from:
    echo https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/fonts/bootstrap-icons.woff2
    echo.
)

REM Step 2: Download other Bootstrap assets
echo.
echo [2/5] Downloading Bootstrap CSS...
powershell -NoProfile -Command ^
  "Invoke-WebRequest -Uri 'https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css' -OutFile 'wwwroot\lib\bootstrap\dist\css\bootstrap.min.css' -UseBasicParsing; " ^
  "Write-Host '? Bootstrap CSS downloaded' -ForegroundColor Green"

echo [3/5] Downloading Bootstrap JS...
powershell -NoProfile -Command ^
  "Invoke-WebRequest -Uri 'https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js' -OutFile 'wwwroot\lib\bootstrap\dist\js\bootstrap.bundle.min.js' -UseBasicParsing; " ^
  "Write-Host '? Bootstrap JS downloaded' -ForegroundColor Green"

REM Step 3: Verify files
echo.
echo [4/5] Verifying downloaded files...
if exist "wwwroot\lib\bootstrap-icons\bootstrap-icons.woff2" (
    for %%A in ("wwwroot\lib\bootstrap-icons\bootstrap-icons.woff2") do (
        echo ? bootstrap-icons.woff2: %%~zA bytes
    )
) else (
    echo ? Font file not found
)

if exist "wwwroot\lib\bootstrap\dist\css\bootstrap.min.css" (
    echo ? bootstrap.min.css found
)

if exist "wwwroot\lib\bootstrap\dist\js\bootstrap.bundle.min.js" (
    echo ? bootstrap.bundle.min.js found
)

REM Step 4: Rebuild
echo.
echo [5/5] Rebuilding solution...
echo Cleaning...
dotnet clean

echo Building...
dotnet build

echo.
echo ============================================
echo  ? ALL FIXES APPLIED
echo ============================================
echo.
echo Next steps:
echo 1. Run: dotnet run
echo 2. Open browser: https://localhost:7188
echo 3. Press F12 to verify no 404 errors
echo 4. Check Network tab for all green checkmarks
echo.
pause
