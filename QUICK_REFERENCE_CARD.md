# ? QUICK REFERENCE CARD

**Status**: ? Ready to Update Tenant ID  
**Build**: ? Successful  
**Time Left**: ~15 minutes  

---

## ?? DO THIS NOW

### 1?? GET TENANT ID (2 min)

```
Azure Portal
  ?
Azure AD B2C
  ?
medhasyasmriti
  ?
Settings ? Properties
  ?
Copy Tenant ID
```

### 2?? UPDATE CONFIG (1 min)

**File**: `Medhasya.Smriti.Api/appsettings.json`

Find:
```json
"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"
```

Replace with:
```json
"TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

### 3?? CREATE FLOWS (5 min)

In B2C ? User flows, create:
- `B2C_1_SignUpSignIn`
- `B2C_1_PasswordReset`
- `B2C_1_EditProfile`

### 4?? CREATE SECRET (2 min)

Portal ? App registrations ? Certificates ? New secret

### 5?? SET SECRET (1 min)

```bash
cd Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:ClientSecret" "SECRET"
```

### 6?? TEST (2 min)

```bash
dotnet run --project Medhasya.Smriti.Api
```

Go to: `https://localhost:5001/swagger`

Click: **Authorize** ? Sign in ? Test

---

## ?? CURRENT VALUES

```
Instance: https://medhasyasmriti.b2clogin.com ?
ClientId: 31a49ad1-459e-4c3e-9336-b9f38c5a9867 ?
Domain: medhasyasmriti.onmicrosoft.com ?
TenantId: YOUR_TENANT_ID_HERE ?
Secret: SET_VIA_USER_SECRETS ?
```

---

## ?? TEST COMMANDS

```bash
# Build
dotnet build

# Run
dotnet run --project Medhasya.Smriti.Api

# Test (different terminal)
dotnet test "Medhasya.Smriti.Api.UnitTest"

# Verify secrets
dotnet user-secrets list
```

---

## ?? GUIDES

- **Quick**: QUICK_COMMANDS.md
- **Visual**: VISUAL_SETUP_GUIDE.md
- **Full**: FINAL_SETUP_GUIDE.md
- **Index**: SETUP_INDEX.md

---

## ? TOTAL TIME

```
Get Tenant ID: 2 min
Update Config:    1 min
Create Flows:     5 min
Create Secret:    2 min
Set Secret:       1 min
Build & Run:      2 min
Test:  2 min
???????????????????????
TOTAL:  15 min
```

---

**You're 15 minutes away from completion!** ??

