# ? QUICK START - RUN THIS NOW

**Status**: Ready to execute  
**Time**: 30 minutes  
**Platform**: Windows, Mac, or Linux  

---

## The Fastest Way to Get Azure B2C Working

### Step 1: Install Azure CLI (5 min)

#### Windows:
```powershell
# Open PowerShell as Admin and run:
choco install azure-cli
# or download from: https://aka.ms/installazurecliwindows
```

#### Mac:
```bash
brew install azure-cli
```

#### Linux:
```bash
curl -sL https://aka.ms/InstallAzureCLIDeb | sudo bash
```

**Verify:**
```bash
az --version
```

---

### Step 2: Run Setup Script (20 min)

#### Windows PowerShell:
```powershell
# Open PowerShell as Administrator
cd C:\Users\Anika\source\repos\Medhasya.Smriti
.\setup-azure-b2c.ps1

# Follow the prompts!
# When Azure login appears - just login
# Script does everything else
```

#### Mac/Linux Bash:
```bash
cd ~/path/to/Medhasya.Smriti
chmod +x setup-azure-b2c.sh
./setup-azure-b2c.sh

# Follow the prompts!
```

---

### Step 3: Copy Credentials (2 min)

After script completes, a file opens: `azure-b2c-credentials.txt`

**Copy these values:**
```
Tenant ID: [COPY THIS]
Client ID: [COPY THIS]
Client Secret: [COPY THIS]
Instance: https://medhasyasmriti.b2clogin.com
```

---

### Step 4: Update Configuration (2 min)

**File**: `Medhasya.Smriti.Api/appsettings.json`

Replace:
```json
"AzureB2C": {
  "Instance": "https://medhasyasmriti.b2clogin.com",
  "TenantId": "[PASTE Tenant ID]",
  "ClientId": "[PASTE Client ID]",
  "Domain": "medhasyasmriti.onmicrosoft.com",
  "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",
  "ResetPasswordPolicyId": "B2C_1_PasswordReset",
  "EditProfilePolicyId": "B2C_1_EditProfile"
}
```

---

### Step 5: Set User Secret (1 min)

```bash
cd Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:ClientSecret" "[PASTE Client Secret]"
```

---

### Step 6: Create User Flows (5 min)

Go to [Azure Portal](https://portal.azure.com):

1. Search: "User flows"
2. Create 3 flows (names MUST match exactly):
   - `B2C_1_SignUpSignIn` (Sign up and sign in)
   - `B2C_1_PasswordReset` (Password reset)
   - `B2C_1_EditProfile` (Profile editing)

---

### Step 7: Test It Works (2 min)

```bash
# In Medhasya.Smriti.Api directory
dotnet run

# Navigate to: https://localhost:5001/swagger
# Click "Authorize" button
# Should redirect to B2C login
# ? Success!
```

---

## Troubleshooting Fast Fixes

| Problem | Fix |
|---------|-----|
| "Azure CLI not found" | Install from: https://aka.ms/installazurecliwindows |
| Script won't run | `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser` |
| "Login window didn't open" | Run: `az login` manually in another terminal |
| "Tenant creation failed" | Script will retry, just wait (takes 5-15 minutes) |
| "Can't find credentials file" | Look in: `Medhasya.Smriti` root directory |

---

## ?? Important Notes

### Security:
- ? Never commit `azure-b2c-credentials.txt` to Git
- ? Keep your client secret safe
- ? Use User Secrets, not config files for secrets

### File Paths (Windows):
```
Script: C:\Users\Anika\source\repos\Medhasya.Smriti\setup-azure-b2c.ps1
Config: C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Api\appsettings.json
Credentials: C:\Users\Anika\source\repos\Medhasya.Smriti\azure-b2c-credentials.txt
```

---

## That's It!

You now have:
? Azure B2C tenant
? Registered application
? Authentication configured
? API ready to use
? Tests still passing

**Next**: Test with: `dotnet run --project Medhasya.Smriti.Api`

---

## Still Have Questions?

?? **See full documentation**:
- [AUTOMATED_SETUP_GUIDE.md](AUTOMATED_SETUP_GUIDE.md) - Detailed walkthrough
- [AZURE_B2C_SETUP_CHECKLIST.md](AZURE_B2C_SETUP_CHECKLIST.md) - Step-by-step checklist
- [AZURE_B2C_QUICK_START.md](AZURE_B2C_QUICK_START.md) - Full overview

---

**Ready?** Run the script now! ??

