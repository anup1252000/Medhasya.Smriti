# ?? TENANT ID UPDATE - COMPREHENSIVE GUIDE

**Status**: Ready to Execute  
**Time**: 5-10 minutes  
**Difficulty**: ? Easy  

---

## ?? YOUR TASK

Update the `TenantId` in `Medhasya.Smriti.Api/appsettings.json` with your actual Azure B2C Tenant ID.

**Current**: `"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"`  
**Target**: `"TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"` (your actual ID)

---

## ?? QUICK START (3 STEPS)

### Step 1: Get Tenant ID (2 min)
1. Go to: https://portal.azure.com
2. Search: "Azure AD B2C"
3. Click your tenant: medhasyasmriti
4. Settings ? Properties
5. Copy the "Tenant ID" value

### Step 2: Update File (2 min)
1. Open: `Medhasya.Smriti.Api/appsettings.json`
2. Find: `"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"`
3. Replace with your Tenant ID
4. Save (Ctrl+S)

### Step 3: Verify (1 min)
```bash
dotnet build
# Expected: Build succeeded (0 errors)
```

---

## ?? CHOOSE YOUR GUIDE

| Guide | Style | Time | Best For |
|-------|-------|------|----------|
| [MANUAL_TENANT_ID_UPDATE.md](MANUAL_TENANT_ID_UPDATE.md) | Step-by-step | 5 min | Visual learners |
| [FETCH_AND_UPDATE_TENANT_ID.md](FETCH_AND_UPDATE_TENANT_ID.md) | Detailed | 10 min | Complete guide |
| [TENANT_ID_FETCH_UPDATE_3_METHODS.md](TENANT_ID_FETCH_UPDATE_3_METHODS.md) | 3 options | 10 min | Choice of methods |
| [This file](TENANT_ID_UPDATE_COMPREHENSIVE_GUIDE.md) | Overview | 5 min | Quick reference |

---

## ?? FILE LOCATION

```
?? Medhasya.Smriti (root)
?? ?? Medhasya.Smriti.Api
?  ?? ?? appsettings.json ? EDIT THIS FILE
?? ?? Medhasya.Smriti.Application
?? ?? Medhasya.Smriti.Infrastructure
?? ... (other folders)
```

**Full Path**: `C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Api\appsettings.json`

---

## ?? WHAT TO LOOK FOR

### In Azure Portal:

```
Azure AD B2C
    ?
Your Tenant: medhasyasmriti
    ?
Settings (left sidebar)
    ?
Properties
 ?
Tenant ID: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx ? COPY THIS
```

### In appsettings.json:

```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "REPLACE_WITH_YOUR_TENANT_ID",  ? REPLACE THIS
    "ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
  ...
  }
}
```

---

## ? VALIDATION CHECKLIST

After updating, verify:

- [ ] **Format Correct**: Should have 4 hyphens
- [ ] **Length Correct**: Should be 36 characters
- [ ] **No Spaces**: Remove any extra spaces
- [ ] **No Placeholder**: Should NOT say "REPLACE_WITH_..."
- [ ] **File Saved**: Press Ctrl+S
- [ ] **JSON Valid**: No syntax errors
- [ ] **Build Passes**: `dotnet build` succeeds

---

## ?? FORMAT GUIDE

### ? CORRECT FORMATS

```
Tenant ID: a1b2c3d4-e5f6-7890-abcd-ef1234567890
In JSON:   "TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"

Structure: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
 8 chars - 4 chars - 4 chars - 4 chars - 12 chars
           ?? 4 hyphens total
    ?? 36 characters total
```

### ? INCORRECT FORMATS

```
Missing hyphens:  a1b2c3d4e5f67890abcdef1234567890
Extra spaces:    " a1b2c3d4-e5f6-7890-abcd-ef1234567890 "
Placeholder text:      REPLACE_WITH_YOUR_TENANT_ID
Only part of ID:       a1b2c3d4-e5f6-7890
Wrong format:        medhasyasmriti
```

---

## ?? STEP-BY-STEP VISUAL

### Get Tenant ID:

```
Step 1: Browser
   Go to https://portal.azure.com
   
Step 2: Search
   Type "Azure AD B2C" in search bar
   Click result
   
Step 3: Select Tenant
   Click "medhasyasmriti"
   
Step 4: Navigate
   Click "Settings" (left)
   Click "Properties"
   
Step 5: Copy
   Find "Tenant ID"
   Click copy button
   
Result: a1b2c3d4-e5f6-7890-abcd-ef1234567890
        (Your actual ID)
```

### Update File:

```
Step 1: Open File
   Open Medhasya.Smriti.Api/appsettings.json
   
Step 2: Find Line
   Search: "TenantId"
   Line ~4: "TenantId": "REPLACE_WITH_YOUR_TENANT_ID"
   
Step 3: Replace
   Delete: REPLACE_WITH_YOUR_TENANT_ID
   Type:   a1b2c3d4-e5f6-7890-abcd-ef1234567890
   
Step 4: Save
   Press: Ctrl+S
   
Result: "TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

### Verify:

```
Step 1: Build
   Command: dotnet build
   
Step 2: Check Output
   Should show: Build succeeded
              0 Error(s)
        0 Warning(s)
   
Result: ? Configuration is valid
```

---

## ??? TOOLS TO USE

### Option 1: Visual Studio
- Open Solution
- Navigate to Medhasya.Smriti.Api
- Edit appsettings.json
- Save (Ctrl+S)

### Option 2: VS Code
- Open folder
- Find appsettings.json
- Edit and save

### Option 3: Notepad
- Open File Explorer
- Navigate to file
- Right-click > Open with > Notepad
- Edit and save

---

## ?? TIME BREAKDOWN

```
Get Tenant ID:        2 minutes
Update Config:        2 minutes
Verify Build:     1 minute
?????????????????????????????
TOTAL:         5 minutes
```

---

## ?? TROUBLESHOOTING

| Problem | Solution |
|---------|----------|
| Can't find file | Check path: Medhasya.Smriti.Api/appsettings.json |
| File won't save | Close in other apps, check permissions |
| Build fails | Check JSON syntax, no extra quotes |
| Can't find Tenant ID | Verify you're in medhasyasmriti tenant |
| Wrong ID format | Copy exactly from Azure Portal |
| File is read-only | Right-click > Properties > Uncheck Read-only |

---

## ?? NEXT STEPS

After Tenant ID is updated:

1. ? **Create User Flows** (5 min)
   - B2C_1_SignUpSignIn
 - B2C_1_PasswordReset
   - B2C_1_EditProfile

2. ? **Create Client Secret** (2 min)
   - App Registrations > Certificates & Secrets

3. ? **Set User Secret** (1 min)
   - `dotnet user-secrets set "AzureB2C:ClientSecret" "[VALUE]"`

4. ? **Build & Run** (2 min)
   - `dotnet build && dotnet run`

5. ? **Test Swagger** (2 min)
   - https://localhost:5001/swagger
   - Click Authorize

---

## ?? QUICK LINKS

- **Detailed Guide**: [MANUAL_TENANT_ID_UPDATE.md](MANUAL_TENANT_ID_UPDATE.md)
- **3 Methods**: [TENANT_ID_FETCH_UPDATE_3_METHODS.md](TENANT_ID_FETCH_UPDATE_3_METHODS.md)
- **Full Guide**: [FETCH_AND_UPDATE_TENANT_ID.md](FETCH_AND_UPDATE_TENANT_ID.md)
- **Azure Portal**: https://portal.azure.com

---

## ? SUCCESS INDICATORS

You'll know it's done when:

? Tenant ID is updated in appsettings.json  
? No placeholder text remains  
? File is saved  
? Build succeeds  
? JSON is valid  

---

## ?? PRO TIPS

- **Save Frequently**: Use Ctrl+S after each edit
- **Verify Format**: Compare with example format
- **Test Build**: Always build after changes
- **Backup**: Keep a copy of original file
- **Patience**: Take your time, no rush

---

**Ready?** Pick a guide above and get your Tenant ID! ??

