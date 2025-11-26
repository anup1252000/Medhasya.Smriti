# PowerShell Script to Interactively Update Tenant ID
# If Azure CLI B2C command fails, this prompts for manual entry

param(
    [string]$TenantId = $null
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

# If TenantId not provided, ask user for it
if ([string]::IsNullOrEmpty($TenantId)) {
    Write-Info "Please provide your Azure B2C Tenant ID"
    Write-Host "`nTo get your Tenant ID:" -ForegroundColor Cyan
    Write-Host "1. Go to: https://portal.azure.com"
    Write-Host "2. Search for: Azure AD B2C"
    Write-Host "3. Click your tenant: medhasyasmriti"
    Write-Host "4. Settings ? Properties"
    Write-Host "5. Copy the Tenant ID value`n"
    
    $TenantId = Read-Host "Enter your Tenant ID"
    Write-Host ""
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
$AppsettingsPath = "Medhasya.Smriti.Api/appsettings.json"

if (-not (Test-Path $AppsettingsPath)) {
    Write-Error-Custom "File not found: $AppsettingsPath"
    Write-Host "Make sure you're in the project root directory"
    exit 1
}

Write-Success "Found appsettings.json"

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

Write-Success "Found TenantId field"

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
Write-Host "1. Build the project: dotnet build"
Write-Host "2. Create user flows in B2C portal (5 min)"
Write-Host "3. Create client secret (2 min)"
Write-Host "4. Set user secrets (1 min)"
Write-Host "5. Run & test (2 min)"

Write-Success "`nTenant ID successfully updated! Ready for next steps."
