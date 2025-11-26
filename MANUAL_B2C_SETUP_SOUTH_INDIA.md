# ? AZURE B2C SETUP - MANUAL PORTAL GUIDE (South India)

**Status**: ? Ready for Manual Setup  
**Region**: South India  
**Application Already Registered**: ? YES  

---

## ?? What We've Completed

? **Azure CLI verified** - Installed and working
? **Azure login** - Authenticated with your account
? **Resource group created** - In South India region
? **Application registered** - Client ID: `31a49ad1-459e-4c3e-9336-b9f38c5a9867`
? **Service principal created** - Ready to use

---

## ?? What You Need to Do Now

The remaining steps require the Azure Portal (B2C CLI commands are not available in standard Azure CLI).

### Step 1: Create Azure B2C Tenant (5-10 minutes)

**Go to**: [Azure Portal - Create B2C Tenant](https://portal.azure.com)

1. Click "Create a resource"
2. Search: "Azure AD B2C"
3. Click "Create"
4. Choose "Create a new Azure AD B2C Tenant"
5. Fill in:
   - **Organization name**: `MedhasyaSmriti`
   - **Initial domain name**: `medhasyasmriti` (must be globally unique)
   - **Country/Region**: India
   - **Subscription**: Pay-As-You-Go
   - **Resource group**: medhasya-b2c-rg (already created)
6. Click "Create"
7. **Wait 5-10 minutes** for tenant creation

---

### Step 2: Get Tenant Details

Once tenant is created:

1. Go to your B2C tenant
2. Note down:
   - **Tenant ID**: `[Copy from Settings > Properties]`
   - **Tenant Name**: `medhasyasmriti`
   - **Domain**: `medhasyasmriti.onmicrosoft.com`

---

### Step 3: Create User Flows (5 minutes)

In your B2C tenant:

#### Flow 1: Sign-Up/Sign-In
1. Go to **User flows**
2. Click **New user flow**
3. Select **Sign up and sign in**
4. Name: `B2C_1_SignUpSignIn`
5. **Identity providers**: Email signup ?
6. **User attributes to collect**:
   - ? Email Address
   - ? Display Name
   - ? Given Name
   - ? Surname
7. **Application claims**:
   - ? Email Addresses
   - ? Display Name
   - ? Identity Provider
   - ? Object ID
   - ? Given Name
   - ? Surname
8. Click **Create**

#### Flow 2: Password Reset
1. Click **New user flow**
2. Select **Password reset**
3. Name: `B2C_1_PasswordReset`
4. Click **Create**

#### Flow 3: Profile Editing
1. Click **New user flow**
2. Select **Profile editing**
3. Name: `B2C_1_EditProfile`
4. Click **Create**

---

### Step 4: Create Client Secret

In App Registrations:

1. Find your app: `Medhasya.Smriti.Api`
2. Go to **Certificates & secrets**
3. Click **New client secret**
4. Description: `API Authentication Secret`
5. Expires: `24 months`
6. Click **Add**
7. **Copy the secret value** (shown only once!)

---

### Step 5: Update Your Application Configuration

#### Edit: `Medhasya.Smriti.Api/appsettings.json`

```json
{
  "AzureB2C": {
    "Instance": "https://medhasyasmriti.b2clogin.com",
    "TenantId": "[PASTE YOUR TENANT ID]",
    "ClientId": "31a49ad1-459e-4c3e-9336-b9f38c5a9867",
    "Domain": "medhasyasmriti.onmicrosoft.com",
  "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",
    "ResetPasswordPolicyId": "B2C_1_PasswordReset",
    "EditProfilePolicyId": "B2C_1_EditProfile"
  }
}
```

---

### Step 6: Set Client Secret

```bash
cd Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:ClientSecret" "[PASTE SECRET FROM STEP 4]"
```

---

### Step 7: Test

```bash
dotnet run --project Medhasya.Smriti.Api

# Navigate to: https://localhost:5001/swagger
# Click "Authorize"
# Should redirect to B2C login
# ? Success!
```

---

## ?? Your Current Credentials

**Already Set Up:**
```
Azure Subscription: Pay-As-You-Go
Resource Group: medhasya-b2c-rg (South India)
Client ID: 31a49ad1-459e-4c3e-9336-b9f38c5a9867
Service Principal: Created
```

**Need to Create in Portal:**
- B2C Tenant
- Tenant ID
- Client Secret
- User Flows (3)

---

## ?? Quick Checklist

- [ ] B2C Tenant created
- [ ] Tenant ID noted
- [ ] User Flows created (3)
- [ ] Client Secret created
- [ ] appsettings.json updated
- [ ] User secret set
- [ ] Application tested

---

## ?? Helpful Links

- [Azure B2C Portal](https://portal.azure.com)
- [Create B2C Tenant](https://learn.microsoft.com/azure/active-directory-b2c/tutorial-create-tenant)
- [User Flows](https://learn.microsoft.com/azure/active-directory-b2c/user-flow-overview)
- [Client Secret](https://learn.microsoft.com/azure/active-directory/develop/howto-create-service-principal-portal)

---

## ? Why Manual Setup?

Azure CLI `b2c create` command requires preview features and isn't available in standard CLI. 
The Portal method is:
- ? Faster
- ? More reliable
- ? Graphical and easy to follow
- ? Best practice

---

**Next Step**: Go to [Azure Portal](https://portal.azure.com) and create B2C tenant

**Time to Complete**: ~20 minutes (mostly tenant creation waiting time)

