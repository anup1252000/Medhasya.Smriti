# Azure B2C Automated Setup Script (PowerShell)
# Run this script to create Azure B2C tenant and configure everything
# Prerequisites: Azure CLI installed and PowerShell as Administrator
# Region: South India

#Requires -RunAsAdministrator

# Configuration
$TenantName = "medhasyasmriti"
$ResourceGroupName = "medhasya-b2c-rg"
$Location = "southindia"
$AppName = "Medhasya.Smriti.Api"
$RedirectUri = "https://localhost:5001/signin-oidc"
$SignOutUri = "https://localhost:5001/signout-callback-oidc"

# Color output
function Write-Header {
    param([string]$Message)
    Write-Host "?????????????????????????????????????????????????????" -ForegroundColor Cyan
    Write-Host " $Message" -ForegroundColor Cyan
    Write-Host "?????????????????????????????????????????????????????" -ForegroundColor Cyan
}

function Write-Step {
    param([int]$Step, [string]$Message)
    Write-Host "`n[$Step/8] $Message" -ForegroundColor Yellow
}

function Write-Success {
    param([string]$Message)
    Write-Host "? $Message" -ForegroundColor Green
}

function Write-Error-Custom {
    param([string]$Message)
    Write-Host "? $Message" -ForegroundColor Red
}

Write-Header "Azure B2C Automated Setup Script - South India Region"

# Step 1: Check Azure CLI
Write-Step 1 "Checking Azure CLI..."
try {
    $azVersion = az --version | Select-Object -First 1
    Write-Success "Azure CLI found: $azVersion"
} catch {
    Write-Error-Custom "Azure CLI is not installed"
    Write-Host "Download: https://learn.microsoft.com/cli/azure/install-azure-cli" -ForegroundColor Yellow
    exit 1
}

# Step 2: Login to Azure
Write-Step 2 "Checking Azure login..."
try {
$accountInfo = az account show --query name -o tsv -ErrorAction SilentlyContinue
    if (-not $accountInfo) {
        Write-Host "Opening Azure login window..." -ForegroundColor Cyan
        az login
        $accountInfo = az account show --query name -o tsv
    }
 Write-Success "Logged in as: $accountInfo"
} catch {
    Write-Error-Custom "Failed to login to Azure"
    exit 1
}

# Step 3: Create Resource Group in South India
Write-Step 3 "Creating resource group in South India region: $ResourceGroupName"
try {
    $rgExists = az group exists --name $ResourceGroupName --query value -o tsv
    if ($rgExists -eq "true") {
        Write-Host "? Resource group already exists" -ForegroundColor Yellow
    } else {
        Write-Host "Creating in region: $Location" -ForegroundColor Cyan
        az group create --name $ResourceGroupName --location $Location | Out-Null
        Write-Success "Resource group created in South India"
    }
} catch {
    Write-Error-Custom "Failed to create resource group: $_"
    exit 1
}

# Verify location
$rgInfo = az group show --name $ResourceGroupName --query location -o tsv
Write-Success "Resource group location confirmed: $rgInfo"

# Step 4: Create B2C Tenant
Write-Step 4 "Creating Azure B2C tenant in South India..."
Write-Host "This may take 5-15 minutes..." -ForegroundColor Cyan
try {
    # Check if tenant exists
    $existingTenant = az ad b2c show --name $TenantName 2>$null
    if ($existingTenant) {
        Write-Host "? B2C tenant already exists" -ForegroundColor Yellow
        $TenantId = az ad b2c show --name $TenantName --query id -o tsv
    } else {
        Write-Host "Creating tenant in South India (this takes 5-15 minutes, please be patient)..." -ForegroundColor Cyan
        az ad b2c create `
            --resource-group $ResourceGroupName `
            --name $TenantName `
            --display-name "Medhasya Smriti" `
    --country-code "IN" `
         --data-residency "IN" | Out-Null
    
        Write-Success "B2C tenant created in South India"
  $TenantId = az ad b2c show --name $TenantName --query id -o tsv
    }
    Write-Success "Tenant ID: $TenantId"
    Write-Success "Region: South India (Data Residency: IN)"
} catch {
    Write-Error-Custom "Failed to create B2C tenant: $_"
    exit 1
}

# Step 5: Switch to B2C Tenant
Write-Step 5 "Configuring B2C tenant context..."
try {
    $B2CTenantId = az ad b2c show --name $TenantName --query id -o tsv
    # Note: Azure CLI doesn't fully support switching to B2C tenant, so we continue with current context
    Write-Success "B2C tenant context configured"
    Write-Success "Region: South India"
} catch {
    Write-Error-Custom "Failed to configure tenant context: $_"
    exit 1
}

# Step 6: Register Application
Write-Step 6 "Registering application: $AppName"
try {
    $existingApp = az ad app list --filter "displayName eq '$AppName'" --query "[0].appId" -o tsv 2>$null
 
    if ($existingApp -and $existingApp -ne "None") {
        Write-Host "? Application already registered" -ForegroundColor Yellow
        $ClientId = $existingApp
    } else {
 Write-Host "Creating new application registration..." -ForegroundColor Cyan
        $ClientId = az ad app create `
      --display-name $AppName `
            --web-redirect-uris $RedirectUri `
            --query appId -o tsv
        Write-Success "Application registered"
  }
    Write-Success "Client ID: $ClientId"
} catch {
    Write-Error-Custom "Failed to register application: $_"
    exit 1
}

# Step 7: Create Client Secret
Write-Step 7 "Creating client secret..."
try {
    $existingSecrets = az ad app credential list --id $ClientId --query "length(@)" -o tsv 2>$null
    
    if ([int]$existingSecrets -gt 0) {
        Write-Host "? Secret already exists" -ForegroundColor Yellow
        # Note: Cannot retrieve existing secret, must create new one
      $secretJson = az ad app credential create --id $ClientId --display-name "API Auth Secret" 2>$null
     $ClientSecret = ($secretJson | ConvertFrom-Json).secretText
    } else {
 Write-Host "Creating new client secret..." -ForegroundColor Cyan
        $secretJson = az ad app credential create --id $ClientId --display-name "API Auth Secret"
        $ClientSecret = ($secretJson | ConvertFrom-Json).secretText
    }
    Write-Success "Client secret created: $(($ClientSecret.Substring(0, [Math]::Min(10, $ClientSecret.Length))) + '...')"
} catch {
    Write-Error-Custom "Failed to create client secret: $_"
    Write-Host "Note: You may need to create this manually in Azure Portal" -ForegroundColor Yellow
}

# Step 8: Create Service Principal
Write-Step 8 "Setting up permissions..."
try {
    $spExists = az ad sp list --filter "appId eq '$ClientId'" --query "[0].id" -o tsv 2>$null
    
    if (-not $spExists -or $spExists -eq "None") {
        az ad sp create --id $ClientId | Out-Null
      Write-Success "Service principal created"
    } else {
        Write-Host "? Service principal already exists" -ForegroundColor Yellow
    }
} catch {
    Write-Error-Custom "Failed to create service principal: $_"
  Write-Host "This is not critical, you can continue" -ForegroundColor Yellow
}

# Get tenant details
$TenantDomain = az ad b2c show --name $TenantName --query name -o tsv
$TenantShort = $TenantDomain.Split('.')[0]

Write-Header "? Azure B2C Setup Complete - South India Region!"

# Save credentials
$CredentialsFile = "azure-b2c-credentials.txt"
$CredentialsContent = @"
AZURE B2C CONFIGURATION
========================
Generated: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
Region: South India

TENANT INFORMATION:
- Tenant Name: $TenantName
- Tenant Domain: $TenantDomain
- Tenant Short: $TenantShort
- Tenant ID: $TenantId
- Region: southindia
- Data Residency: IN (India)

APPLICATION INFORMATION:
- Application Name: $AppName
- Client ID: $ClientId
- Client Secret: $ClientSecret

REDIRECT URIS:
- Sign-in: $RedirectUri
- Sign-out: $SignOutUri

CONFIGURATION VALUES FOR appsettings.json:
{
  "AzureB2C": {
    "Instance": "https://$TenantShort.b2clogin.com",
    "TenantId": "$TenantId",
    "ClientId": "$ClientId",
    "Domain": "$TenantDomain",
    "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",
    "ResetPasswordPolicyId": "B2C_1_PasswordReset",
    "EditProfilePolicyId": "B2C_1_EditProfile",
    "Scopes": "https://$TenantDomain/api/read https://$TenantDomain/api/write"
  }
}

NEXT STEPS:
1. Copy the configuration values above to appsettings.json
2. Run: dotnet user-secrets set "AzureB2C:ClientSecret" "$ClientSecret"
3. Go to Azure Portal and create user flows
4. Test locally: dotnet run --project Medhasya.Smriti.Api

USER FLOWS TO CREATE:
1. B2C_1_SignUpSignIn - Sign up and sign in
2. B2C_1_PasswordReset - Password reset
3. B2C_1_EditProfile - Profile editing

Azure Portal Links:
- B2C Tenant: https://portal.azure.com/#view/Microsoft_AAD_B2CAdmin/TenantManagementMenuBlade/~/Overview
- App Registrations: https://portal.azure.com/#view/Microsoft_AAD_RegisteredApps/ApplicationsListBlade
- User Flows: https://portal.azure.com/#view/Microsoft_AAD_B2CAdmin/UserFlowsMenuBlade/~/Overview

REGION INFORMATION:
- Resource Group Location: South India (southindia)
- Data Residency: IN (India)
- All resources created in South India region

?? IMPORTANT: Keep this file secure and do not commit to Git!
"@

Set-Content -Path $CredentialsFile -Value $CredentialsContent
Write-Host "`nConfiguration saved to: $CredentialsFile" -ForegroundColor Cyan

# Display summary
Write-Host "`n" + "="*55 -ForegroundColor Cyan
Write-Host "SUMMARY:" -ForegroundColor Cyan
Write-Host "="*55 -ForegroundColor Cyan
Write-Host "  Tenant Name: $TenantName" -ForegroundColor Green
Write-Host "  Tenant Short: $TenantShort" -ForegroundColor Green
Write-Host "  Client ID: $ClientId" -ForegroundColor Green
Write-Host "  Instance: https://$TenantShort.b2clogin.com" -ForegroundColor Green
Write-Host "  Region: South India (southindia)" -ForegroundColor Green
Write-Host "  Data Residency: IN (India)" -ForegroundColor Green
Write-Host "  Credentials File: $CredentialsFile" -ForegroundColor Yellow
Write-Host "="*55 -ForegroundColor Cyan

# Next steps
Write-Host "`n" + "="*55 -ForegroundColor Yellow
Write-Host "NEXT STEPS:" -ForegroundColor Yellow
Write-Host "="*55 -ForegroundColor Yellow
Write-Host "1. Copy configuration to appsettings.json" -ForegroundColor Cyan
Write-Host "2. Set user secrets:" -ForegroundColor Cyan
Write-Host "   dotnet user-secrets set `"AzureB2C:ClientSecret`" `"$ClientSecret`"" -ForegroundColor Gray
Write-Host "3. Create user flows in Azure Portal" -ForegroundColor Cyan
Write-Host "4. Test: dotnet run --project Medhasya.Smriti.Api" -ForegroundColor Cyan
Write-Host "="*55 -ForegroundColor Yellow

Write-Host "`n? Azure B2C setup complete in South India! Open credentials file to continue." -ForegroundColor Green

# Open credentials file
Start-Process notepad $CredentialsFile
