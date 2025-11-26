# ?? IMMEDIATE ACTION - GET TENANT ID & UPDATE

**Status**: Script attempted - Azure CLI B2C not available  
**Solution**: Manual entry via interactive script or portal fetch  

---

## ? OPTION 1: Use Interactive PowerShell Script (Easiest)

Run this command in PowerShell:

```powershell
cd C:\Users\Anika\source\repos\Medhasya.Smriti
.\Update-TenantId-Interactive.ps1
```

**What it does:**
1. Asks you to enter your Tenant ID
2. Validates the format
3. Updates appsettings.json
4. Verifies the change
5. Shows confirmation

---

## ? OPTION 2: Get Tenant ID from Azure Portal (Manual)

### Quick Steps:

1. **Open**: https://portal.azure.com
2. **Search**: "Azure AD B2C"
3. **Click**: Your tenant "medhasyasmriti"
4. **Go to**: Settings ? Properties
5. **Copy**: Tenant ID (looks like: `a1b2c3d4-e5f6-7890-abcd-ef1234567890`)
6. **Run script**: `.\Update-TenantId-Interactive.ps1`
7. **Paste** the Tenant ID when prompted
8. **Done!** ?

---

## ?? DO THIS NOW

### Choose one:

**A) If you have your Tenant ID ready:**
```powershell
cd C:\Users\Anika\source\repos\Medhasya.Smriti
.\Update-TenantId-Interactive.ps1
# Then paste your Tenant ID when asked
```

**B) If you need to get it from Azure first:**
1. Go to Azure Portal (5 min to get ID)
2. Copy your Tenant ID
3. Run the interactive script (2 min to update)
4. Paste your Tenant ID

---

## ?? WHAT YOU NEED

**Your Tenant ID from Azure Portal looks like:**
```
a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

**Format:**
- 36 characters
- 4 hyphens
- All lowercase letters/numbers

---

## ? SUCCESS

After running the script, you'll see:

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

## ?? NEXT STEPS

After Tenant ID is updated:

1. Build: `dotnet build`
2. Create user flows (5 min)
3. Create client secret (2 min)
4. Set secret (1 min)
5. Test (2 min)

---

**Ready?** Choose Option 1 or 2 above and execute!

