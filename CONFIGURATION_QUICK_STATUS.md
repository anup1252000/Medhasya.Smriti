# ? AZURE B2C - CONFIGURATION UPDATED

**Status**: Configuration File Updated & Build Successful  
**File**: `Medhasya.Smriti.Api/appsettings.json`  
**Build**: ? 0 errors  

---

## ?? What's Configured

```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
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

## ? What's Left (Easy Portal Steps)

### 1?? Create B2C Tenant (5-10 min)
- Go to [Azure Portal](https://portal.azure.com)
- Search "Azure AD B2C"
- Create tenant: MedhasyaSmriti
- Wait for creation

### 2?? Get Tenant ID (2 min)
- Go to tenant Settings > Properties
- Copy Tenant ID
- Update line in `appsettings.json`:
  ```json
  "TenantId": "[PASTE-TENANT-ID-HERE]"
  ```

### 3?? Create User Flows (5 min)
- In B2C tenant, go to User Flows
- Create 3 flows:
  - `B2C_1_SignUpSignIn`
  - `B2C_1_PasswordReset`
  - `B2C_1_EditProfile`

### 4?? Create Client Secret (2 min)
```
App Registrations > Medhasya.Smriti.Api
Certificates & secrets > New client secret
Copy the value
```

### 5?? Set Secret in User Secrets (1 min)
```bash
cd Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:ClientSecret" "[PASTE-SECRET]"
```

### 6?? Test (2 min)
```bash
dotnet run --project Medhasya.Smriti.Api
# Visit: https://localhost:5001/swagger
# Click Authorize ? Test
```

---

## ? Build Status

```
? Build Successful
? 0 Errors
? 0 Warnings
? All 8 projects built
```

---

## ?? Total Time Remaining

Approximately **20 minutes**

---

## ?? Region

? South India confirmed throughout

---

## ?? Need Help?

See: [MANUAL_B2C_SETUP_SOUTH_INDIA.md](MANUAL_B2C_SETUP_SOUTH_INDIA.md)

---

**Ready to complete portal steps?** ?? [Azure Portal](https://portal.azure.com)

