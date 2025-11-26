# ? SOUTH INDIA SETUP - COPY & PASTE COMMANDS

**Status**: ? Ready to Run  
**Region**: South India  
**Time**: 30 minutes  

---

## ?? Windows PowerShell (Fastest)

### Copy this entire command block and paste it:

```powershell
# Navigate to project and run script
cd C:\Users\Anika\source\repos\Medhasya.Smriti
.\setup-azure-b2c.ps1
```

**That's it!** Script will:
- ? Check Azure CLI
- ? Open Azure login
- ? Create resources in South India
- ? Generate credentials file
- ? Open file automatically

---

## ?? Mac/Linux Bash

### Copy this entire command block and paste it:

```bash
# Navigate to project and run script
cd ~/path/to/Medhasya.Smriti
chmod +x setup-azure-b2c.sh
./setup-azure-b2c.sh
```

**That's it!** Script will do everything automatically.

---

## ?? After Script Completes

### 1. Copy Config Values (from `azure-b2c-credentials.txt`)

Replace in `Medhasya.Smriti.Api/appsettings.json`:

```json
"AzureB2C": {
  "Instance": "https://medhasyasmriti.b2clogin.com",
  "TenantId": "[YOUR-TENANT-ID-FROM-FILE]",
  "ClientId": "[YOUR-CLIENT-ID-FROM-FILE]",
  "Domain": "medhasyasmriti.onmicrosoft.com",
  "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",
  "ResetPasswordPolicyId": "B2C_1_PasswordReset",
  "EditProfilePolicyId": "B2C_1_EditProfile"
}
```

### 2. Set Client Secret

```bash
cd Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:ClientSecret" "[YOUR-CLIENT-SECRET-FROM-FILE]"
```

### 3. Verify Secrets Are Set

```bash
dotnet user-secrets list
```

Should show:
```
AzureB2C:ClientSecret = xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
```

---

## ?? Test It Works

```bash
# Run the application
dotnet run --project Medhasya.Smriti.Api

# Visit in browser
https://localhost:5001/swagger

# Click "Authorize" button
# Should redirect to B2C login
# Sign up with email
# ? Success!
```

---

## ? Verification Checklist

After running script, verify:

- [ ] Script completed without errors
- [ ] `azure-b2c-credentials.txt` created
- [ ] File shows "Region: South India"
- [ ] File shows "Data Residency: IN (India)"
- [ ] All values populated (Tenant ID, Client ID, Secret)
- [ ] Updated `appsettings.json`
- [ ] Set user secrets
- [ ] Application builds: `dotnet build`
- [ ] Application runs: `dotnet run`
- [ ] Swagger authorize works

---

## ?? Script Regions

**Updated for South India:**

| Item | Value |
|------|-------|
| Region | southindia |
| Data Residency | IN (India) |
| Resource Group | medhasya-b2c-rg |
| Tenant Name | medhasyasmriti |
| Location | South India |

---

## ?? Security Reminders

```bash
# Add to .gitignore to prevent accidental commit
echo "azure-b2c-credentials.txt" >> .gitignore
```

---

## ?? Still Need Help?

See: [SOUTH_INDIA_SETUP_READY.md](SOUTH_INDIA_SETUP_READY.md)

---

**Ready?** Copy & paste the command for your OS above! ??

