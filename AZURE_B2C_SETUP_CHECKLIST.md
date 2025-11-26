# ? AZURE B2C SETUP CHECKLIST

**Purpose**: Track your Azure B2C setup progress  
**Status**: Ready to Start  
**Estimated Time**: 45 minutes  

---

## Phase 1: Azure Portal Setup (15 minutes)

### Tenant Creation
- [ ] Go to [Azure Portal](https://portal.azure.com)
- [ ] Create resource > Azure AD B2C
- [ ] Fill in tenant details:
  - [ ] Organization name: `MedhasyaSmriti`
  - [ ] Initial domain: `medhasyasmriti` (verify uniqueness)
  - [ ] Country/Region: Select your country
  - [ ] Subscription: Select your subscription
  - [ ] Resource group: Create or select
- [ ] Click "Create"
- [ ] **Wait 5-10 minutes for creation**
- [ ] Receive completion notification

**Credentials to Save:**
- Tenant ID: `_______________________________`
- Tenant Name: `medhasyasmriti`
- Domain: `medhasyasmriti.onmicrosoft.com`

---

## Phase 2: Application Registration (10 minutes)

### Register Application
- [ ] Search "App registrations" in portal
- [ ] Click "New registration"
- [ ] Fill in:
  - [ ] Name: `Medhasya.Smriti.Api`
  - [ ] Account type: Select "Accounts in any identity provider..."
  - [ ] Redirect URI: Platform = Web, URI = `https://localhost:5001/signin-oidc`
- [ ] Click "Register"

**Credentials to Save:**
- Application (Client) ID: `_______________________________`
- Directory (Tenant) ID: `_______________________________`

### Create Client Secret
- [ ] Left sidebar: Click "Certificates & secrets"
- [ ] Click "New client secret"
- [ ] Fill in:
  - [ ] Description: `API Authentication Secret`
  - [ ] Expires: `24 months`
- [ ] Click "Add"
- [ ] **IMMEDIATELY COPY the secret value**
- [ ] ?? Note: Secret won't be shown again

**Credentials to Save:**
- Client Secret: `_______________________________`

### Expose API
- [ ] Click "Expose an API"
- [ ] Click "Set" next to Application ID URI
- [ ] Accept default URI: `api://your-client-id`
- [ ] Click "Save"
- [ ] Add Scope "read":
  - [ ] Scope name: `read`
  - [ ] Admin consent display name: `Read access to API`
  - [ ] Admin consent description: `Allows reading data from the API`
  - [ ] Click "Add scope"
- [ ] Add Scope "write":
  - [ ] Scope name: `write`
  - [ ] Admin consent display name: `Write access to API`
  - [ ] Admin consent description: `Allows writing data to the API`
  - [ ] Click "Add scope"

### Configure Permissions
- [ ] Click "API permissions"
- [ ] Click "Add a permission"
- [ ] Select "Microsoft Graph"
- [ ] Choose "Delegated permissions"
- [ ] Search and select:
  - [ ] `User.Read`
  - [ ] `email`
  - [ ] `openid`
  - [ ] `profile`
- [ ] Click "Add permissions"
- [ ] Click "Grant admin consent for..."
- [ ] Confirm by clicking "Yes"

---

## Phase 3: User Flows Setup (10 minutes)

### Sign-Up/Sign-In Flow
- [ ] Search "User flows" in portal
- [ ] Click "New user flow"
- [ ] Select "Sign up and sign in"
- [ ] Fill in:
  - [ ] Name: `B2C_1_SignUpSignIn`
  - [ ] Identity providers:
    - [ ] Email signup ?
  - [ ] User attributes to collect:
    - [ ] Email Address ?
    - [ ] Display Name ?
    - [ ] Given Name ?
    - [ ] Surname ?
  - [ ] Application claims:
    - [ ] Email Addresses ?
    - [ ] Display Name ?
    - [ ] Identity Provider ?
    - [ ] Object ID ?
    - [ ] Given Name ?
    - [ ] Surname ?
- [ ] Click "Create"

### Password Reset Flow
- [ ] Click "New user flow"
- [ ] Select "Password reset"
- [ ] Fill in:
  - [ ] Name: `B2C_1_PasswordReset`
  - [ ] Identity providers:
    - [ ] Reset password using email ?
- [ ] Click "Create"

### Profile Edit Flow
- [ ] Click "New user flow"
- [ ] Select "Profile editing"
- [ ] Fill in:
  - [ ] Name: `B2C_1_EditProfile`
  - [ ] User attributes to collect:
  - [ ] Display Name ?
    - [ ] Given Name ?
    - [ ] Surname ?
  - [ ] Application claims:
    - [ ] Email Addresses ?
    - [ ] Display Name ?
    - [ ] Object ID ?
    - [ ] Given Name ?
    - [ ] Surname ?
- [ ] Click "Create"

---

## Phase 4: Local Configuration (10 minutes)

### Update Application Settings
- [ ] Open `Medhasya.Smriti.Api/appsettings.json`
- [ ] Update `AzureB2C` section with your values:
  ```json
  "Instance": "https://medhasyasmriti.b2clogin.com",
  "TenantId": "YOUR-TENANT-ID",
  "ClientId": "YOUR-CLIENT-ID",
  "ClientSecret": "YOUR-CLIENT-SECRET",
  "Domain": "medhasyasmriti.onmicrosoft.com"
  ```
- [ ] Save file

### Set User Secrets
- [ ] Open terminal in `Medhasya.Smriti.Api` directory
- [ ] Run commands:
  ```bash
  dotnet user-secrets init
  dotnet user-secrets set "AzureB2C:Instance" "https://medhasyasmriti.b2clogin.com"
  dotnet user-secrets set "AzureB2C:TenantId" "YOUR-TENANT-ID"
  dotnet user-secrets set "AzureB2C:ClientId" "YOUR-CLIENT-ID"
  dotnet user-secrets set "AzureB2C:ClientSecret" "YOUR-CLIENT-SECRET"
  dotnet user-secrets set "AzureB2C:Domain" "medhasyasmriti.onmicrosoft.com"
  dotnet user-secrets list
  ```
- [ ] Verify all secrets are set

---

## Phase 5: Testing & Verification (5 minutes)

### Build & Run
- [ ] Open terminal in solution directory
- [ ] Build: `dotnet build`
- [ ] Run: `dotnet run --project Medhasya.Smriti.Api`
- [ ] Application starts at `https://localhost:5001`

### Test Swagger
- [ ] Navigate to `https://localhost:5001/swagger`
- [ ] Click "Authorize" button
- [ ] You should be redirected to B2C login
- [ ] Sign up with test email/password
- [ ] You're redirected back to Swagger
- [ ] Try a protected endpoint (e.g., `GET /api/posts`)
- [ ] Request should succeed with authentication

### Test with Postman (Optional)
- [ ] Get Access Token:
  ```
  POST: https://medhasyasmriti.b2clogin.com/medhasyasmriti.onmicrosoft.com/oauth2/v2.0/token
  
  Body (form-data):
  - client_id: YOUR-CLIENT-ID
  - client_secret: YOUR-CLIENT-SECRET
  - scope: https://medhasyasmriti.onmicrosoft.com/api/read
  - grant_type: client_credentials
  ```
- [ ] Copy access token
- [ ] Call API:
  ```
  GET: https://localhost:5001/api/posts
  
  Headers:
  - Authorization: Bearer {token}
  - Content-Type: application/json
  ```
- [ ] Should get successful response

---

## Troubleshooting Checklist

If something doesn't work:

### Application Won't Start
- [ ] Verify secrets are set: `dotnet user-secrets list`
- [ ] Check appsettings.json syntax
- [ ] Rebuild solution: `dotnet build`
- [ ] Clear cache: `dotnet clean`

### Login Redirect Error
- [ ] Verify redirect URI in Azure matches: `https://localhost:5001/signin-oidc`
- [ ] Check Tenant ID is correct
- [ ] Check Client ID is correct
- [ ] Verify user flow name: `B2C_1_SignUpSignIn`

### Invalid Token Error
- [ ] Check token expiration
- [ ] Verify system clock is accurate
- [ ] Check client secret hasn't expired
- [ ] Regenerate secret if needed

### "Page not found" After Login
- [ ] Verify redirect URI configuration
- [ ] Check application is running
- [ ] Clear browser cookies
- [ ] Try in incognito window

---

## Values Reference Sheet

Print or save this for reference:

```
??????????????????????????????????????????????????????????
?         AZURE B2C CONFIGURATION REFERENCE     ?
??????????????????????????????????????????????????????????
?     ?
?  Tenant Name:      medhasyasmriti          ?
?  Tenant ID:        _____________________________      ?
?  Client ID:   _____________________________      ?
?  Client Secret:    _____________________________      ?
?  Domain:    medhasyasmriti.onmicrosoft.com    ?
?  Instance:         https://medhasyasmriti.b2clogin.com
?           ?
?  Redirect URI:     https://localhost:5001/signin-oidc
?  Sign-out URI:     https://localhost:5001/signout... ?
?       ?
?  SignUpSignIn:     B2C_1_SignUpSignIn     ?
?  PasswordReset:    B2C_1_PasswordReset               ?
?  EditProfile:B2C_1_EditProfile               ?
?           ?
??????????????????????????????????????????????????????????
```

---

## Success Indicators

You'll know it's working when:

? **Application Starts**
- No errors on startup
- Application accessible at https://localhost:5001
- No authentication errors

? **Swagger Works**
- Swagger UI loads at /swagger
- "Authorize" button is visible
- Can click authorize and login to B2C

? **Protected Endpoints Work**
- Can call POST /api/posts
- Can call POST /api/posts/{id}/like
- Can call PUT /api/users/{id}

? **Unit Tests Pass**
- `dotnet test` shows all green
- 26/26 tests passing

---

## Next Steps After Setup

1. ? Create Azure B2C tenant
2. ? Register application
3. ? Create user flows
4. ? Configure locally
5. ? [Deploy to Azure App Service](AZURE_B2C_DEPLOYMENT.md)
6. ? [Set up Azure Key Vault](AZURE_KEY_VAULT_SETUP.md)
7. ? [Configure production](AZURE_B2C_PRODUCTION.md)

---

## Support Resources

- ?? [Azure B2C Docs](https://learn.microsoft.com/azure/active-directory-b2c/)
- ?? [Common Issues](https://learn.microsoft.com/azure/active-directory-b2c/troubleshoot)
- ?? [Stack Overflow](https://stackoverflow.com/questions/tagged/azure-ad-b2c)
- ?? [GitHub Issues](https://github.com/anup1252000/Medhasya.Smriti/issues)

---

**Status**: Ready to Start  
**Time to Complete**: ~45 minutes  
**Difficulty**: Beginner-Friendly  

?? **Let's Get Started!** ??

---

**Date**: 2025-11-25  
**Version**: 1.0  
**Last Updated**: 2025-11-25

