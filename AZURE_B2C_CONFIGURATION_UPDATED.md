# ?? AZURE B2C CONFIGURATION - UPDATED & READY

**Status**: ? **Configuration File Updated**  
**Date**: 2025-11-25  
**Region**: South India  
**Framework**: .NET 9  

---

## ? What's Been Updated

### Updated Configuration File

**File**: `Medhasya.Smriti.Api/appsettings.json`

```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "[YOUR-TENANT-ID-FROM-PORTAL]",
    "ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
    "Domain": "medhasyasmriti.onmicrosoft.com",
    "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",
  "ResetPasswordPolicyId": "B2C_1_PasswordReset",
    "EditProfilePolicyId": "B2C_1_EditProfile",
    "Scopes": "https://medhasyasmriti.onmicrosoft.com/api/read https://medhasyasmriti.onmicrosoft.com/api/write",
    "CallbackPath": "/signin-oidc",
    "SignedOutCallbackPath": "/signout-callback-oidc"
  }
}
```

---

## ?? Configuration Details

| Parameter | Value | Source |
|-----------|-------|--------|
| Instance | `https://medhasyasmriti.b2clogin.com` | ? Set |
| TenantId | `[FROM-PORTAL]` | ? Complete in portal |
| ClientId | `31a49ad1-459e-4c3e-9336-b9f38c5a9867` | ? From script |
| Domain | `medhasyasmriti.onmicrosoft.com` | ? Set |
| Region | South India | ? Confirmed |

---

## ?? Complete Setup (Final Steps)

### Step 1: Get Tenant ID from Azure Portal (5 min)

1. Go to [Azure Portal](https://portal.azure.com)
2. Create B2C Tenant:
   - Search "Azure AD B2C"
   - Click Create
   - Name: MedhasyaSmriti
   - Domain: medhasyasmriti
   - Resource group: medhasya-b2c-rg (already exists)
   - Click Create & wait 5-10 minutes
3. Once created, go to your B2C tenant
4. Go to **Settings > Properties**
5. Copy the **Tenant ID** (looks like: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`)

### Step 2: Update Tenant ID in Configuration

Replace `[YOUR-TENANT-ID-FROM-PORTAL]` with the actual Tenant ID:

**Edit**: `Medhasya.Smriti.Api/appsettings.json`

```json
"TenantId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx"
```

### Step 3: Create User Flows (5 min)

In your B2C tenant, create 3 user flows:

**Flow 1: B2C_1_SignUpSignIn**
- Type: Sign up and sign in
- Email signup enabled
- Attributes: Email, Display Name, Given Name, Surname
- Claims: Email, Display Name, Object ID, Given Name, Surname

**Flow 2: B2C_1_PasswordReset**
- Type: Password reset
- Email reset enabled

**Flow 3: B2C_1_EditProfile**
- Type: Profile editing
- Attributes: Display Name, Given Name, Surname

### Step 4: Create Client Secret (2 min)

1. Go to App Registrations
2. Find: `Medhasya.Smriti.Api`
3. Go to **Certificates & secrets**
4. Click **New client secret**
5. Description: `API Authentication Secret`
6. Expires: `24 months`
7. Click Add
8. **Copy the secret value immediately** (won't be shown again)

### Step 5: Set Client Secret (1 min)

```bash
cd Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:ClientSecret" "[PASTE SECRET FROM STEP 4]"
```

### Step 6: Verify Configuration (1 min)

```bash
# Check secrets are set
dotnet user-secrets list

# Should show:
# AzureB2C:ClientSecret = xxxxxxxxxxxxx
```

### Step 7: Test (2 min)

```bash
dotnet run --project Medhasya.Smriti.Api

# Navigate to: https://localhost:5001/swagger
# Click "Authorize"
# Should redirect to B2C login
# Sign up with test email
# ? Success!
```

---

## ? Configuration Checklist

- [ ] Tenant ID obtained from Azure Portal
- [ ] TenantId updated in appsettings.json
- [ ] 3 User Flows created:
  - [ ] B2C_1_SignUpSignIn
  - [ ] B2C_1_PasswordReset
  - [ ] B2C_1_EditProfile
- [ ] Client Secret created
- [ ] Client Secret set in user secrets
- [ ] Application builds: `dotnet build`
- [ ] Application runs: `dotnet run`
- [ ] Swagger authorize works
- [ ] Tests pass: `dotnet test`

---

## ?? Your Configuration Values

### Already Set (?):

```
Instance: https://medhasyasmriti.b2clogin.com
ClientId: 31a49ad1-459e-4c3e-9336-b9f38c5a9867
Domain: medhasyasmriti.onmicrosoft.com
Region: South India
```

### Need from Portal (?):

```
TenantId: [COPY FROM AZURE PORTAL]
ClientSecret: [CREATE IN PORTAL]
```

---

## ?? Security Notes

### Keep Secret Safe:
- ? Never commit secrets to git
- ? Use User Secrets for development
- ? Use Azure Key Vault for production
- ? Use environment variables in deployment

### Add to .gitignore:

```
# Azure B2C
*.env
*.local.json
user-secrets.json
```

---

## ?? Current appsettings.json Status

? **Instance**: Configured for South India  
? **ClientId**: Set from script execution  
? **Domain**: Configured for tenant  
? **Policies**: Names configured for user flows  
? **Scopes**: Configured for API read/write  
? **CallbackPath**: Configured for OAuth callback  
? **Region**: South India confirmed  

? **TenantId**: Ready to update (waiting for portal)  
? **ClientSecret**: Will be set via user secrets  

---

## ?? Next Action

### 1. Create B2C Tenant in Portal

Go to [Azure Portal](https://portal.azure.com) and follow **Step 1** above (5-10 minutes)

### 2. Get Tenant ID

Copy the Tenant ID from portal

### 3. Update Configuration

Replace `[YOUR-TENANT-ID-FROM-PORTAL]` in `appsettings.json`

### 4. Create User Flows

Create the 3 user flows in portal (5 minutes)

### 5. Create & Set Secret

Create client secret and set it via user secrets (3 minutes)

### 6. Test

Run application and test (2 minutes)

---

## ? Key Features Configured

? **OpenID Connect** - OAuth 2.0 integration
? **User Sign-Up** - B2C_1_SignUpSignIn flow
? **User Sign-In** - Part of sign-up/sign-in flow
? **Password Reset** - B2C_1_PasswordReset flow
? **Profile Editing** - B2C_1_EditProfile flow
? **API Scopes** - Read/write permissions configured
? **South India** - Region and data residency confirmed

---

## ?? Files Updated

| File | Status | Details |
|------|--------|---------|
| `appsettings.json` | ? Updated | Azure B2C configuration added |
| `Program.cs` | ? Ready | OpenID Connect configured |
| `PostsController.cs` | ? Ready | Authentication & authorization |
| `UsersController.cs` | ? Ready | Authentication & authorization |

---

## ?? Ready for Testing

Once you complete the portal steps and get the Tenant ID:

```bash
# Build
dotnet build

# Run
dotnet run --project Medhasya.Smriti.Api

# Test (in another terminal)
dotnet test "Medhasya.Smriti.Api.UnitTest"
```

---

## ?? Support

Need help?

- **Manual Setup Guide**: [MANUAL_B2C_SETUP_SOUTH_INDIA.md](MANUAL_B2C_SETUP_SOUTH_INDIA.md)
- **Script Summary**: [SCRIPT_EXECUTION_SUMMARY.md](SCRIPT_EXECUTION_SUMMARY.md)
- **Azure B2C Docs**: https://learn.microsoft.com/azure/active-directory-b2c/

---

**Status**: Configuration Updated ?  
**Region**: South India ?  
**Next Step**: Create B2C Tenant in Azure Portal
**Time Remaining**: ~20 minutes  

