# ?? FINAL SETUP GUIDE - UPDATE TENANT ID & TEST SWAGGER

**Status**: ? **Code Updated & Ready**  
**Build**: ? Successful  
**Next**: Update Tenant ID & Test  

---

## ?? Current Status

### What's Done ?

- ? `appsettings.json` - Azure B2C configuration ready
- ? `Program.cs` - Swagger OAuth2 configured for B2C
- ? Build - Successful (0 errors)
- ? ClientId - Set: `31a49ad1-459e-4c3e-9336-b9f38c5a9867`
- ? Domain - Set: `medhasyasmriti.onmicrosoft.com`
- ? Instance - Set: `https://medhasyasmriti.b2clogin.com`

### What's Left ?

- ? Update TenantId (1 minute)
- ? Create user flows (5 minutes)
- ? Create client secret (2 minutes)
- ? Test Swagger (2 minutes)

---

## ?? Step 1: Get Your Tenant ID (2 minutes)

### From Azure Portal:

1. Go to [Azure Portal](https://portal.azure.com)
2. Navigate to **Azure AD B2C** ? Your tenant **medhasyasmriti**
3. Go to **Settings** ? **Properties**
4. Copy the **Tenant ID** (format: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`)

### Example Tenant ID:
```
a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

---

## ?? Step 2: Update Configuration (1 minute)

### Edit: `Medhasya.Smriti.Api/appsettings.json`

Replace:
```json
"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"
```

With (example):
```json
"TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

---

## ?? Step 3: Create User Flows (5 minutes)

In your B2C tenant, create 3 user flows:

### Flow 1: B2C_1_SignUpSignIn
- **Type**: Sign up and sign in
- **Identity providers**: Email signup
- **Attributes to collect**:
  - Email Address
  - Display Name
  - Given Name
  - Surname
- **Application claims**:
  - Email Addresses
  - Display Name
  - Identity Provider
  - Object ID
  - Given Name
  - Surname

### Flow 2: B2C_1_PasswordReset
- **Type**: Password reset
- Keep defaults
- Save

### Flow 3: B2C_1_EditProfile
- **Type**: Profile editing
- **Attributes**:
  - Display Name
  - Given Name
  - Surname
- Save

---

## ?? Step 4: Create Client Secret (2 minutes)

1. Go to **App registrations**
2. Find **Medhasya.Smriti.Api**
3. Go to **Certificates & secrets**
4. Click **New client secret**
5. Description: `API Authentication`
6. Expires: `24 months`
7. Click **Add**
8. **Copy the secret value immediately**

---

## ?? Step 5: Set Client Secret (1 minute)

```bash
cd Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:ClientSecret" "[PASTE-SECRET-HERE]"
```

Verify:
```bash
dotnet user-secrets list
```

Should show:
```
AzureB2C:ClientSecret = xxxxxxxxxxxxxxxxxxxxxx
```

---

## ?? Step 6: Test Swagger with Azure B2C (2 minutes)

### Build:
```bash
dotnet build
```

### Run:
```bash
dotnet run --project Medhasya.Smriti.Api
```

### Test Swagger:
1. Navigate to: `https://localhost:5001/swagger`
2. Click **"Authorize"** button
3. Should show OAuth2 with Azure B2C options
4. Click **"Authorize"**
5. You'll be redirected to B2C login
6. Sign up or sign in with test account
7. Authorize the application
8. Should return to Swagger authenticated ?

---

## ? Verification Checklist

- [ ] Tenant ID copied from Azure Portal
- [ ] TenantId updated in appsettings.json
- [ ] 3 User Flows created:
  - [ ] B2C_1_SignUpSignIn
  - [ ] B2C_1_PasswordReset
  - [ ] B2C_1_EditProfile
- [ ] Client Secret created
- [ ] Client Secret set in user secrets
- [ ] Application builds successfully
- [ ] Application runs without errors
- [ ] Swagger loads at https://localhost:5001/swagger
- [ ] "Authorize" button visible in Swagger
- [ ] OAuth2 authentication works
- [ ] Can sign in with B2C credentials
- [ ] Protected endpoints require authentication

---

## ?? Swagger OAuth2 Configuration

### What's Now Supported:

? **OAuth2 with Azure B2C**
- Authorization Code flow
- PKCE for security
- Automatic token handling
- Scopes: read & write

? **Swagger UI Features**
- Authorize button
- Client ID configuration
- Scope selection
- Token display

? **API Integration**
- All protected endpoints require auth
- Automatic bearer token injection
- Test endpoints with real B2C tokens

---

## ?? Configuration Summary

```json
{
"AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",     ?
    "TenantId": "your-tenant-id-here",     ? Update this
    "ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",  ?
    "Domain": "medhasyasmriti.onmicrosoft.com",           ?
    "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",? Need to create
    "ResetPasswordPolicyId": "B2C_1_PasswordReset",      ? Need to create
    "EditProfilePolicyId": "B2C_1_EditProfile",          ? Need to create
    "Scopes": "https://...",         ?
    "CallbackPath": "/signin-oidc",        ?
    "SignedOutCallbackPath": "/signout-callback-oidc"   ?
  }
}
```

---

## ?? Next Actions in Order

1. ? Get Tenant ID from Portal (2 min)
2. ? Update appsettings.json (1 min)
3. ? Create 3 user flows (5 min)
4. ? Create client secret (2 min)
5. ? Set secret in user secrets (1 min)
6. ? Run application (1 min)
7. ? Test Swagger OAuth2 (2 min)

**Total Time**: ~15 minutes

---

## ?? Key Files Updated

| File | Change | Status |
|------|--------|--------|
| appsettings.json | Added B2C config with placeholder | ? Ready |
| Program.cs | Added Swagger OAuth2 for B2C | ? Ready |
| Controllers | Already have auth | ? Ready |

---

## ?? How Swagger OAuth2 Works Now

### Before (Without OAuth2):
```
GET /api/posts
? Returns 401 Unauthorized
```

### After (With OAuth2):
```
1. User clicks "Authorize" in Swagger
2. Redirected to B2C login
3. User signs in/signs up
4. Token returned to Swagger
5. All requests include Bearer token
6. Protected endpoints work ?
```

---

## ?? Useful Links

- [Get Tenant ID Guide](GET_TENANT_ID_GUIDE.md)
- [Manual B2C Setup](MANUAL_B2C_SETUP_SOUTH_INDIA.md)
- [Azure B2C Docs](https://learn.microsoft.com/azure/active-directory-b2c/)

---

## ?? Pro Tips

### Test Account Creation:
- In B2C tenant ? Manage ? Users
- Click "Create new user"
- Enter email and password
- Use for testing in Swagger

### Test Protected Endpoint:
1. Authorize in Swagger
2. Try GET /api/posts
3. Should work (if authenticated)

### Debug Issues:
- Check TenantId is correct format
- Verify ClientId matches app registration
- Ensure user flows exist
- Check browser console for errors

---

## ? Summary

**Code Status**: ? Updated & Ready  
**Swagger**: ? OAuth2 Configured  
**Build**: ? Successful  
**Region**: ? South India  

**What's Left**:
1. Update Tenant ID (1 min)
2. Create user flows (5 min)
3. Create secret (2 min)
4. Test (2 min)

**Total**: ~10 minutes to completion

---

**Ready to finish setup?** ?? Start with Step 1: Get Tenant ID

