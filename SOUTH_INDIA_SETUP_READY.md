# ?? RUN AZURE B2C SETUP - SOUTH INDIA REGION

**Status**: ? **Ready to Execute**  
**Region**: South India (southindia)
**Data Residency**: IN (India)  
**Time**: 30 minutes  

---

## ? Scripts Updated for South India

Both scripts have been updated to use **South India** region:

- ? `setup-azure-b2c.ps1` - PowerShell (Windows)
- ? `setup-azure-b2c.sh` - Bash (Mac/Linux)

---

## ?? Run Now (Windows PowerShell)

### Step 1: Open PowerShell as Administrator

- Press `Windows + X`
- Select "Windows PowerShell (Admin)"

### Step 2: Navigate to Project

```powershell
cd C:\Users\Anika\source\repos\Medhasya.Smriti
```

### Step 3: Run the Script

```powershell
.\setup-azure-b2c.ps1
```

### Step 4: Follow the Prompts

When prompted:
1. ? Azure login window will open automatically
2. ? Sign in with your Azure account
3. ? Script will create everything
4. ? Credentials file will open automatically

---

## ?? Run Now (Mac/Linux Bash)

### Step 1: Open Terminal

### Step 2: Navigate to Project

```bash
cd ~/path/to/Medhasya.Smriti
```

### Step 3: Make Script Executable

```bash
chmod +x setup-azure-b2c.sh
```

### Step 4: Run the Script

```bash
./setup-azure-b2c.sh
```

### Step 5: Follow the Prompts

When prompted:
1. ? Azure login will open
2. ? Sign in with your account
3. ? Script will create everything
4. ? View the credentials file

---

## ?? Region Details

### What's Been Set:

? **Region**: South India (southindia)
? **Data Residency**: IN (India)
? **Resource Group**: medhasya-b2c-rg in South India
? **B2C Tenant**: medhasyasmriti in South India

### Benefits:

- ? Data stored in India
- ? Compliant with Indian data regulations
- ? Lower latency for Indian users
- ? Optimized for your region

---

## ?? What to Expect

| Step | Duration | What Happens |
|------|----------|--------------|
| Script starts | 1 min | Checks Azure CLI |
| Login | 2 min | Opens browser |
| Resource creation | 2 min | Creates resource group |
| Tenant creation | 5-15 min | Creates B2C tenant |
| App registration | 1 min | Registers application |
| Secret creation | 1 min | Generates secret |
| Credentials file | 1 min | Opens and saves |
| **Total** | **~20-30 min** | |

---

## ?? After Script Completes

### You'll Get:

1. ? `azure-b2c-credentials.txt` file (opens automatically)
2. ? All configuration values ready to copy
3. ? Region confirmed as South India
4. ? Data residency confirmed as IN

### File Contents:

```
Tenant Name: medhasyasmriti
Tenant ID: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
Client ID: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
Client Secret: xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
Instance: https://medhasyasmriti.b2clogin.com
Region: South India (southindia)
Data Residency: IN (India)
```

---

## ?? Next Steps (After Script)

### 1. Copy Configuration (2 min)

Edit: `Medhasya.Smriti.Api/appsettings.json`

Replace with values from credentials file:
```json
"AzureB2C": {
  "Instance": "https://medhasyasmriti.b2clogin.com",
  "TenantId": "[FROM FILE]",
  "ClientId": "[FROM FILE]",
  "Domain": "medhasyasmriti.onmicrosoft.com"
}
```

### 2. Set Client Secret (1 min)

```bash
cd Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:ClientSecret" "[PASTE FROM FILE]"
```

### 3. Create User Flows (5 min)

Go to [Azure Portal](https://portal.azure.com):
1. Search "User flows"
2. Create 3 flows:
   - `B2C_1_SignUpSignIn`
   - `B2C_1_PasswordReset`
   - `B2C_1_EditProfile`

### 4. Test (2 min)

```bash
dotnet run --project Medhasya.Smriti.Api
# Visit: https://localhost:5001/swagger
# Click Authorize ? Sign up
# ? Success!
```

---

## ?? Important Notes

### Security:
- ? Never commit `azure-b2c-credentials.txt` to Git
- ? Keep client secret safe
- ? Use User Secrets (not config files)

### Region:
- ? Everything in South India
- ? Data stored in India
- ? No international data transfer

### Files:
```
Script: C:\Users\Anika\source\repos\Medhasya.Smriti\setup-azure-b2c.ps1
Credentials: C:\Users\Anika\source\repos\Medhasya.Smriti\azure-b2c-credentials.txt
Config: C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Api\appsettings.json
```

---

## ?? Troubleshooting

| Issue | Fix |
|-------|-----|
| "Azure CLI not found" | Install from: https://aka.ms/installazurecliwindows |
| Script won't run | `Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser` |
| "Region not available" | Script will auto-retry, be patient |
| "Tenant name taken" | Try a different suffix (e.g., medhasyasmriti2) |

---

## ? Success Indicators

The script succeeded when you see:

? No errors in console output
? "? Azure B2C Setup Complete - South India Region!"
? Credentials file opens automatically
? All values populated (Tenant ID, Client ID, etc.)
? Region shows: "South India (southindia)"
? Data Residency shows: "IN (India)"

---

## ?? Script Regions Updated

| Component | Old Region | New Region |
|-----------|-----------|-----------|
| Resource Group | eastus | **southindia** |
| B2C Tenant | eastus | **southindia** |
| Data Residency | US | **IN (India)** |

---

## ?? Quick Start Commands

### Copy & Paste for Windows PowerShell:

```powershell
cd C:\Users\Anika\source\repos\Medhasya.Smriti
.\setup-azure-b2c.ps1
```

### Copy & Paste for Bash:

```bash
cd ~/path/to/Medhasya.Smriti && chmod +x setup-azure-b2c.sh && ./setup-azure-b2c.sh
```

---

## ?? Ready?

### Windows:
?? Open PowerShell as Admin ? Run: `.\setup-azure-b2c.ps1`

### Mac/Linux:
?? Open Terminal ? Run: `./setup-azure-b2c.sh`

---

## ?? Questions?

See documentation:
- [AUTOMATED_SETUP_GUIDE.md](AUTOMATED_SETUP_GUIDE.md) - Detailed guide
- [QUICK_REFERENCE.md](QUICK_REFERENCE.md) - Quick reference
- [AUTOMATED_SETUP_START_HERE.md](AUTOMATED_SETUP_START_HERE.md) - Full overview

---

**Status**: ? Scripts Updated for South India  
**Region**: South India (southindia)  
**Data Residency**: IN (India)  
**Ready to Run**: YES ??

