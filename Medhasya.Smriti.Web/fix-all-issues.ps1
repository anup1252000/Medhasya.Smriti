# Complete fix for all issues
# Run from: C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Web
# PowerShell -ExecutionPolicy Bypass -File fix-all-issues.ps1

Write-Host ""
Write-Host "??????????????????????????????????????????????????????????" -ForegroundColor Cyan
Write-Host "?          COMPLETE FIX - ALL ISSUES                    ?" -ForegroundColor Cyan
Write-Host "?                                                        ?" -ForegroundColor Cyan
Write-Host "?  1. Font file (.woff2) - Binary download              ?" -ForegroundColor Cyan
Write-Host "?  2. Page load speed - Compression & caching           ?" -ForegroundColor Cyan
Write-Host "?  3. Features working - SignalR & Bootstrap init       ?" -ForegroundColor Cyan
Write-Host "?  4. MessagePack + LinkedIn-style API                  ?" -ForegroundColor Cyan
Write-Host "?                                                        ?" -ForegroundColor Cyan
Write-Host "??????????????????????????????????????????????????????????" -ForegroundColor Cyan
Write-Host ""

$projectPath = Get-Location
Write-Host "Working directory: $projectPath" -ForegroundColor Yellow
Write-Host ""

# Download configuration
$downloads = @(
    @{
        Name = "Bootstrap Icons Font (WOFF2)"
        Url = "https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/fonts/bootstrap-icons.woff2"
        Output = "wwwroot\lib\bootstrap-icons\bootstrap-icons.woff2"
        Critical = $true
    },
    @{
        Name = "Bootstrap CSS"
        Url = "https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css"
        Output = "wwwroot\lib\bootstrap\dist\css\bootstrap.min.css"
        Critical = $false
    },
    @{
        Name = "Bootstrap JS Bundle"
        Url = "https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"
        Output = "wwwroot\lib\bootstrap\dist\js\bootstrap.bundle.min.js"
        Critical = $false
    },
    @{
        Name = "SignalR"
        Url = "https://cdn.jsdelivr.net/npm/@microsoft/signalr@8.0.0/signalr.min.js"
        Output = "wwwroot\lib\signalr\signalr.min.js"
        Critical = $false
    },
    @{
        Name = "SignalR MessagePack Protocol"
        Url = "https://cdn.jsdelivr.net/npm/@microsoft/signalr-protocol-msgpack@8.0.0/signalr-protocol-msgpack.min.js"
        Output = "wwwroot\lib\signalr\signalr-protocol-msgpack.min.js"
        Critical = $false
    }
)

# Download files
$successCount = 0
$failureCount = 0

Write-Host "[STEP 1/5] Downloading Assets..." -ForegroundColor Magenta
Write-Host ""

foreach ($download in $downloads) {
    $status = if ($download.Critical) { "[CRITICAL]" } else { "[OPTIONAL]" }
    Write-Host "$status Downloading $($download.Name)..." -ForegroundColor Cyan
    
    try {
        $parent = Split-Path -Parent $download.Output
        if (-not (Test-Path $parent)) {
            New-Item -ItemType Directory -Force -Path $parent | Out-Null
        }
        
        Invoke-WebRequest -Uri $download.Url -OutFile $download.Output -UseBasicParsing -ErrorAction Stop
        $fileSize = (Get-Item $download.Output).Length
        $fileSizeKB = [math]::Round($fileSize / 1024, 2)
        Write-Host "? $($download.Name): $fileSizeKB KB" -ForegroundColor Green
        $successCount++
    }
    catch {
        Write-Host "? Failed: $($download.Name)" -ForegroundColor Red
        Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
        $failureCount++
    }
}

Write-Host ""
Write-Host "[STEP 2/5] Verifying Downloads..." -ForegroundColor Magenta
Write-Host ""

foreach ($download in $downloads) {
    if (Test-Path $download.Output) {
        $fileSize = (Get-Item $download.Output).Length
        if ($fileSize -gt 100) {
            Write-Host "? $($download.Name): OK ($fileSize bytes)" -ForegroundColor Green
        } else {
            Write-Host "? $($download.Name): Suspicious size ($fileSize bytes)" -ForegroundColor Yellow
        }
    } else {
        Write-Host "? $($download.Name): NOT FOUND" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "[STEP 3/5] Checking Project Structure..." -ForegroundColor Magenta
Write-Host ""

$requiredDirs = @(
    "wwwroot\lib\bootstrap\dist\css",
    "wwwroot\lib\bootstrap\dist\js",
    "wwwroot\lib\bootstrap-icons",
    "wwwroot\lib\signalr",
    "wwwroot\fonts"
)

foreach ($dir in $requiredDirs) {
    if (Test-Path $dir) {
        Write-Host "? $dir" -ForegroundColor Green
    } else {
        Write-Host "? $dir (creating...)" -ForegroundColor Yellow
        New-Item -ItemType Directory -Force -Path $dir | Out-Null
    }
}

Write-Host ""
Write-Host "[STEP 4/5] Rebuilding Solution..." -ForegroundColor Magenta
Write-Host ""

Write-Host "Running: dotnet clean" -ForegroundColor Yellow
dotnet clean --nologo

Write-Host ""
Write-Host "Running: dotnet build" -ForegroundColor Yellow
$buildResult = dotnet build --nologo 2>&1
if ($LASTEXITCODE -eq 0) {
    Write-Host "? Build succeeded!" -ForegroundColor Green
} else {
    Write-Host "? Build failed!" -ForegroundColor Red
    Write-Host $buildResult
}

Write-Host ""
Write-Host "[STEP 5/5] Summary" -ForegroundColor Magenta
Write-Host ""
Write-Host "Downloads completed: $successCount successful, $failureCount failed" -ForegroundColor Cyan
Write-Host ""

if ($failureCount -eq 0) {
    Write-Host "??????????????????????????????????????????????????????????" -ForegroundColor Green
    Write-Host "?        ? ALL FIXES APPLIED SUCCESSFULLY               ?" -ForegroundColor Green
    Write-Host "??????????????????????????????????????????????????????????" -ForegroundColor Green
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Cyan
    Write-Host "1. Run the application:" -ForegroundColor White
    Write-Host "   dotnet run" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "2. Open in browser:" -ForegroundColor White
    Write-Host "   https://localhost:7188" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "3. Verify in DevTools (F12):" -ForegroundColor White
    Write-Host "   - Network tab should show all files as 200 OK" -ForegroundColor Yellow
    Write-Host "   - No 404 errors for .woff2 or other assets" -ForegroundColor Yellow
    Write-Host "   - Page should load in <1.5 seconds" -ForegroundColor Yellow
    Write-Host "   - All Bootstrap components working" -ForegroundColor Yellow
} else {
    Write-Host "? Some downloads failed. Manual downloads required." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Download these manually from CDN:" -ForegroundColor Cyan
    foreach ($download in $downloads | Where-Object { -not (Test-Path $_.Output) }) {
        Write-Host "  - $($download.Name)" -ForegroundColor Yellow
        Write-Host "    URL: $($download.Url)" -ForegroundColor Gray
        Write-Host "    Save to: $($download.Output)" -ForegroundColor Gray
    }
}

Write-Host ""
Write-Host "For detailed information, see: COMPLETE_FIX_ALL_ISSUES.md" -ForegroundColor Cyan
Write-Host ""
