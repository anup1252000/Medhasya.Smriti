# PowerShell Script to Update Tenant ID in appsettings.json
# This script helps you fetch and update the Tenant ID

param(
    [string]$TenantId = $null,
    [string]$AppsettingsPath = "Medhasya.Smriti.Api/appsettings.json"
)

# Color output
function Write-Header {
    param([string]$Message)
  Write-Host "????????????????????????????????????????????" -ForegroundColor Cyan
    Write-Host " $Message" -ForegroundColor Cyan
    Write-Host "????????????????????????????????????????????" -ForegroundColor Cyan
}

function Write-Success {
    param([string]$Message)
    Write-Host "? $Message" -ForegroundColor Green
}

function Write-Error-Custom {
    param([string]$Message)
    Write-Host "? $Message" -ForegroundColor Red
}

function Write-Info {
    param([string]$Message)
    Write-Host "? $Message" -ForegroundColor Yellow
}

Write-Header "Update Tenant ID in appsettings.json"

# If TenantId not provided, try to fetch from Azure
if ([string]::IsNullOrEmpty($TenantId)) {
    Write-Info "Tenant ID not provided. Attempting to fetch from Azure..."
    
    try {
        # Check if Azure CLI is available
    $azCmd = Get-Command az -ErrorAction SilentlyContinue
        if ($null -eq $azCmd) {
            Write-Error-Custom "Azure CLI is not installed"
Write-Host "Install from: https://learn.microsoft.com/cli/azure/install-azure-cli"
 exit 1
        }
    
        Write-Info "Fetching Tenant ID from Azure..."
        $TenantId = az ad b2c show --name medhasyasmriti --query id -o tsv
      
        if ([string]::IsNullOrEmpty($TenantId)) {
            Write-Error-Custom "Failed to fetch Tenant ID from Azure"
            Write-Host "`nPossible solutions:"
  Write-Host "1. Make sure you're logged in: az login"
            Write-Host "2. Make sure B2C tenant exists: medhasyasmriti"
            Write-Host "3. Make sure you have permissions"
            exit 1
   }
     
    Write-Success "Successfully fetched Tenant ID: $TenantId"
    } catch {
        Write-Error-Custom "Error fetching from Azure: $_"
        exit 1
    }
} else {
    Write-Info "Using provided Tenant ID: $TenantId"
}

# Validate Tenant ID format (should be GUID)
if ($TenantId -notmatch '^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$') {
    Write-Error-Custom "Invalid Tenant ID format"
Write-Host "Expected format: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"
    Write-Host "Provided: $TenantId"
    exit 1
}

Write-Success "Tenant ID format is valid"

# Check if appsettings.json exists
if (-not (Test-Path $AppsettingsPath)) {
    Write-Error-Custom "File not found: $AppsettingsPath"
    exit 1
}

Write-Success "Found appsettings.json at: $AppsettingsPath"

# Read the file
try {
    $content = Get-Content $AppsettingsPath -Raw
    Write-Success "Read appsettings.json"
} catch {
    Write-Error-Custom "Failed to read appsettings.json: $_"
    exit 1
}

# Check if TenantId field exists
if ($content -notmatch '"TenantId"') {
    Write-Error-Custom "TenantId field not found in appsettings.json"
    exit 1
}

Write-Success "Found TenantId field in configuration"

# Replace the Tenant ID
$updatedContent = $content -replace '"TenantId":\s*"[^"]*"', "`"TenantId`": `"$TenantId`""

# Verify the replacement was made
if ($updatedContent -eq $content) {
    Write-Error-Custom "Failed to update Tenant ID"
    exit 1
}

Write-Success "Updated Tenant ID in memory"

# Write the updated content back
try {
    Set-Content $AppsettingsPath -Value $updatedContent
    Write-Success "Saved updated appsettings.json"
} catch {
    Write-Error-Custom "Failed to save appsettings.json: $_"
    exit 1
}

# Verify the update
try {
    $json = Get-Content $AppsettingsPath -Raw | ConvertFrom-Json
    $savedTenantId = $json.AzureB2C.TenantId
    
    if ($savedTenantId -eq $TenantId) {
        Write-Success "Verified: Tenant ID correctly saved"
    } else {
        Write-Error-Custom "Verification failed: Tenant ID mismatch"
 exit 1
    }
} catch {
    Write-Error-Custom "Failed to verify: $_"
    exit 1
}

# Final summary
Write-Host "`n" + "="*50 -ForegroundColor Cyan
Write-Host "SUMMARY" -ForegroundColor Cyan
Write-Host "="*50 -ForegroundColor Cyan
Write-Host "  File: $AppsettingsPath" -ForegroundColor Green
Write-Host "  Tenant ID: $TenantId" -ForegroundColor Green
Write-Host "  Status: ? Successfully Updated" -ForegroundColor Green
Write-Host "="*50 -ForegroundColor Cyan

Write-Host "`nNext steps:" -ForegroundColor Yellow
Write-Host "1. Create user flows in B2C portal (5 min)"
Write-Host "2. Create client secret (2 min)"
Write-Host "3. Set user secrets (1 min)"
Write-Host "4. Build & run (2 min)"
Write-Host "5. Test Swagger (2 min)"

Write-Success "`nTenant ID successfully updated! Ready for next steps."
