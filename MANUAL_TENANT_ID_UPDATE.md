# ?? MANUAL TENANT ID UPDATE - STEP BY STEP

**Important**: You need to get your Tenant ID from Azure Portal manually

**Time**: 5 minutes

---

## ?? YOUR CURRENT FILE

**Location**: `Medhasya.Smriti.Api/appsettings.json`

**Current State**:
```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "REPLACE_WITH_YOUR_TENANT_ID",  ? NEEDS UPDATE
    "ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
    "Domain": "medhasyasmriti.onmicrosoft.com",
    ...
  }
}
```

---

## ?? STEP 1: GET TENANT ID FROM AZURE PORTAL

### Action:
1. **Open browser** ? Go to https://portal.azure.com
2. **Sign in** with: Anika_Hosur@outlook.com
3. **Search** for: "Azure AD B2C" (use search bar at top)
4. **Click** on the Azure AD B2C result
5. **Look for** your tenant: "medhasyasmriti"
6. **Click** on it
7. **Left sidebar** ? Click "Settings"
8. **Then** ? Click "Properties"
9. **Find**: "Tenant ID"
10. **Copy** the value

### What You'll See:
```
Tenant ID
a1b2c3d4-e5f6-7890-abcd-ef1234567890
[Copy Button]
```

---

## ?? STEP 2: COPY YOUR TENANT ID

### Important:
- ? Copy the ENTIRE value
- ? Include all hyphens
- ? Don't add any extra spaces
- ? It should look like: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`

### Example Values (These are NOT your real ID):
```
WRONG:  a1b2c3d4-e5f6-7890-abcd-ef1234567890 (missing)
WRONG:  a1b2c3d4-e5f6-7890 (too short)
WRONG:  REPLACE_WITH_YOUR_TENANT_ID (placeholder)
RIGHT:  a1b2c3d4-e5f6-7890-abcd-ef1234567890 (correct format)
```

---

## ?? STEP 3: UPDATE appsettings.json

### Option A: Using Visual Studio

1. **Open Solution** in Visual Studio
2. **Solution Explorer** (right panel)
3. **Navigate to**: Medhasya.Smriti.Api
4. **Find**: appsettings.json
5. **Double-click** to open
6. **Find Line**: `"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"`
7. **Select** the text: `REPLACE_WITH_YOUR_TENANT_ID`
8. **Delete** it
9. **Type**: Your Tenant ID (from Step 1)
10. **Press**: Ctrl+S (to save)

### Before:
```json
"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"
```

### After:
```json
"TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

---

### Option B: Using VS Code

1. **Open** VS Code
2. **File** ? **Open Folder**
3. **Select**: C:\Users\Anika\source\repos\Medhasya.Smriti
4. **In Explorer**: Navigate to Medhasya.Smriti.Api ? appsettings.json
5. **Click** to open
6. **Find** line with "TenantId"
7. **Replace** the value
8. **Save**: Ctrl+S

---

### Option C: Using Notepad

1. **Open** File Explorer
2. **Navigate to**: C:\Users\Anika\source\repos\Medhasya.Smriti\Medhasya.Smriti.Api
3. **Right-click** appsettings.json
4. **Open with** ? Notepad
5. **Find**: `"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"`
6. **Replace** `REPLACE_WITH_YOUR_TENANT_ID` with your ID
7. **Save**: Ctrl+S

---

## ?? STEP 4: VERIFY THE UPDATE

### What Should Change:

**FROM:**
```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "REPLACE_WITH_YOUR_TENANT_ID",
    "ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
 ...
  }
}
```

**TO:**
```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
    ...
  }
}
```

---

## ?? STEP 5: BUILD & TEST

### Build:
```bash
cd Medhasya.Smriti.Api
dotnet build
```

### Expected Output:
```
Build succeeded
  0 Error(s)
  0 Warning(s)
```

---

## ? SUCCESS CHECKLIST

- [ ] Got Tenant ID from Azure Portal
- [ ] Tenant ID is in format: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`
- [ ] Opened appsettings.json
- [ ] Found the TenantId line
- [ ] Replaced placeholder with Tenant ID
- [ ] Saved the file
- [ ] No placeholder text remains
- [ ] Build succeeds (0 errors)

---

## ?? IF SOMETHING GOES WRONG

### Error: "Can't find appsettings.json"
- Make sure file is in: `Medhasya.Smriti.Api/appsettings.json`
- NOT in: `Medhasya.Smriti.Api.IntegrationTest/` or other folders

### Error: "Build failed"
- Check JSON syntax is valid
- Make sure no extra spaces or quotes
- Verify TenantId field is properly closed

### Error: "Can't find Tenant ID in Azure"
- Make sure you're in the right B2C tenant: medhasyasmriti
- Check you have access
- Try refreshing the page (F5)

### Error: "File won't save"
- Close the file in other applications
- Make sure you have write permissions
- Try "Save As" with same name

---

## ?? DETAILED SCREENSHOT GUIDE

### Finding Tenant ID in Azure Portal:

```
1. Azure Portal (portal.azure.com)
   ?
2. Search bar (top) ? Type "Azure AD B2C"
   ?
3. Click on "Azure AD B2C" result
   ?
4. See your tenant "medhasyasmriti"
   ?
5. Click on it
   ?
6. Left sidebar ? "Settings"
   ?
7. "Properties"
   ?
8. Under "Tenant information" ? Find "Tenant ID"
   ?
9. Value looks like: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
   ?
10. Click copy button or select and copy manually
   ?
11. Paste into appsettings.json
```

---

## ?? YOU'RE ALMOST DONE!

**Once Tenant ID is updated:**

### Next Steps:
1. ? Create 3 User Flows (5 min)
2. ? Create Client Secret (2 min)
3. ? Set User Secret (1 min)
4. ? Build & Run (2 min)
5. ? Test Swagger (2 min)

---

## ?? SUPPORT

**Can't find something?** Check:
- Is browser signed in to correct Azure account?
- Is B2C tenant actually created? (If not, create it first)
- Do you have access permissions?
- Is the portal loading properly? (Try F5 refresh)

---

**Status**: Ready to Update  
**Next**: Update your Tenant ID now  
**Time**: 5 minutes  

