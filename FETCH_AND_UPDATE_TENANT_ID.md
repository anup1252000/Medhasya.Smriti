# ?? FETCH TENANT ID FROM AZURE & UPDATE

**Status**: Ready to Execute  
**Time**: 5 minutes  
**Region**: South India  

---

## ?? STEP-BY-STEP GUIDE

### Step 1: Get Tenant ID from Azure Portal

#### Method 1: Using Azure Portal UI (Recommended)

1. **Open Azure Portal**
   - Go to: https://portal.azure.com
   - Sign in with: Anika_Hosur@outlook.com

2. **Navigate to Azure AD B2C**
 - Search bar at top: "Azure AD B2C"
   - Click on result

3. **Find Your Tenant**
   - You should see: "medhasyasmriti"
   - Click on it

4. **Go to Properties**
   - Left sidebar: Click "Settings"
   - Then: Click "Properties"
   - Look for: **Tenant ID**
   - It will look like: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`

5. **Copy the Tenant ID**
   - Click the copy button next to Tenant ID
   - Or select and copy manually

#### Method 2: Using Azure CLI (If Installed)

```bash
# List all B2C tenants
az ad b2c show --name medhasyasmriti --query id -o tsv
```

This will output your Tenant ID directly.

---

### Step 2: Update appsettings.json

#### Current File State

**File**: `Medhasya.Smriti.Api/appsettings.json`

```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "REPLACE_WITH_YOUR_TENANT_ID",  ? THIS LINE
"ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
    "Domain": "medhasyasmriti.onmicrosoft.com",
    ...
  }
}
```

#### Update Steps

1. **Open File in Visual Studio**
   - Solution Explorer
   - Navigate to: `Medhasya.Smriti.Api`
   - Open: `appsettings.json`

2. **Find the Line**
   - Look for: `"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"`

3. **Replace the Value**
   - Delete: `REPLACE_WITH_YOUR_TENANT_ID`
   - Type: Your copied Tenant ID (from Step 1)

4. **Example**

**Before:**
```json
"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"
```

**After:**
```json
"TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

5. **Save File**
   - Press: `Ctrl+S`

---

## ?? HOW TO FIND TENANT ID IN AZURE

### Visual Guide

```
Azure Portal (https://portal.azure.com)
    ?
Search: "Azure AD B2C"
    ?
Click Result
?
Your B2C Tenant: medhasyasmriti
?
Settings (left sidebar)
    ?
Properties
    ?
Tenant ID: [Copy this value]
    ?
PASTE in appsettings.json
```

---

## ? VERIFICATION

After updating, verify:

### 1. File Shows Correct ID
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

### 2. Format is Correct
- ? Should be: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`
- ? Should contain: 4 hyphens
- ? Should be: 36 characters total

### 3. No Placeholder Text
- ? Should NOT contain: `REPLACE_WITH_YOUR_TENANT_ID`
- ? Should NOT contain: `[YOUR_TENANT_ID]`
- ? Should be an actual GUID

---

## ?? TEST BUILD

After updating, test the build:

```bash
# Navigate to project
cd Medhasya.Smriti.Api

# Build
dotnet build

# Expected output
# Build succeeded
# 0 Error(s)
# 0 Warning(s)
```

---

## ?? COMMON MISTAKES

| Mistake | Fix |
|---------|-----|
| Copied wrong value | Copy from Settings > Properties exactly |
| Extra spaces | Remove any leading/trailing spaces |
| Missing hyphens | Tenant ID must have 4 hyphens |
| Wrong file | Make sure editing appsettings.json (not Development) |
| Didn't save | Press Ctrl+S or File > Save |

---

## ?? TENANT ID LOCATION IN AZURE

```
Azure Portal
?? Search: Azure AD B2C
?? Your Tenant: medhasyasmriti
?? Settings (left sidebar)
?  ?? Properties
?     ?? Tenant ID  ? COPY THIS
?? It's a GUID format: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
```

---

## ?? WHAT COMES NEXT

After updating Tenant ID:

1. ? Create 3 User Flows (5 min)
2. ? Create Client Secret (2 min)
3. ? Set User Secret (1 min)
4. ? Build & Run (2 min)
5. ? Test Swagger (2 min)

---

## ?? IF YOU CAN'T FIND TENANT ID

**Check:**
1. Are you in correct B2C tenant? (medhasyasmriti)
2. Did you click "Settings"?
3. Did you click "Properties"?
4. Is the ID shown under "Tenant ID" field?

**If still stuck:**
- Refresh page: F5
- Sign out and sign back in
- Try different browser
- Use Azure CLI: `az ad b2c show --name medhasyasmriti --query id -o tsv`

---

**Status**: Ready to Update  
**Next**: Update appsettings.json with your Tenant ID  
**Time**: 2 minutes

