# ?? GET TENANT ID FROM AZURE PORTAL

**Status**: Step-by-step guide to get Tenant ID  
**Time**: 2 minutes  
**Region**: South India  

---

## ?? How to Get Your Tenant ID

### Step 1: Go to Azure Portal

1. Open [Azure Portal](https://portal.azure.com)
2. Sign in with your account (Anika_Hosur@outlook.com)

### Step 2: Navigate to Your B2C Tenant

1. Search for "Azure AD B2C" in the search bar
2. Click on your B2C tenant: **medhasyasmriti**

### Step 3: Find Your Tenant ID

**Method 1: Quick Way**
1. In your B2C tenant, go to **Settings** (left sidebar)
2. Click **Properties**
3. Look for **Tenant ID** (Format: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`)
4. **Copy it**

**Method 2: From Overview**
1. Go to **Overview** (left sidebar)
2. Scroll down to **Tenant information**
3. Copy **Tenant ID**

**Method 3: From Azure Portal Home**
1. Click your profile icon (top right)
2. Click "Switch directory"
3. Find your tenant and note the ID shown

### Step 4: You Should See Something Like:

```
Tenant ID: a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

---

## ?? Tenant ID Format

Azure B2C Tenant IDs are in this format:
```
xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
```

Example:
```
12345678-1234-1234-1234-123456789012
```

---

## ?? What to Do With It

Once you have the Tenant ID:

1. **Copy the entire value**
2. **Replace** `[YOUR-TENANT-ID-FROM-PORTAL]` in `appsettings.json`
3. **Save the file**

---

## ? Verification

After updating, your config should look like:

```json
"AzureB2C": {
  "Instance": "https://medhasyasmriti.b2clogin.com",
  "TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",  ? Real ID here
  "ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
  "Domain": "medhasyasmriti.onmicrosoft.com"
  ...
}
```

---

**Next**: Use the ID to update appsettings.json

