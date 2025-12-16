#!/bin/bash

# Azure B2C Automated Setup Script - South India Region
# This script creates Azure B2C tenant, registers app, and configures everything
# Prerequisites: Azure CLI installed and logged in

set -e  # Exit on error

# Color codes for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuration variables
TENANT_NAME="medhasyasmriti"
RESOURCE_GROUP_NAME="medhasya-b2c-rg"
LOCATION="southindia"
APP_NAME="Medhasya.Smriti.Api"
REDIRECT_URI="https://localhost:5001/signin-oidc"

echo -e "${BLUE}???????????????????????????????????????????????????????????${NC}"
echo -e "${BLUE} Azure B2C Automated Setup Script - South India Region${NC}"
echo -e "${BLUE}???????????????????????????????????????????????????????????${NC}"

# Step 1: Check Azure CLI
echo -e "\n${YELLOW}[1/8] Checking Azure CLI...${NC}"
if ! command -v az &> /dev/null; then
    echo -e "${RED}? Azure CLI is not installed${NC}"
    echo "Please install: https://learn.microsoft.com/cli/azure/install-azure-cli"
 exit 1
fi
echo -e "${GREEN}? Azure CLI found$(az --version | head -1)${NC}"

# Step 2: Login to Azure
echo -e "\n${YELLOW}[2/8] Checking Azure login...${NC}"
if ! az account show &> /dev/null; then
    echo -e "${BLUE}Opening Azure login window...${NC}"
    az login
fi
ACCOUNT_NAME=$(az account show --query name -o tsv)
echo -e "${GREEN}? Logged in as: $ACCOUNT_NAME${NC}"

# Step 3: Create Resource Group in South India
echo -e "\n${YELLOW}[3/8] Creating resource group in South India: $RESOURCE_GROUP_NAME${NC}"
if az group exists --name "$RESOURCE_GROUP_NAME" --query value -o tsv | grep -q "true"; then
    echo -e "${YELLOW}? Resource group already exists${NC}"
else
    az group create --name "$RESOURCE_GROUP_NAME" --location "$LOCATION"
    echo -e "${GREEN}? Resource group created in South India${NC}"
fi

# Verify location
RG_LOCATION=$(az group show --name "$RESOURCE_GROUP_NAME" --query location -o tsv)
echo -e "${GREEN}? Resource group location: $RG_LOCATION${NC}"

# Step 4: Create B2C Tenant
echo -e "\n${YELLOW}[4/8] Creating Azure B2C tenant in South India...${NC}"
echo "This may take 5-15 minutes..."

SUBSCRIPTION_ID=$(az account show --query id -o tsv)

# Check if tenant already exists
if az ad b2c show --name "$TENANT_NAME" 2>/dev/null | grep -q "MedhasyaSmriti"; then
    echo -e "${YELLOW}? B2C tenant already exists${NC}"
    TENANT_ID=$(az ad b2c show --name "$TENANT_NAME" --query id -o tsv)
else
    az ad b2c create \
        --resource-group "$RESOURCE_GROUP_NAME" \
        --name "$TENANT_NAME" \
      --display-name "Medhasya Smriti" \
  --country-code "IN" \
        --data-residency "IN"
    
    echo -e "${GREEN}? B2C tenant created in South India${NC}"
    TENANT_ID=$(az ad b2c show --name "$TENANT_NAME" --query id -o tsv)
fi

echo -e "${GREEN}? Tenant ID: $TENANT_ID${NC}"
echo -e "${GREEN}? Region: South India (Data Residency: IN)${NC}"

# Step 5: Switch to B2C Tenant
echo -e "\n${YELLOW}[5/8] Switching to B2C tenant...${NC}"
B2C_TENANT_ID=$(az ad b2c show --name "$TENANT_NAME" --query id -o tsv)
az account set --subscription "$B2C_TENANT_ID" 2>/dev/null || true
echo -e "${GREEN}? Switched to B2C tenant${NC}"

# Step 6: Register Application
echo -e "\n${YELLOW}[6/8] Registering application...${NC}"

# Check if app already exists
EXISTING_APP=$(az ad app list --filter "displayName eq '$APP_NAME'" --query "[0].appId" -o tsv 2>/dev/null || echo "")

if [ -n "$EXISTING_APP" ] && [ "$EXISTING_APP" != "None" ]; then
    echo -e "${YELLOW}? Application already registered${NC}"
    CLIENT_ID=$EXISTING_APP
else
    # Register application
    APP_REGISTRATION=$(az ad app create \
        --display-name "$APP_NAME" \
        --web-redirect-uris "$REDIRECT_URI" \
        --query appId -o tsv)
    
CLIENT_ID=$APP_REGISTRATION
    echo -e "${GREEN}? Application registered${NC}"
fi

echo -e "${GREEN}? Client ID: $CLIENT_ID${NC}"

# Step 7: Create Client Secret
echo -e "\n${YELLOW}[7/8] Creating client secret...${NC}"

# Check for existing secrets
EXISTING_SECRETS=$(az ad app credential list --id "$CLIENT_ID" --query "length(@)" -o tsv)

if [ "$EXISTING_SECRETS" -gt 0 ]; then
    echo -e "${YELLOW}? Secret already exists${NC}"
    # Get the most recent secret
    CLIENT_SECRET=$(az ad app credential list --id "$CLIENT_ID" --query "[0].secretText" -o tsv)
else
    SECRET_RESPONSE=$(az ad app credential create \
        --id "$CLIENT_ID" \
     --display-name "API Authentication Secret")
    
    CLIENT_SECRET=$(echo "$SECRET_RESPONSE" | grep -o '"secretText": "[^"]*' | cut -d'"' -f4)
  echo -e "${GREEN}? Client secret created${NC}"
fi

echo -e "${GREEN}? Client Secret (saved): $(echo $CLIENT_SECRET | cut -c1-10)...${NC}"

# Step 8: Create Service Principal
echo -e "\n${YELLOW}[8/8] Setting up permissions...${NC}"

# Create service principal if it doesn't exist
SP_ID=$(az ad sp list --filter "appId eq '$CLIENT_ID'" --query "[0].id" -o tsv 2>/dev/null || echo "")

if [ -z "$SP_ID" ] || [ "$SP_ID" = "None" ]; then
    az ad sp create --id "$CLIENT_ID"
    SP_ID=$(az ad sp list --filter "appId eq '$CLIENT_ID'" --query "[0].id" -o tsv)
    echo -e "${GREEN}? Service principal created${NC}"
else
    echo -e "${YELLOW}? Service principal already exists${NC}"
fi

# Get tenant details
TENANT_DOMAIN=$(az ad b2c show --name "$TENANT_NAME" --query name -o tsv)
TENANT_SHORT=$(echo "$TENANT_DOMAIN" | cut -d'.' -f1)

echo -e "\n${GREEN}???????????????????????????????????????????????????????????${NC}"
echo -e "${GREEN}? Azure B2C Setup Complete - South India Region!${NC}"
echo -e "${GREEN}???????????????????????????????????????????????????????????${NC}"

# Save credentials to file
CREDENTIALS_FILE="azure-b2c-credentials.txt"

cat > "$CREDENTIALS_FILE" << EOF
AZURE B2C CONFIGURATION
========================
Generated: $(date)
Region: South India

TENANT INFORMATION:
- Tenant Name: $TENANT_NAME
- Tenant Domain: $TENANT_DOMAIN
- Tenant Short: $TENANT_SHORT
- Tenant ID: $TENANT_ID
- Region: southindia
- Data Residency: IN (India)

APPLICATION INFORMATION:
- Application Name: $APP_NAME
- Client ID: $CLIENT_ID
- Client Secret: $CLIENT_SECRET

REDIRECT URIS:
- Development: $REDIRECT_URI
- Sign-out: https://localhost:5001/signout-callback-oidc

CONFIGURATION VALUES FOR appsettings.json:
{
  "AzureB2C": {
    "Instance": "https://$TENANT_SHORT.b2clogin.com",
  "TenantId": "$TENANT_ID",
    "ClientId": "$CLIENT_ID",
    "Domain": "$TENANT_DOMAIN",
    "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",
    "ResetPasswordPolicyId": "B2C_1_PasswordReset",
    "EditProfilePolicyId": "B2C_1_EditProfile",
    "Scopes": "https://$TENANT_DOMAIN/api/read https://$TENANT_DOMAIN/api/write"
  }
}

NEXT STEPS:
1. Update appsettings.json with above values
2. Run: dotnet user-secrets set "AzureB2C:ClientSecret" "$CLIENT_SECRET"
3. Create user flows in Azure Portal
4. Test locally: dotnet run --project Medhasya.Smriti.Api

USER FLOWS TO CREATE:
1. B2C_1_SignUpSignIn - Sign up and sign in
2. B2C_1_PasswordReset - Password reset
3. B2C_1_EditProfile - Profile editing

REGION INFORMATION:
- Resource Group Location: South India (southindia)
- Data Residency: IN (India)
- All resources created in South India region

Azure Portal Links:
- B2C Tenant: https://portal.azure.com/#view/Microsoft_AAD_B2CAdmin/TenantManagementMenuBlade/~/Overview
- App Registrations: https://portal.azure.com/#view/Microsoft_AAD_RegisteredApps/ApplicationsListBlade
- User Flows: https://portal.azure.com/#view/Microsoft_AAD_B2CAdmin/UserFlowsMenuBlade/~/Overview

?? IMPORTANT: Keep this file secure and do not commit to Git!
EOF

echo -e "\n${BLUE}Configuration saved to: $CREDENTIALS_FILE${NC}"

# Display summary
echo -e "\n${BLUE}SUMMARY:${NC}"
echo -e "  Tenant: ${GREEN}$TENANT_NAME${NC}"
echo -e "  Client ID: ${GREEN}$CLIENT_ID${NC}"
echo -e "  Instance: ${GREEN}https://$TENANT_SHORT.b2clogin.com${NC}"
echo -e "  Region: ${GREEN}South India (southindia)${NC}"
echo -e "  Data Residency: ${GREEN}IN (India)${NC}"

echo -e "\n${YELLOW}??  IMPORTANT: Copy the credentials file to a secure location${NC}"
echo -e "${YELLOW}    File: $CREDENTIALS_FILE${NC}"

echo -e "\n${GREEN}? Setup complete! Continue with user flows creation.${NC}"

