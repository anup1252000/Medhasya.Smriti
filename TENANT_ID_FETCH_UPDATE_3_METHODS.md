# ?? TENANT ID FETCH & UPDATE - 3 METHODS

**Status**: Ready to Execute  
**Time**: 5-10 minutes  
**File to Update**: `Medhasya.Smriti.Api/appsettings.json`  

---

## ?? CURRENT STATE

### Current Configuration:
```json
"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"
```

### What You Need:
A valid Azure B2C Tenant ID in format: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`

---

## ?? METHOD 1: AZURE PORTAL (Easiest)

### Step 1: Open Azure Portal
```
URL: https://portal.azure.com
Login: Anika_Hosur@outlook.com
```

### Step 2: Navigate to B2C
```
Search Bar (top): "Azure AD B2C"
Click Result
```

### Step 3: Find Your Tenant
```
You should see: medhasyasmriti
Click on it
```

### Step 4: Get Tenant ID
```
Left sidebar: "Settings"
Then: "Properties"
Look for: "Tenant ID"
Click copy icon OR select & copy
```

### Step 5: You Now Have
```
Format: a1b2c3d4-e5f6-7890-abcd-ef1234567890
Copy this value
```

---

## ?? METHOD 2: POWERSHELL SCRIPT (Automated)

### Option A: With PowerShell

```powershell
# Navigate to project root
cd C:\Users\Anika\source\repos\Medhasya.Smriti

# Run the script (will fetch from Azure automatically)
.\Update-TenantId.ps1

# Or provide Tenant ID directly
.\Update-TenantId.ps1 -TenantId "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

### What the Script Does:
1. Fetches Tenant ID from Azure (if not provided)
2. Validates the format
3. Updates appsettings.json
4. Verifies the change
5. Shows confirmation

### Example Output:
```
? Successfully fetched Tenant ID: a1b2c3d4-e5f6-7890-abcd-ef1234567890
? Tenant ID format is valid
? Found appsettings.json
? Updated Tenant ID in memory
? Saved updated appsettings.json
? Verified: Tenant ID correctly saved

SUMMARY
  File: Medhasya.Smriti.Api/appsettings.json
  Tenant ID: a1b2c3d4-e5f6-7890-abcd-ef1234567890
  Status: ? Successfully Updated
```

---

## ?? METHOD 3: AZURE CLI (Command Line)

### Step 1: Get Tenant ID
```bash
az ad b2c show --name medhasyasmriti --query id -o tsv
```

### Output:
```
a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

### Step 2: Copy the Output

### Step 3: Update appsettings.json (Manual)
Replace:
```json
"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"
```

With:
```json
"TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

---

## ?? METHOD 4: MANUAL UPDATE IN VS CODE/VISUAL STUDIO

### Step 1: Fetch Tenant ID
- Use Method 1 or 3 above to get Tenant ID
- Copy it

### Step 2: Open File
- Solution Explorer
- Navigate: `Medhasya.Smriti.Api`
- Open: `appsettings.json`

### Step 3: Find Line
- Look for: `"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"`
- It's on line ~4

### Step 4: Replace Value
- Delete: `REPLACE_WITH_YOUR_TENANT_ID`
- Type: Your Tenant ID
- Example: `a1b2c3d4-e5f6-7890-abcd-ef1234567890`

### Step 5: Save
- Press: `Ctrl+S`

### Step 6: Result
```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",  ? UPDATED
"ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
    ...
  }
}
```

---

## ? VERIFICATION

### After Updating, Verify:

```bash
# Build the project
cd Medhasya.Smriti.Api
dotnet build

# Expected:
# Build succeeded
# 0 Error(s)
# 0 Warning(s)
```

### Check File Content:
```bash
# View the updated file
Get-Content Medhasya.Smriti.Api/appsettings.json | Select-String "TenantId"

# Should show:
# "TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

---

## ?? WHICH METHOD TO USE?

### Use Method 1 (Portal) If:
- You're comfortable with Azure Portal
- You want visual confirmation
- You're manually checking everything

### Use Method 2 (Script) If:
- You want automation
- You have PowerShell available
- You want one-command update

### Use Method 3 (CLI) If:
- You prefer command line
- You have Azure CLI installed
- You want to verify multiple times

### Use Method 4 (Manual) If:
- You prefer doing it yourself
- You already know your Tenant ID
- You want complete control

---

## ?? STEP-BY-STEP WORKFLOW

### Recommended Order:

```
1. Get Tenant ID (Choose Method 1, 2, or 3)
   ?
2. Copy/Save the Tenant ID
   ?
3. Update appsettings.json (Use your preferred method)
   ?
4. Verify the update
   ?
5. Build project to confirm no errors
   ?
6. Proceed to next step (Create User Flows)
```

---

## ?? IMPORTANT NOTES

### Format Check
? Should be: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`
? Should have: 4 hyphens
? Should be: 36 characters total
? Should NOT be: `REPLACE_WITH_YOUR_TENANT_ID`

### Common Issues

| Issue | Solution |
|-------|----------|
| Script says "permission denied" | Run PowerShell as Administrator |
| Azure CLI not found | Install from https://aka.ms/installazurecliwindows |
| "B2C tenant not found" | Verify tenant name is correct |
| Can't find in portal | Make sure you're in correct B2C tenant |
| Extra spaces in ID | Remove leading/trailing spaces |

---

## ?? TROUBLESHOOTING

### Script Fails: "Azure CLI not installed"
```bash
# Install Azure CLI
# Windows: Download from https://aka.ms/installazurecliwindows
# Or use: choco install azure-cli
```

### Script Fails: "Tenant not found"
```bash
# Verify you're logged in
az login

# Verify tenant exists
az ad b2c list

# Should see: medhasyasmriti
```

### Manual Update Doesn't Work
1. Make sure file is: `Medhasya.Smriti.Api/appsettings.json`
2. Make sure not editing: `appsettings.Development.json`
3. Make sure JSON is valid (use JSON formatter)
4. Verify you saved the file (Ctrl+S)

---

## ?? SUPPORT

**Need help?** Check:
- [FETCH_AND_UPDATE_TENANT_ID.md](FETCH_AND_UPDATE_TENANT_ID.md) - Detailed guide
- [GET_TENANT_ID_GUIDE.md](GET_TENANT_ID_GUIDE.md) - Finding Tenant ID
- Azure Portal: https://portal.azure.com

---

## ? SUCCESS CRITERIA

You'll know it's done when:

? Tenant ID is replaced in appsettings.json
? Format is valid (GUID format)
? No placeholder text remaining
? File is saved
? Build succeeds (0 errors)
? Configuration shows actual ID (not placeholder)

---

## ?? NEXT STEPS

After Tenant ID is updated:

1. ? Create 3 User Flows (5 min)
2. ? Create Client Secret (2 min)
3. ? Set User Secret (1 min)
4. ? Build & Run (2 min)
5. ? Test Swagger (2 min)

---

**Choose your method above and update your Tenant ID now!** ??

