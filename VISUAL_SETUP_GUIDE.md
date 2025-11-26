# ?? VISUAL SETUP GUIDE - UPDATE & TEST

**Status**: Ready to Update Tenant ID  
**Difficulty**: ? Very Easy (5 minutes)  

---

## ?? STEP-BY-STEP VISUAL GUIDE

---

### ?? STEP 1: GET TENANT ID

#### Location 1: Azure Portal
```
https://portal.azure.com
    ?
Search: "Azure AD B2C"
    ?
Click your tenant: "medhasyasmriti"
    ?
Left sidebar ? Settings ? Properties
    ?
Find: "Tenant ID"
 ?
Copy the value
```

#### You'll See:
```
???????????????????????????????????????
? Tenant ID      ?
? a1b2c3d4-e5f6-7890-abcd-ef12345... ?
???????????????????????????????????????
```

---

### ?? STEP 2: UPDATE CONFIGURATION

#### File to Edit:
```
?? Medhasya.Smriti.Api
  ?? appsettings.json
```

#### Current:
```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "REPLACE_WITH_YOUR_TENANT_ID",  ? HERE
    "ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
    ...
  }
}
```

#### Update to:
```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",  ? PASTE HERE
  "ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
    ...
  }
}
```

---

### ?? STEP 3: CREATE USER FLOWS (in Portal)

#### Location: Azure Portal

```
Your B2C Tenant
    ?
Left sidebar ? User flows
  ?
New user flow
    ?
Select type and create
```

#### Create These 3 Flows:

**Flow 1:**
```
Type: Sign up and sign in
Name: B2C_1_SignUpSignIn
? Create
```

**Flow 2:**
```
Type: Password reset
Name: B2C_1_PasswordReset
? Create
```

**Flow 3:**
```
Type: Profile editing
Name: B2C_1_EditProfile
? Create
```

---

### ?? STEP 4: CREATE CLIENT SECRET (in Portal)

#### Location: Azure Portal

```
App registrations
    ?
Medhasya.Smriti.Api
    ?
Certificates & secrets
    ?
New client secret
    ?
Description: API Authentication
    ?
Expires: 24 months
    ?
Add
    ?
COPY the secret value immediately
```

#### You'll See:
```
????????????????????????????????????????
? Value        ?
? xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx?
? [Copy Button]  ?
????????????????????????????????????????
```

?? **Important**: Copy immediately, won't show again!

---

### ?? STEP 5: SET SECRET IN USER SECRETS

#### Terminal Command:

```bash
# Navigate to API project
cd Medhasya.Smriti.Api

# Set the secret
dotnet user-secrets set "AzureB2C:ClientSecret" "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx"

# Verify (optional)
dotnet user-secrets list
```

#### You'll See:
```
AzureB2C:ClientSecret = xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
```

---

### ??? STEP 6: BUILD & RUN

#### Build:
```bash
dotnet build
```

Expected output:
```
? Build succeeded
  0 Error(s)
  0 Warning(s)
```

#### Run:
```bash
dotnet run --project Medhasya.Smriti.Api
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
```

---

### ?? STEP 7: TEST SWAGGER

#### Open Browser:

```
1. Go to: https://localhost:5001/swagger
   ?
2. Look for: "Authorize" button (top right)
   ?
3. Click it
 ?
4. See: OAuth2 fields appear
   ?
5. Click: "Authorize" button in dialog
   ?
6. Redirected to: B2C login page
   ?
7. Sign in: With test account (or sign up)
   ?
8. Authorize: Application asking for permissions
   ?
9. Back to: Swagger (now authenticated!)
   ?
10. Try an endpoint: GET /api/posts
   ?
11. Should work: ? Success
```

---

## ?? Before & After

### BEFORE (No OAuth2):
```
Swagger UI
?? No "Authorize" button
?? Try any protected endpoint
?? Result: 401 Unauthorized
```

### AFTER (With OAuth2):
```
Swagger UI
?? "Authorize" button present
?? Click to login via B2C
?? Try protected endpoint
?? Result: ? Success
```

---

## ? FINAL CHECKLIST

```
Setup Complete When:

? Tenant ID found in portal
? TenantId updated in appsettings.json
? 3 user flows created:
  ? B2C_1_SignUpSignIn
  ? B2C_1_PasswordReset
  ? B2C_1_EditProfile
? Client secret created
? Secret set in user secrets
? Application builds successfully
? Application runs without errors
? Swagger loads at https://localhost:5001/swagger
? "Authorize" button visible
? Can click and login with B2C
? Protected endpoints work after auth
```

---

## ?? Quick Reference

| Item | Value | Where |
|------|-------|-------|
| Tenant ID | Find in portal | Settings > Properties |
| Client ID | 31a49ad1-459e-4c3e-9336-b9f38c5a9867 | Already set |
| Domain | medhasyasmriti.onmicrosoft.com | Already set |
| Instance | https://medhasyasmriti.b2clogin.com | Already set |
| Secret | Create in portal | App Registrations > Certificates |

---

## ?? TIME ESTIMATE

```
Step 1 (Get Tenant ID):      2 min  ?
Step 2 (Update Config):      1 min  ?
Step 3 (Create Flows):       5 min  ?
Step 4 (Create Secret):      2 min  ?
Step 5 (Set Secret):         1 min  ?
Step 6 (Build & Run):        2 min  ?
Step 7 (Test):        2 min  ?
         ???????????????
TOTAL:  15 min  ?
```

---

## ?? START HERE

?? **STEP 1**: Go to [Azure Portal](https://portal.azure.com)  
?? Find your **Tenant ID**  
?? Come back and update `appsettings.json`  
?? Continue through steps 2-7

---

**Ready?** Get your Tenant ID now! ?

