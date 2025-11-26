# ?? Azure B2C Account Creation & Configuration Guide

**Status**: Step-by-Step Setup Guide  
**Date**: 2025-11-25  
**Target**: Medhasya.Smriti Application  
**Framework**: .NET 9  

---

## Table of Contents

1. [Prerequisites](#prerequisites)
2. [Azure B2C Tenant Creation](#azure-b2c-tenant-creation)
3. [Application Registration](#application-registration)
4. [User Flows Setup](#user-flows-setup)
5. [API Permissions Configuration](#api-permissions-configuration)
6. [Configuration Files Setup](#configuration-files-setup)
7. [Local Testing](#local-testing)
8. [Troubleshooting](#troubleshooting)

---

## Prerequisites

### Requirements

- ? Azure Subscription (with billing enabled)
  - [Create Free Account](https://azure.microsoft.com/free/)
  - Or use existing subscription
- ? Administrator access to Azure subscription
- ? Azure CLI installed
  - [Download Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli)
- ? .NET 9 SDK installed
- ? Visual Studio or VS Code

### Verify Prerequisites

```bash
# Check Azure CLI
az --version

# Check .NET SDK
dotnet --version

# Check Git
git --version
```

---

## Azure B2C Tenant Creation

### Step 1: Create Resource Group (Optional but Recommended)

```bash
# Login to Azure
az login

# Create resource group
az group create \
  --name medhasya-b2c-rg \
  --location eastus

# List your locations
az account list-locations -o table
```

### Step 2: Create Azure B2C Tenant

#### Option A: Using Azure Portal (Recommended for First Time)

1. **Go to Azure Portal**
   - Navigate to [Azure Portal](https://portal.azure.com)
   - Click "Create a resource"

2. **Search for Azure B2C**
 - Search box: "Azure Active Directory B2C"
   - Click on "Azure AD B2C"
   - Click "Create"

3. **Create New Tenant**
   - Select "Create a new Azure AD B2C Tenant"
   - Fill in:
     - **Organization name**: `MedhasyaSmriti`
     - **Initial domain name**: `medhasyasmriti` (must be unique globally)
     - **Country/Region**: Your country
     - **Subscription**: Your subscription
     - **Resource group**: Use existing or create new
   - Review and click "Create"

4. **Wait for Creation**
   - Tenant creation takes 5-10 minutes
   - You'll receive a notification when complete

#### Option B: Using Azure CLI

```bash
# Create B2C tenant
az ad b2c create \
  --resource-group medhasya-b2c-rg \
  --name MedhasyaSmriti

# Verify creation
az ad b2c show --name MedhasyaSmriti -o json
```

### Step 3: Switch to B2C Tenant

1. **In Azure Portal**
   - Top right: Click your profile icon
   - Click "Switch directory"
   - Select your B2C tenant (MedhasyaSmriti)

2. **Verify Switch**
   - You should see "Tenant: MedhasyaSmriti" in top right
   - Or use Azure CLI:
     ```bash
     az account show --query tenantId -o tsv
     ```

---

## Application Registration

### Step 1: Register Application

1. **Navigate to App Registrations**
   - Search "App registrations" in portal
   - Click "New registration"

2. **Fill Application Details**
   - **Name**: `Medhasya.Smriti.Api`
   - **Supported account types**: 
     - Select "Accounts in any identity provider or organizational directory (for authenticating users with user flows)"
   - **Redirect URI**:
     - Platform: `Web`
     - URI: `https://localhost:5001/signin-oidc`
   - Click "Register"

3. **Save Important IDs**
   - **Application (client) ID**: Copy and save
   - **Directory (tenant) ID**: Copy and save
   - **Tenant Name**: `medhasyasmriti`

### Step 2: Create Client Secret

1. **Go to Certificates & secrets**
   - Left sidebar: Click "Certificates & secrets"
   - Click "New client secret"

2. **Configure Secret**
   - **Description**: `API Authentication Secret`
   - **Expires**: `24 months`
   - Click "Add"

3. **Copy Secret Value**
   - ?? **IMPORTANT**: Copy immediately, won't be shown again
   - **Value**: Your client secret
   - Save in secure location

### Step 3: Configure API Exposure

1. **Expose an API**
   - Left sidebar: Click "Expose an API"
   - Click "Set" next to Application ID URI
   - Accept the default: `api://your-client-id`
   - Click "Save"

2. **Add Scopes**
   - Under "Scopes defined by this API", click "Add a scope"
   - Fill:
     - **Scope name**: `read`
     - **Admin consent display name**: `Read access to API`
     - **Admin consent description**: `Allows reading data from the API`
   - Click "Add scope"

3. **Add Another Scope**
   - Click "Add a scope" again
   - Fill:
     - **Scope name**: `write`
     - **Admin consent display name**: `Write access to API`
     - **Admin consent description**: `Allows writing data to the API`
   - Click "Add scope"

---

## User Flows Setup

### Step 1: Create Sign-Up and Sign-In Flow

1. **Navigate to User flows**
   - Search "User flows" in portal
   - Click "New user flow"

2. **Select Flow Type**
   - Type: "Sign up and sign in"
   - Click "Create"

3. **Configure Flow**
   - **Name**: `B2C_1_SignUpSignIn`
   - **Identity providers**:
     - ? Email signup
   - ? Microsoft Accounts
   - **User attributes to collect**:
     - ? Email Address
  - ? Display Name
     - ? Given Name
     - ? Surname
   - **Application claims**:
     - ? Email Addresses
     - ? Display Name
     - ? Identity Provider
     - ? Object ID
     - ? Given Name
- ? Surname
   - Click "Create"

### Step 2: Create Password Reset Flow

1. **New user flow**
   - Click "New user flow"
   - Type: "Password reset"
   - Click "Create"

2. **Configure Flow**
   - **Name**: `B2C_1_PasswordReset`
   - **Identity providers**:
     - ? Reset password using email address
   - **Application claims**:
     - ? Object ID
   - Click "Create"

### Step 3: Create Profile Edit Flow

1. **New user flow**
   - Click "New user flow"
   - Type: "Profile editing"
   - Click "Create"

2. **Configure Flow**
- **Name**: `B2C_1_EditProfile`
   - **Identity providers**:
     - ? Local Accounts
   - **User attributes to collect**:
- ? Display Name
     - ? Given Name
   - ? Surname
   - **Application claims**:
     - ? Email Addresses
     - ? Display Name
     - ? Identity Provider
     - ? Object ID
 - ? Given Name
     - ? Surname
   - Click "Create"

---

## API Permissions Configuration

### Step 1: Add API Permissions

1. **Go to API permissions**
   - Left sidebar: Click "API permissions"
   - Click "Add a permission"

2. **Add Microsoft Graph**
   - Select "Microsoft Graph"
   - Choose "Delegated permissions"
   - Search and select:
     - ? `User.Read` - Sign in and read user profile
     - ? `email` - Read user email
 - ? `openid` - Sign users in
     - ? `profile` - Read user profile
   - Click "Add permissions"

3. **Grant Admin Consent**
   - Click "Grant admin consent for [Tenant]"
   - Confirm by clicking "Yes"

---

## Configuration Files Setup

### Step 1: Update appsettings.json

Replace placeholder values with your actual Azure B2C configuration:

```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
 "TenantId": "YOUR-TENANT-ID",
    "ClientId": "YOUR-CLIENT-ID",
    "ClientSecret": "YOUR-CLIENT-SECRET",
    "Domain": "medhasyasmriti.onmicrosoft.com",
    "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",
    "ResetPasswordPolicyId": "B2C_1_PasswordReset",
    "EditProfilePolicyId": "B2C_1_EditProfile",
    "Scopes": "https://medhasyasmriti.onmicrosoft.com/api/read https://medhasyasmriti.onmicrosoft.com/api/write",
    "CallbackPath": "/signin-oidc",
    "SignedOutCallbackPath": "/signout-callback-oidc"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=MedhasyaSmritiDb;Username=postgres;Password=postgres"
  },
  "Logging": {
    "LogLevel": {
 "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Step 2: Set User Secrets (Development)

```bash
# Navigate to API project directory
cd Medhasya.Smriti.Api

# Initialize user secrets (if not already done)
dotnet user-secrets init

# Set all secrets
dotnet user-secrets set "AzureB2C:Instance" "https://medhasyasmriti.b2clogin.com"
dotnet user-secrets set "AzureB2C:TenantId" "YOUR-TENANT-ID"
dotnet user-secrets set "AzureB2C:ClientId" "YOUR-CLIENT-ID"
dotnet user-secrets set "AzureB2C:ClientSecret" "YOUR-CLIENT-SECRET"
dotnet user-secrets set "AzureB2C:Domain" "medhasyasmriti.onmicrosoft.com"
dotnet user-secrets set "AzureB2C:SignUpSignInPolicyId" "B2C_1_SignUpSignIn"
dotnet user-secrets set "AzureB2C:ResetPasswordPolicyId" "B2C_1_PasswordReset"
dotnet user-secrets set "AzureB2C:EditProfilePolicyId" "B2C_1_EditProfile"

# Verify secrets were set
dotnet user-secrets list
```

### Step 3: Create appsettings.Production.json

```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "YOUR-TENANT-ID",
    "ClientId": "YOUR-CLIENT-ID",
    "Domain": "medhasyasmriti.onmicrosoft.com",
    "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",
    "ResetPasswordPolicyId": "B2C_1_PasswordReset",
    "EditProfilePolicyId": "B2C_1_EditProfile"
  },
  "ConnectionStrings": {
    "DefaultConnection": "YOUR-PRODUCTION-CONNECTION-STRING"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

**Note**: Use Azure Key Vault for `ClientSecret` in production, not config files.

---

## Local Testing

### Step 1: Update Redirect URIs for Local Development

1. **In Azure B2C Portal**
   - Go to App registrations > Your app
   - Click "Authentication"
   - Under "Redirect URIs", add:
     - `https://localhost:5001/signin-oidc`
     - `http://localhost:5000/signin-oidc` (if using HTTP)
   - Under "Front-channel logout URL":
     - `https://localhost:5001/signout-callback-oidc`
   - Click "Save"

### Step 2: Run Application Locally

```bash
# Build solution
dotnet build

# Run API
dotnet run --project Medhasya.Smriti.Api

# Application should start at https://localhost:5001
```

### Step 3: Test Authentication

1. **Access Swagger**
   - Navigate to `https://localhost:5001/swagger`
   - Click "Authorize" button

2. **Sign In Flow**
   - You'll be redirected to B2C login
   - Click "Sign up now" to create account
   - Enter email and password
   - Complete signup
   - Redirected back to application

3. **Test Protected Endpoint**
   - In Swagger, try a protected endpoint
   - Should work with authenticated user

### Step 4: Postman Testing

**Get Token:**
```
Method: POST
URL: https://medhasyasmriti.b2clogin.com/medhasyasmriti.onmicrosoft.com/oauth2/v2.0/token

Body (form-data):
- client_id: YOUR-CLIENT-ID
- client_secret: YOUR-CLIENT-SECRET
- scope: https://medhasyasmriti.onmicrosoft.com/api/read
- grant_type: client_credentials
```

**Call Protected API:**
```
Method: GET
URL: https://localhost:5001/api/posts

Headers:
- Authorization: Bearer {token_from_above}
- Content-Type: application/json
```

---

## Values Reference

Create a reference document with your credentials:

```text
AZURE B2C CONFIGURATION REFERENCE
==================================

Tenant Name: medhasyasmriti
Tenant ID: [COPY FROM PORTAL]
Client ID (App ID): [COPY FROM PORTAL]
Client Secret: [COPY IMMEDIATELY AFTER CREATION]
Domain: medhasyasmriti.onmicrosoft.com
Instance: https://medhasyasmriti.b2clogin.com

User Flows:
- Sign Up/Sign In: B2C_1_SignUpSignIn
- Password Reset: B2C_1_PasswordReset
- Profile Edit: B2C_1_EditProfile

Redirect URIs:
- Development: https://localhost:5001/signin-oidc
- Production: https://your-app-name.azurewebsites.net/signin-oidc

Sign-out URLs:
- Development: https://localhost:5001/signout-callback-oidc
- Production: https://your-app-name.azurewebsites.net/signout-callback-oidc
```

---

## Troubleshooting

### Issue: "AADSTS50058: Silent sign-in request failed"
**Solution**:
- User hasn't authenticated yet
- First user should see login page
- Subsequent requests may need explicit login

### Issue: "AADSTS700016: Application not found"
**Solution**:
- Verify Client ID is correct
- Verify you're in correct B2C tenant
- Regenerate Client ID if needed

### Issue: "AADSTS900561: Invalid signature on token"
**Solution**:
- Token may have expired
- Check system clock is correct
- Verify token expiration time

### Issue: "Redirect URI mismatch"
**Solution**:
- Verify Redirect URI in Azure B2C matches exactly
- Check for trailing slashes
- Use HTTPS for production URLs
- Include full path `/signin-oidc`

### Issue: "ClientSecret is null"
**Solution**:
- Copy secret immediately after creation
- Portal won't show secret again
- Create new secret if needed

### Issue: User flows not working
**Solution**:
- Verify user flow names match exactly (case-sensitive)
- Verify identity providers are enabled
- Check user attributes are configured
- Test user flow by clicking "Run" in portal

---

## Security Best Practices

### ? Do's

- ? Store secrets in Azure Key Vault for production
- ? Use HTTPS for all redirect URIs
- ? Rotate client secrets regularly
- ? Use separate B2C for dev/staging/production
- ? Enable MFA for sensitive operations
- ? Monitor B2C sign-in logs

### ? Don'ts

- ? Don't commit secrets to Git
- ? Don't use HTTP for production
- ? Don't reuse secrets across environments
- ? Don't hardcode credentials in code
- ? Don't grant unnecessary permissions

---

## Next Steps

1. ? Create B2C tenant
2. ? Register application
3. ? Create user flows
4. ? Configure permissions
5. ? Set up configuration files
6. ? Test locally
7. ? Deploy to production

---

## Support Resources

- [Azure B2C Documentation](https://learn.microsoft.com/azure/active-directory-b2c/)
- [B2C User Flows](https://learn.microsoft.com/azure/active-directory-b2c/user-flow-overview)
- [B2C Custom Policies](https://learn.microsoft.com/azure/active-directory-b2c/custom-policy-overview)
- [B2C Samples](https://github.com/Azure-Samples/active-directory-b2c-dotnet-desktop)
- [Microsoft Identity Web Docs](https://github.com/AzureAD/microsoft-identity-web)

---

## Estimated Time

- **Tenant Creation**: 5-10 minutes
- **Application Registration**: 5 minutes
- **User Flows**: 10 minutes
- **Configuration**: 5 minutes
- **Testing**: 10 minutes
- **Total**: ~45 minutes

---

**Date**: 2025-11-25  
**Status**: ? Ready to Follow  
**Version**: 1.0

