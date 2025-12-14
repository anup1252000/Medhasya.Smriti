# Download Asset Files for Local Hosting
# Run this PowerShell script from the Medhasya.Smriti.Web directory

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "   Downloading Local Asset Files" -ForegroundColor Cyan
Write-Host "   Bootstrap 5.3.0 - SignalR 8.0.0" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Set location to script directory
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

# Create directories
New-Item -ItemType Directory -Force -Path "wwwroot/lib/bootstrap" | Out-Null
New-Item -ItemType Directory -Force -Path "wwwroot/lib/bootstrap-icons" | Out-Null
New-Item -ItemType Directory -Force -Path "wwwroot/lib/signalr" | Out-Null
New-Item -ItemType Directory -Force -Path "wwwroot/fonts" | Out-Null

Write-Host "Directories created/verified." -ForegroundColor Green
Write-Host ""

# Define files to download
$downloads = @(
    @{
        Name = "Bootstrap CSS"
        Url = "https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css"
        Output = "wwwroot/lib/bootstrap/bootstrap.min.css"
        Size = "195 KB"
    },
    @{
        Name = "Bootstrap JS Bundle"
        Url = "https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"
        Output = "wwwroot/lib/bootstrap/bootstrap.bundle.min.js"
        Size = "85 KB"
    },
    @{
        Name = "Bootstrap Icons CSS"
        Url = "https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/bootstrap-icons.css"
        Output = "wwwroot/lib/bootstrap-icons/bootstrap-icons.min.css"
        Size = "15 KB"
    },
    @{
        Name = "Bootstrap Icons Font"
        Url = "https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.0/font/fonts/bootstrap-icons.woff2"
        Output = "wwwroot/lib/bootstrap-icons/bootstrap-icons.woff2"
        Size = "45 KB"
    },
    @{
        Name = "SignalR JS"
        Url = "https://cdn.jsdelivr.net/npm/@microsoft/signalr@8.0.0/signalr.min.js"
        Output = "wwwroot/lib/signalr/signalr.min.js"
        Size = "280 KB"
    },
    @{
        Name = "SignalR MessagePack Protocol"
        Url = "https://cdn.jsdelivr.net/npm/@microsoft/signalr-protocol-msgpack@8.0.0/signalr-protocol-msgpack.min.js"
        Output = "wwwroot/lib/signalr/signalr-protocol-msgpack.min.js"
        Size = "45 KB"
    }
)

# Download files
$successCount = 0
$failureCount = 0

foreach ($download in $downloads) {
    Write-Host "Downloading $($download.Name) ($($download.Size))..." -ForegroundColor Yellow
    try {
        Invoke-WebRequest -Uri $download.Url -OutFile $download.Output -ErrorAction Stop -UseBasicParsing
        Write-Host "? Downloaded: $($download.Output)" -ForegroundColor Green
        $successCount++
    }
    catch {
        Write-Host "? Failed: $($download.Name)" -ForegroundColor Red
        Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Red
        $failureCount++
    }
    Write-Host ""
}

# Summary
Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "   Download Summary" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "Successfully downloaded: $successCount files" -ForegroundColor Green
if ($failureCount -gt 0) {
    Write-Host "Failed: $failureCount files" -ForegroundColor Red
}
Write-Host ""
Write-Host "Files are now in:" -ForegroundColor Cyan
Write-Host "  - wwwroot/lib/bootstrap/" -ForegroundColor White
Write-Host "  - wwwroot/lib/bootstrap-icons/" -ForegroundColor White
Write-Host "  - wwwroot/lib/signalr/" -ForegroundColor White
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "  1. Rebuild: dotnet clean && dotnet build" -ForegroundColor White
Write-Host "  2. Run: dotnet run" -ForegroundColor White
Write-Host "  3. Check browser DevTools (F12) for 404 errors" -ForegroundColor White
Write-Host ""
