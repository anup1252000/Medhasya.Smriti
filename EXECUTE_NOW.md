# ?? EXECUTE NOW - TWO PATHS

**Status**: Ready to Update  
**Time**: 5-10 minutes total  

---

## ?? PATH 1: You Already Have Your Tenant ID

### If you have the Tenant ID, run this:

```powershell
# Navigate to project
cd C:\Users\Anika\source\repos\Medhasya.Smriti

# Run interactive script
.\Update-TenantId-Interactive.ps1

# When prompted, paste your Tenant ID
# Example: a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

**Result**: Your appsettings.json is updated automatically ?

---

## ?? PATH 2: You Need to Get Tenant ID First

### Step 1: Get Tenant ID from Azure (3-5 min)

1. Open browser: https://portal.azure.com
2. Search bar: Type "Azure AD B2C"
3. Click result: "Azure AD B2C"
4. Your tenant: Click "medhasyasmriti"
5. Left menu: Click "Settings"
6. Then: Click "Properties"
7. Find: "Tenant ID"
8. Copy: The entire value (e.g., a1b2c3d4-e5f6-7890-abcd-ef1234567890)

### Step 2: Update Configuration (2 min)

```powershell
# Navigate to project
cd C:\Users\Anika\source\repos\Medhasya.Smriti

# Run interactive script
.\Update-TenantId-Interactive.ps1

# Paste your Tenant ID when asked
```

### Step 3: Verify (1 min)

```powershell
# Build to verify
dotnet build

# Expected: Build succeeded (0 errors)
```

---

## ? WHAT HAPPENS

### Before:
```json
"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"
```

### After Running Script:
```json
"TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

### Script Output:
```
? Found appsettings.json
? Found TenantId field
? Updated Tenant ID in memory
? Saved updated appsettings.json
? Verified: Tenant ID correctly saved

SUMMARY
  File: Medhasya.Smriti.Api/appsettings.json
  Tenant ID: a1b2c3d4-e5f6-7890-abcd-ef1234567890
  Status: ? Successfully Updated
```

---

## ?? ACTION ITEMS

### Immediate:

1. **Do you have your Tenant ID?**
   - **YES** ? Run PATH 1 above
   - **NO** ? Follow PATH 2 Step 1 first

2. **Run the script**
   ```powershell
   .\Update-TenantId-Interactive.ps1
   ```

3. **Enter Tenant ID when prompted**

4. **Verify with build**
   ```powershell
   dotnet build
   ```

---

## ?? TENANT ID FORMAT

**Valid format:**
```
a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

**In Azure Portal, you'll see it at:**
```
Azure AD B2C
  ?
medhasyasmriti tenant
  ?
Settings ? Properties
  ?
Tenant ID field
```

---

## ?? QUICK TIMELINE

```
Get Tenant ID (if needed):  5 min
Run script:           1 min
Enter Tenant ID:   1 min
Verify:      1 min
?????????????????????????????
TOTAL:          8-10 min
```

---

## ?? AFTER COMPLETION

Your Tenant ID will be:
? Updated in appsettings.json
? Verified to be correct format
? Ready for next steps

### Next:
1. Create user flows (5 min)
2. Create client secret (2 min)
3. Set user secret (1 min)
4. Test (2 min)

---

## ?? ISSUES?

**Q: Script won't run?**
A: Make sure PowerShell execution policy allows:
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

**Q: Can't find Tenant ID?**
A: Check you're in the right B2C tenant (medhasyasmriti)

**Q: Script validates but doesn't save?**
A: Check file permissions, make sure appsettings.json isn't read-only

---

**Ready?** Choose PATH 1 or 2 above and execute! ??

