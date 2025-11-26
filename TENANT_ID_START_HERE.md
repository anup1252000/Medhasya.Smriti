# ?? FETCH TENANT ID & UPDATE - START HERE

**Status**: ? Ready to Execute  
**Time**: 5 minutes  
**Difficulty**: ? Very Easy  

---

## ?? YOUR MISSION

**Goal**: Update Tenant ID in `Medhasya.Smriti.Api/appsettings.json`

**Current Value**: `REPLACE_WITH_YOUR_TENANT_ID`  
**Target Value**: Your actual Azure B2C Tenant ID (format: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx`)

---

## ?? 3-STEP QUICK START

### ? STEP 1: Get Tenant ID (2 minutes)

```
1. Open browser ? https://portal.azure.com
2. Sign in with: Anika_Hosur@outlook.com
3. Search: "Azure AD B2C"
4. Click tenant: medhasyasmriti
5. Left menu: Settings ? Properties
6. Copy: Tenant ID value
```

**You'll get something like**: `a1b2c3d4-e5f6-7890-abcd-ef1234567890`

---

### ? STEP 2: Update File (2 minutes)

```
1. Open: Medhasya.Smriti.Api/appsettings.json
2. Find: Line with "TenantId": "REPLACE_WITH_YOUR_TENANT_ID"
3. Replace REPLACE_WITH_YOUR_TENANT_ID with your Tenant ID
4. Save file (Ctrl+S)
```

**Before**:
```json
"TenantId": "REPLACE_WITH_YOUR_TENANT_ID"
```

**After**:
```json
"TenantId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890"
```

---

### ? STEP 3: Verify (1 minute)

```bash
dotnet build
```

**Expected**: Build succeeded (0 errors)

---

## ?? DETAILED GUIDES

### ?? I Want Step-by-Step Instructions
?? **[MANUAL_TENANT_ID_UPDATE.md](MANUAL_TENANT_ID_UPDATE.md)**

### ?? I Want Complete Details
?? **[FETCH_AND_UPDATE_TENANT_ID.md](FETCH_AND_UPDATE_TENANT_ID.md)**

### ?? I Want 3 Different Methods
?? **[TENANT_ID_FETCH_UPDATE_3_METHODS.md](TENANT_ID_FETCH_UPDATE_3_METHODS.md)**

### ?? I Want Full Overview
?? **[TENANT_ID_UPDATE_COMPREHENSIVE_GUIDE.md](TENANT_ID_UPDATE_COMPREHENSIVE_GUIDE.md)**

---

## ? CHECKLIST

- [ ] Opened Azure Portal (https://portal.azure.com)
- [ ] Navigated to Azure AD B2C
- [ ] Found tenant: medhasyasmriti
- [ ] Went to Settings ? Properties
- [ ] Copied Tenant ID
- [ ] Opened appsettings.json
- [ ] Found TenantId line
- [ ] Replaced placeholder with Tenant ID
- [ ] Saved file (Ctrl+S)
- [ ] Ran `dotnet build`
- [ ] Build succeeded (0 errors)

---

## ?? TENANT ID FORMAT

### ? CORRECT
```
a1b2c3d4-e5f6-7890-abcd-ef1234567890
```

### ? INCORRECT
```
REPLACE_WITH_YOUR_TENANT_ID
medhasyasmriti
a1b2c3d4
(with extra spaces)
```

---

## ?? NEXT STEPS

After Tenant ID is updated:

1. Create 3 User Flows (5 min)
2. Create Client Secret (2 min)
3. Set User Secret (1 min)
4. Build & Run (2 min)
5. Test Swagger (2 min)

---

## ?? HELP

**Can't find Tenant ID?**
? Check [MANUAL_TENANT_ID_UPDATE.md](MANUAL_TENANT_ID_UPDATE.md) "Finding Tenant ID" section

**Update not working?**
? Check [TENANT_ID_FETCH_UPDATE_3_METHODS.md](TENANT_ID_FETCH_UPDATE_3_METHODS.md) troubleshooting

**Want different method?**
? See [TENANT_ID_FETCH_UPDATE_3_METHODS.md](TENANT_ID_FETCH_UPDATE_3_METHODS.md) for 3 options

---

**Ready?** Start with Step 1 above! ??

