# ?? AUTOMATED AZURE B2C SETUP

**Status**: ? **Ready to Run**  
**Time**: 20-30 minutes  
**Complexity**: Beginner-Friendly  

---

## Overview

I've created **automated scripts** to set up your Azure B2C account. You just need to:

1. ? Have Azure CLI installed
2. ? Run the script
3. ? Follow the prompts
4. ? Update your configuration

**That's it!** No manual Azure Portal clicks needed (mostly).

---

## Prerequisites

### Step 1: Install Azure CLI

**Windows:**
```powershell
# Using Chocolatey
choco install azure-cli

# Or download from
https://aka.ms/installazurecliwindows
```

**macOS:**
```bash
brew install azure-cli
```

**Linux:**
```bash
curl -sL https://aka.ms/InstallAzureCLIDeb | sudo bash
```

**Verify Installation:**
```bash
az --version
```

### Step 2: Verify You Have Git

```bash
git --version
```

---

## Running the Setup Script

### Option 1: Windows PowerShell (Recommended for Windows Users)

1. **Open PowerShell as Administrator**
   - Press `Windows + X`
   - Select "Windows PowerShell (Admin)"

2. **Navigate to project directory**
   ```powershell
   cd C:\Users\Anika\source\repos\Medhasya.Smriti
   ```

3. **Run the script**
   ```powershell
   .\setup-azure-b2c.ps1
   ```

4. **When prompted, login to Azure**
   - Browser will open automatically
   - Sign in with your Azure account
   - Authorize the Azure CLI

5. **Wait for completion**
   - Script will create everything
   - Credentials file will open automatically
 - Takes 5-15 minutes for tenant creation

### Option 2: Bash (macOS/Linux or Windows with Git Bash)

1. **Open Terminal/Git Bash**

2. **Navigate to project directory**
   ```bash
   cd C:\Users\Anika\source\repos\Medhasya.Smriti
   # or on Mac/Linux:
   cd ~/path/to/Medhasya.Smriti
```

3. **Make script executable**
   ```bash
   chmod +x setup-azure-b2c.sh
   ```

4. **Run the script**
   ```bash
   ./setup-azure-b2c.sh
   ```

5. **Follow prompts and login when asked**

---

## What the Script Does

### Automatically Creates:

? **Azure Resource Group**
   - Container for your resources

? **Azure B2C Tenant**
   - Your identity service
   - Takes 5-15 minutes

? **Application Registration**
   - Your API app
   - Gets Client ID

? **Client Secret**
   - Used for authentication
   - Generated automatically

? **Service Principal**
   - Permissions for the app

? **Credentials File**
   - All values saved to: `azure-b2c-credentials.txt`
   - Ready to use

---

## After Script Completes

### Step 1: Check the Credentials File

The script creates `azure-b2c-credentials.txt` with all your values:

```
Tenant Name: medhasyasmriti
Client ID: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
Client Secret: xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
Instance: https://medhasyasmriti.b2clogin.com
```

**?? IMPORTANT**: Do NOT commit this file to Git!

### Step 2: Update Your Configuration

Copy the values from `azure-b2c-credentials.txt` and update:

**File**: `Medhasya.Smriti.Api/appsettings.json`

```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "YOUR-TENANT-ID-FROM-FILE",
    "ClientId": "YOUR-CLIENT-ID-FROM-FILE",
    "Domain": "medhasyasmriti.onmicrosoft.com",
    "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",
    "ResetPasswordPolicyId": "B2C_1_PasswordReset",
    "EditProfilePolicyId": "B2C_1_EditProfile"
  }
}
```

### Step 3: Set User Secrets

```bash
# Navigate to API project
cd Medhasya.Smriti.Api

# Set the client secret (from credentials file)
dotnet user-secrets set "AzureB2C:ClientSecret" "YOUR-CLIENT-SECRET-FROM-FILE"

# Verify
dotnet user-secrets list
```

### Step 4: Create User Flows (Azure Portal)

Go to [Azure Portal](https://portal.azure.com):

1. **Search**: "User flows"
2. **Create 3 flows**:

**Flow 1: Sign-Up/Sign-In**
- Name: `B2C_1_SignUpSignIn`
- Type: "Sign up and sign in"
- Email signup enabled
- Collect: Display Name, Given Name, Surname
- Include claims: Email, Display Name, Object ID

**Flow 2: Password Reset**
- Name: `B2C_1_PasswordReset`
- Type: "Password reset"
- Email address reset enabled

**Flow 3: Profile Edit**
- Name: `B2C_1_EditProfile`
- Type: "Profile editing"
- Collect: Display Name, Given Name, Surname

---

## Verification

### Check Everything Works

```bash
# Build the solution
dotnet build

# Run the API
dotnet run --project Medhasya.Smriti.Api

# Navigate to Swagger
# Go to: https://localhost:5001/swagger

# Click "Authorize"
# Should redirect to Azure B2C login
# Sign up with test email
# Authorized! ?
```

---

## Troubleshooting

### Issue: "Azure CLI not found"
**Solution:**
- Install Azure CLI: https://aka.ms/installazurecliwindows
- Restart PowerShell after installation
- Run: `az --version` to verify

### Issue: "Subscription not found"
**Solution:**
- Run: `az account list` to see your subscriptions
- Ensure you have an active Azure subscription

### Issue: "Tenant creation failed"
**Solution:**
- Check domain name is unique (try different name if needed)
- Wait 5-15 minutes, it takes time
- Check regional availability

### Issue: "Client secret not created"
**Solution:**
- Manually create in Azure Portal
- Go to: App Registrations > Your App > Certificates & Secrets
- Click "New client secret"
- Copy the value immediately

### Issue: "PowerShell execution policy"
**Solution:**
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

---

## File Locations

After running the script, you'll have:

| File | Location | Purpose |
|------|----------|---------|
| Credentials | `azure-b2c-credentials.txt` | All your B2C settings |
| Configuration | `Medhasya.Smriti.Api/appsettings.json` | App settings |
| Secrets | User Secrets Store | Client secret (secure) |

---

## Security Notes

### Keep Secret Safe:

? **Do:**
- Store `azure-b2c-credentials.txt` securely
- Use User Secrets for development
- Use Azure Key Vault for production
- Rotate secrets regularly

? **Don't:**
- Commit credentials to Git
- Share your client secret
- Use same secret in multiple environments
- Store secrets in config files

### Add to .gitignore

```
# Add to Medhasya.Smriti/.gitignore
azure-b2c-credentials.txt
```

---

## Time Estimate

| Step | Time |
|------|------|
| Script setup | 2 minutes |
| Azure login | 2 minutes |
| Resource creation | 2 minutes |
| Tenant creation | 5-15 minutes |
| App registration | 1 minute |
| User secrets | 2 minutes |
| Create user flows | 5 minutes |
| **Total** | **20-30 minutes** |

---

## Next Steps After Setup

1. ? Run setup script
2. ? Update configuration
3. ? Create user flows
4. ? [Local testing](#verification)
5. ? Deploy to Azure

---

## Support Resources

- ?? [Azure CLI Docs](https://learn.microsoft.com/cli/azure/)
- ?? [Azure B2C Docs](https://learn.microsoft.com/azure/active-directory-b2c/)
- ?? [Troubleshooting](https://learn.microsoft.com/azure/active-directory-b2c/troubleshoot)

---

## Quick Reference

### PowerShell Script Location
```
C:\Users\Anika\source\repos\Medhasya.Smriti\setup-azure-b2c.ps1
```

### Bash Script Location
```
C:\Users\Anika\source\repos\Medhasya.Smriti\setup-azure-b2c.sh
```

### Run PowerShell Script
```powershell
.\setup-azure-b2c.ps1
```

### Run Bash Script
```bash
./setup-azure-b2c.sh
```

---

## Success Indicators

? **You'll know it worked when:**

1. Credentials file created
2. All values populated (Tenant ID, Client ID, etc.)
3. No errors in script output
4. Can build application: `dotnet build`
5. Can run application: `dotnet run --project Medhasya.Smriti.Api`
6. Swagger authorize works
7. Can sign up on B2C login page

---

## Ready to Get Started?

### ?? Windows Users (PowerShell)
```powershell
cd C:\Users\Anika\source\repos\Medhasya.Smriti
.\setup-azure-b2c.ps1
```

### ?? Mac/Linux Users (Bash)
```bash
cd ~/path/to/Medhasya.Smriti
chmod +x setup-azure-b2c.sh
./setup-azure-b2c.sh
```

---

**Status**: Scripts Ready ?
**Next Step**: Run the script ??  
**Good Luck!** ??

