# ?? AZURE B2C QUICK START (5-Minute Overview)

**Goal**: Understand what you need to do  
**Time**: 5 minutes  
**Status**: Ready  

---

## The Big Picture

You're integrating **Azure B2C** (Azure's identity service) with your **Medhasya.Smriti** application.

### What is Azure B2C?
- Managed authentication service
- Handles user sign-up, sign-in, password reset
- Works with your .NET 9 API
- No need to build authentication yourself

### What You'll Do
1. Create an Azure B2C tenant (5-10 minutes)
2. Register your application (5 minutes)
3. Create user flows (10 minutes)
4. Update your app configuration (5 minutes)
5. Test locally (5 minutes)

**Total Time**: ~45 minutes

---

## Your Action Items (In Order)

### Step 1: Create Azure B2C Tenant (5-10 min)
```
Go to: https://portal.azure.com
Create resource ? Azure AD B2C
Organization name: MedhasyaSmriti
Domain: medhasyasmriti (must be unique)
? Click Create
? Wait 5-10 minutes
? Done
```

**Save These Values:**
- Tenant ID
- Tenant Name: `medhasyasmriti`

### Step 2: Register Application (5 min)
```
Search: App registrations
New registration
Name: Medhasya.Smriti.Api
Redirect URI: https://localhost:5001/signin-oidc
? Click Register
? Done
```

**Save These Values:**
- Application (Client) ID
- Directory (Tenant) ID
- Create client secret immediately and copy it

### Step 3: Create User Flows (10 min)
```
Search: User flows
Create 3 flows:
1. "Sign up and sign in" ? B2C_1_SignUpSignIn
2. "Password reset" ? B2C_1_PasswordReset
3. "Profile editing" ? B2C_1_EditProfile

For each:
- Add email attribute
- Add sign-in/display name attributes
- Save claims
? Done
```

### Step 4: Update Your App Configuration (5 min)
```
Edit: Medhasya.Smriti.Api/appsettings.json

Update these values in "AzureB2C" section:
- Instance: https://medhasyasmriti.b2clogin.com
- TenantId: (from step 1)
- ClientId: (from step 2)
- Domain: medhasyasmriti.onmicrosoft.com

Then run in terminal:
cd Medhasya.Smriti.Api

dotnet user-secrets set "AzureB2C:ClientSecret" "your-secret-from-step-2"
dotnet user-secrets set "AzureB2C:Instance" "https://medhasyasmriti.b2clogin.com"
dotnet user-secrets set "AzureB2C:TenantId" "your-tenant-id"
dotnet user-secrets set "AzureB2C:ClientId" "your-client-id"

? Done
```

### Step 5: Test (5 min)
```
Run your app:
dotnet run --project Medhasya.Smriti.Api

Go to: https://localhost:5001/swagger
Click "Authorize"
Sign up with test email
Try a protected endpoint
? Done
```

---

## Where to Find Everything

| What You Need | Where to Find It | Document |
|---|---|---|
| Detailed step-by-step guide | Full setup guide | [AZURE_B2C_ACCOUNT_CREATION_GUIDE.md](AZURE_B2C_ACCOUNT_CREATION_GUIDE.md) |
| Checklist to track progress | Checkbox list | [AZURE_B2C_SETUP_CHECKLIST.md](AZURE_B2C_SETUP_CHECKLIST.md) |
| Code implementation | Already done ? | [Program.cs](../Medhasya.Smriti.Api/Program.cs) |
| Configuration | Already done ? | [appsettings.json](../Medhasya.Smriti.Api/appsettings.json) |
| Troubleshooting | Full setup guide | [AZURE_B2C_ACCOUNT_CREATION_GUIDE.md#troubleshooting](AZURE_B2C_ACCOUNT_CREATION_GUIDE.md) |

---

## Values You'll Collect

Keep these safe (don't commit to git):

```
Organization Name: MedhasyaSmriti
Domain: medhasyasmriti

Tenant ID: ________________________
Client ID: ________________________
Client Secret: ________________________

Redirect URI: https://localhost:5001/signin-oidc
```

---

## Files Already Updated For You ?

The code is already ready! These files have been updated:

- ? `Program.cs` - OpenID Connect configured
- ? `PostsController.cs` - Authentication added
- ? `UsersController.cs` - Authentication added
- ? `appsettings.json` - B2C section added
- ? Unit tests - Updated and passing (26/26)

You just need to:
1. Create the Azure B2C resources
2. Add your credentials to the config
3. Test it works

---

## Current Status

```
Code Implementation: ? DONE
Unit Tests: ? PASSING (26/26)
Build: ? SUCCESSFUL
API Code: ? READY

Azure B2C Setup: ? YOUR TURN (start here)
Local Testing: ? AFTER SETUP
Deployment: ? AFTER TESTING
```

---

## Common Issues & Fixes

| Issue | Fix |
|---|---|
| "Tenant not found" | Use correct tenant name: `medhasyasmriti` |
| "Client ID invalid" | Copy exact Client ID from Azure portal |
| "Redirect URI mismatch" | Exact match: `https://localhost:5001/signin-oidc` |
| "Secret expired" | Create new secret in Azure portal |
| "Can't find user flows" | Create all 3 flows: SignUpSignIn, PasswordReset, EditProfile |

---

## You're Not Alone

If you get stuck:
1. Check [AZURE_B2C_ACCOUNT_CREATION_GUIDE.md](AZURE_B2C_ACCOUNT_CREATION_GUIDE.md) - detailed steps
2. Check [AZURE_B2C_SETUP_CHECKLIST.md](AZURE_B2C_SETUP_CHECKLIST.md) - checklist format
3. Check Troubleshooting section in guide
4. Check Azure B2C documentation

---

## Next: Detailed Guide

Ready to get started?

?? **[Go to Detailed Setup Guide](AZURE_B2C_ACCOUNT_CREATION_GUIDE.md)**

Or use the checklist format:

?? **[Go to Setup Checklist](AZURE_B2C_SETUP_CHECKLIST.md)**

---

## Success Checklist

When complete, you should have:

- ? Azure B2C tenant created
- ? Application registered
- ? 3 user flows created
- ? App configuration updated
- ? Secrets configured
- ? Application starts without errors
- ? Swagger authorize button works
- ? Can sign up/sign in
- ? Can call protected endpoints
- ? Tests still pass (26/26)

---

## Time Estimate

| Step | Time |
|---|---|
| Create tenant | 5-10 min |
| Register app | 5 min |
| Create flows | 10 min |
| Configure app | 5 min |
| Test | 5 min |
| **Total** | **~45 min** |

---

**Status**: Ready to Start  
**Your Next Step**: [Detailed Setup Guide](AZURE_B2C_ACCOUNT_CREATION_GUIDE.md)  
**Good Luck!** ??

