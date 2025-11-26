# ? QUICK COMMANDS - UPDATE & TEST

**Status**: Ready to Execute  
**Time**: ~15 minutes  

---

## ?? WHAT TO DO

### 1?? GET TENANT ID (2 min)

Go to: https://portal.azure.com

Navigate to:
```
Azure AD B2C ? medhasyasmriti ? Settings ? Properties
```

Copy: **Tenant ID** (looks like: `a1b2c3d4-e5f6-7890-abcd-ef1234567890`)

---

### 2?? UPDATE appsettings.json (1 min)

**File**: `Medhasya.Smriti.Api/appsettings.json`

Replace this line:
```json
"TenantId": "REPLACE_WITH_YOUR_TENANT_ID",
```

With:
```json
"TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
```

(Use YOUR tenant ID from Step 1)

---

### 3?? CREATE 3 USER FLOWS (5 min)

In Azure Portal, create:

- `B2C_1_SignUpSignIn` (Sign up and sign in)
- `B2C_1_PasswordReset` (Password reset)
- `B2C_1_EditProfile` (Profile editing)

---

### 4?? CREATE CLIENT SECRET (2 min)

In Azure Portal:
```
App registrations ? Medhasya.Smriti.Api
? Certificates & secrets
? New client secret
? Copy the value
```

---

### 5?? SET SECRET (1 min)

```bash
cd Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:ClientSecret" "YOUR_SECRET_HERE"
```

---

### 6?? BUILD & RUN (2 min)

```bash
dotnet build
dotnet run --project Medhasya.Smriti.Api
```

---

### 7?? TEST SWAGGER (2 min)

1. Open: `https://localhost:5001/swagger`
2. Click: **Authorize**
3. Click: **Authorize** (in dialog)
4. Sign in with B2C
5. Try: GET /api/posts
6. ? Should work!

---

## ?? COPY-PASTE VALUES

### Current Configuration:
```
Instance: https://medhasyasmriti.b2clogin.com ?
Domain: medhasyasmriti.onmicrosoft.com ?
ClientId: 31a49ad1-459e-4c3e-9336-b9f38c5a9867 ?
TenantId: REPLACE_WITH_YOUR_TENANT_ID ? Update this
ClientSecret: SET VIA USER SECRETS ? Create & set
```

---

## ? BUILD STATUS

? **Build Successful**
- 0 Errors
- 0 Warnings
- All projects compiled

---

## ?? START NOW

### Step 1: Get Tenant ID
?? Go to Azure Portal

### Step 2: Update Config
?? Edit appsettings.json

### Step 3: Create Flows
?? 3 user flows in portal

### Step 4-7: Test
?? Run & test Swagger

---

**Total Time**: 15 minutes ?

