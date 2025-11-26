# ? Azure B2C Implementation Complete

**Status**: ? **IMPLEMENTATION READY**  
**Date**: 2025-11-25  
**Framework**: .NET 9  

---

## Implementation Summary

Azure B2C authentication has been successfully integrated into Medhasya.Smriti. All necessary code changes have been implemented.

---

## What Has Been Done

### 1. ? Program.cs Configuration
- Added OpenIdConnect authentication
- Configured Microsoft Identity Web
- Added token acquisition to call downstream APIs
- Added in-memory token caches
- Configured Swagger with B2C security

### 2. ? PostsController Updates
- Added `[Authorize]` attribute to write operations
- Implemented `GetCurrentUserId()` to extract user ID from Azure B2C claims
- Implemented `GetCurrentUserIdOrNull()` for read operations
- Added proper error responses for unauthorized access
- Updated XML documentation

### 3. ? UsersController Updates
- Added Azure B2C authentication
- Implemented `GetCurrentUserId()` for claim extraction
- Added "me" endpoint to get current user profile
- Added authorization check to prevent users from updating other profiles
- Updated XML documentation

### 4. ? appsettings.json
- Configured Azure B2C section with placeholders
- Added tenant configuration
- Added policy IDs for user flows
- Added scopes for API permissions

---

## Next Steps - Azure Portal Setup

### Step 1: Create Azure B2C Tenant

1. Go to [Azure Portal](https://portal.azure.com)
2. Click "Create a resource"
3. Search for "Azure Active Directory B2C"
4. Click "Create"
5. Choose "Create a new Azure AD B2C Tenant"
6. Fill in:
   - Organization name: `MedhasyaSmriti`
   - Initial domain name: `medhasyasmriti` (must be unique)
   - Country/Region: Choose your country
7. Click "Create" (takes 5-10 minutes)

### Step 2: Register Application

1. Navigate to your B2C tenant
2. Go to **Azure AD B2C > App registrations > New registration**
3. Application name: `Medhasya.Smriti.Api`
4. Supported account types: Select "Accounts in any identity provider or organizational directory"
5. Redirect URI:
   - Platform: Web
   - URI: `https://localhost:5001/signin-oidc` (development)
6. Click "Register"

**Save these values:**
```
Application (client) ID: {your-client-id}
Directory (tenant) ID: {your-tenant-id}
Tenant Name: {your-tenant-name}
```

### Step 3: Create Client Secret

1. Go to **Certificates & secrets**
2. Click **New client secret**
3. Description: "API Authentication"
4. Expires: "24 months"
5. Click "Add"
6. **Copy the secret immediately** (won't be shown again)

### Step 4: Configure API Permissions

1. Go to **API permissions**
2. Click **Add a permission**
3. Select **Microsoft Graph**
4. Choose **Delegated permissions**
5. Search and select:
   - `User.Read`
   - `openid`
   - `profile`
   - `email`
6. Click **Add permissions**

### Step 5: Create User Flows

#### SignUp/SignIn Flow
1. Go to **User flows**
2. Click **New user flow**
3. Type: "Sign up and sign in"
4. Name: `B2C_1_SignUpSignIn`
5. Identity providers: Email signup
6. User attributes to collect:
   - Email Address ?
   - Display Name ?
   - Given Name ?
   - Surname ?
7. Claims to return:
   - Email Addresses ?
   - Display Name ?
   - Identity Provider ?
   - Object ID ?
   - Given Name ?
   - Surname ?
8. Click "Create"

#### Password Reset Flow
1. New user flow > "Password reset"
2. Name: `B2C_1_PasswordReset`
3. Configure claims
4. Click "Create"

#### Profile Edit Flow
1. New user flow > "Profile editing"
2. Name: `B2C_1_EditProfile`
3. Configure claims
4. Click "Create"

---

## Configuration Steps

### Step 1: Update appsettings.json

Replace placeholder values with your Azure B2C configuration:

```json
{
  "AzureB2C": {
    "Instance": "https://your-tenant-name.b2clogin.com",
    "TenantId": "your-tenant-id",
    "ClientId": "your-client-id",
  "ClientSecret": "your-client-secret",
    "Domain": "your-tenant-name.onmicrosoft.com",
    "SignUpSignInPolicyId": "B2C_1_SignUpSignIn",
    "ResetPasswordPolicyId": "B2C_1_PasswordReset",
    "EditProfilePolicyId": "B2C_1_EditProfile",
    "Scopes": "https://your-tenant-name.onmicrosoft.com/api/read",
    "CallbackPath": "/signin-oidc",
    "SignedOutCallbackPath": "/signout-callback-oidc"
  }
}
```

### Step 2: Set User Secrets (Development)

```bash
# Initialize user secrets
dotnet user-secrets init --project Medhasya.Smriti.Api

# Set Azure B2C configuration
dotnet user-secrets set "AzureB2C:ClientSecret" "your-client-secret" --project Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:Instance" "https://your-tenant-name.b2clogin.com" --project Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:TenantId" "your-tenant-id" --project Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:ClientId" "your-client-id" --project Medhasya.Smriti.Api
dotnet user-secrets set "AzureB2C:Domain" "your-tenant-name.onmicrosoft.com" --project Medhasya.Smriti.Api
```

### Step 3: Set Azure Key Vault Secrets (Production)

```bash
# Login to Azure
az login

# Set Azure Key Vault secrets
az keyvault secret set --vault-name your-key-vault --name "AzureB2CClientSecret" --value "your-client-secret"
az keyvault secret set --vault-name your-key-vault --name "AzureB2CInstance" --value "https://your-tenant-name.b2clogin.com"
az keyvault secret set --vault-name your-key-vault --name "AzureB2CClientId" --value "your-client-id"
```

---

## Testing Azure B2C Integration

### 1. Local Testing with Swagger

```bash
# Run the application
dotnet run --project Medhasya.Smriti.Api

# Navigate to https://localhost:5001/swagger
# Click "Authorize" button
# Log in with test account
# Test endpoints
```

### 2. Postman Testing

**Get Access Token:**
```
Method: POST
URL: https://your-tenant-name.b2clogin.com/your-tenant-name.onmicrosoft.com/oauth2/v2.0/token

Body (form-data):
- grant_type: client_credentials
- client_id: {your-client-id}
- client_secret: {your-client-secret}
- scope: https://your-tenant-name.onmicrosoft.com/api/read
```

**Call Protected Endpoint:**
```
Method: GET
URL: https://localhost:5001/api/posts/feed

Headers:
- Authorization: Bearer {access_token}
- Content-Type: application/json
```

### 3. User Signup Flow

1. Access `https://localhost:5001` in browser
2. Click "Sign up / Sign in"
3. Redirected to B2C login page
4. Create test account
5. Redirected back to application
6. Access authenticated endpoints

---

## API Endpoints

### Public Endpoints (No Authentication)

```
GET /api/posts/{id}           - Get a specific post
GET /api/posts/feed          - Get posts feed
GET /api/posts/{postId}/likes/count   - Get like count
GET /api/users/{id}        - Get user profile
GET /health        - Health check
```

### Protected Endpoints (Requires Authentication)

```
POST /api/posts         - Create post
PUT /api/posts/{id}     - Update post
DELETE /api/posts/{id}  - Delete post
POST /api/posts/{postId}/like - Like post
DELETE /api/posts/{postId}/like - Unlike post
GET /api/posts/{postId}/likes/is-liked - Check if liked
POST /api/users            - Create user
PUT /api/users/{id}          - Update user profile
GET /api/users/me          - Get current user profile
```

---

## Claims Available in Application

### User Claims
- `sub` - Subject (user ID)
- `http://schemas.microsoft.com/identity/claims/objectidentifier` - Azure B2C Object ID
- `emails` - User email address(es)
- `given_name` - First name
- `family_name` - Last name
- `name` - Display name

### How to Access Claims

```csharp
// Get Object ID
var objectId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

// Get Email
var email = User.FindFirst(ClaimTypes.Email)?.Value;

// Get Display Name
var displayName = User.FindFirst("name")?.Value;

// Get Given Name
var firstName = User.FindFirst("given_name")?.Value;

// Get Family Name
var lastName = User.FindFirst("family_name")?.Value;

// Check if authenticated
var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
```

---

## Azure App Service Deployment

### 1. Create App Service

```bash
# Create resource group
az group create --name medhasya-rg --location eastus

# Create App Service Plan
az appservice plan create \
  --name medhasya-plan \
  --resource-group medhasya-rg \
  --sku B1 \
  --is-linux

# Create App Service
az webapp create \
  --resource-group medhasya-rg \
  --plan medhasya-plan \
  --name medhasya-api \
  --runtime "DOTNET|9.0"
```

### 2. Configure Application Settings

```bash
az webapp config appsettings set \
  --resource-group medhasya-rg \
  --name medhasya-api \
  --settings \
  AzureB2C__Instance=https://your-tenant-name.b2clogin.com \
  AzureB2C__TenantId=your-tenant-id \
  AzureB2C__ClientId=your-client-id \
  AzureB2C__ClientSecret=your-client-secret \
  AzureB2C__Domain=your-tenant-name.onmicrosoft.com \
ConnectionStrings__DefaultConnection="your-connection-string"
```

### 3. Update Azure B2C Redirect URIs

Add to your Azure B2C app registration:
- `https://medhasya-api.azurewebsites.net/signin-oidc`
- `https://medhasya-api.azurewebsites.net/signout-callback-oidc`

---

## Security Best Practices

### 1. Environment Variables
```bash
# Never commit secrets to git
# Use Azure Key Vault for production
# Use User Secrets for development

# Initialize user secrets
dotnet user-secrets init
```

### 2. HTTPS Only
```csharp
// Force HTTPS redirect
app.UseHttpsRedirection();
```

### 3. CORS Configuration
```csharp
// Configure CORS for your domain
builder.Services.AddCors(options =>
{
    options.AddPolicy("B2CPolicy", builder =>
    {
        builder
     .WithOrigins("https://medhasya-api.azurewebsites.net")
   .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

app.UseCors("B2CPolicy");
```

### 4. Token Validation
- Always validate token expiration
- Validate token issuer
- Validate token audience
- Use HTTPS for token endpoints

---

## Troubleshooting

### Issue: "AADSTS900561: Invalid signature on the token"
**Solution**: 
- Check that signing certificate is correct
- Verify token hasn't expired
- Check token format

### Issue: "Redirect URI mismatch"
**Solution**:
- Update Azure B2C app registration redirect URIs
- Ensure URIs match exactly
- Include both http://localhost and https://

### Issue: "User claims not found"
**Solution**:
- Verify user flow claims configuration
- Check that user attributes are being collected
- Review user flow settings in Azure Portal

### Issue: "Client authentication failed"
**Solution**:
- Verify ClientId is correct
- Verify ClientSecret is correct
- Check that client secret hasn't expired
- Regenerate secret if needed

---

## Monitoring

### Application Insights
```bash
# Enable Application Insights
az monitor app-insights component create \
  --app medhasya-insights \
  --location eastus \
  --resource-group medhasya-rg \
  --application-type web
```

### Log Analytics
- Monitor authentication failures
- Track API performance
- Monitor token refresh patterns
- Track user signup/signin flows

---

## Resources

- [Azure B2C Documentation](https://learn.microsoft.com/azure/active-directory-b2c/)
- [Microsoft Identity Web](https://github.com/AzureAD/microsoft-identity-web)
- [ASP.NET Core Security](https://learn.microsoft.com/aspnet/core/security/)
- [Azure AD B2C Samples](https://github.com/Azure-Samples/active-directory-b2c-dotnet-webapp)

---

## Summary

? **Azure B2C implementation complete:**
- Program.cs configured with OpenIdConnect
- PostsController updated with authentication
- UsersController updated with authentication
- appsettings.json configured with B2C section
- All required NuGet packages installed
- XML documentation updated
- Ready for Azure B2C tenant setup

**Next Action**: Follow "Azure Portal Setup" section to create B2C tenant and register application.

---

**Implementation Date**: 2025-11-25  
**Status**: ? COMPLETE  
**Version**: 1.0

