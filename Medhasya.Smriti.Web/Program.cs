using Medhasya.Smriti.Web.Services;
using Medhasya.Smriti.Web.Middleware;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Configure authentication with proper cookie settings
var authBuilder = builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        options.SlidingExpiration = true;
        options.Cookie.Name = ".Medhasya.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.IsEssential = true;
    });

// Add Facebook authentication - only if credentials are configured
var facebookAppId = builder.Configuration["Authentication:Facebook:AppId"];
var facebookAppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];

if (!string.IsNullOrEmpty(facebookAppId) && !string.IsNullOrEmpty(facebookAppSecret) &&
    !facebookAppId.StartsWith("${") && !facebookAppSecret.StartsWith("${"))
{
    authBuilder.AddFacebook(options =>
    {
        options.AppId = facebookAppId;
        options.AppSecret = facebookAppSecret;
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Events.OnRemoteFailure = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(context.Failure, "Facebook authentication failed");
            context.Response.Redirect("/Account/Login?error=FacebookAuthFailed");
            context.HandleResponse();
            return Task.CompletedTask;
        };
    });
}

// Add Google authentication - only if credentials are configured
var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];

if (!string.IsNullOrEmpty(googleClientId) && !string.IsNullOrEmpty(googleClientSecret) &&
    !googleClientId.StartsWith("${") && !googleClientSecret.StartsWith("${"))
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Events.OnRemoteFailure = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(context.Failure, "Google authentication failed");
            context.Response.Redirect("/Account/Login?error=GoogleAuthFailed");
            context.HandleResponse();
            return Task.CompletedTask;
        };
    });
}

// Add Azure B2C authentication
var azureB2CConfig = builder.Configuration.GetSection("AzureB2C");
var b2cClientSecret = azureB2CConfig["ClientSecret"];

if (!string.IsNullOrEmpty(b2cClientSecret) && !b2cClientSecret.StartsWith("${"))
{
    authBuilder.AddOpenIdConnect("AzureB2C", options =>
    {
        options.Authority = $"{azureB2CConfig["Instance"]}/{azureB2CConfig["Domain"]}/{azureB2CConfig["SignUpSignInPolicyId"]}/v2.0";
        options.ClientId = azureB2CConfig["ClientId"];
        options.ClientSecret = b2cClientSecret;
        options.ResponseType = "code";
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("offline_access");
        options.CallbackPath = new PathString(azureB2CConfig["CallbackPath"] ?? "/signin-oidc");
        options.SignedOutCallbackPath = new PathString("/Account/Logout");
        options.SaveTokens = true;
        options.UseTokenLifetime = true;
        options.Events.OnRemoteFailure = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(context.Failure, "Azure B2C authentication failed");
            context.Response.Redirect("/Account/Login?error=B2CAuthFailed");
            context.HandleResponse();
            return Task.CompletedTask;
        };
    });
}

// Add Antiforgery with secure cookie settings
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.IsEssential = true;
});

// Add Authorization
builder.Services.AddAuthorization();

// Add services to the container
builder.Services.AddRazorPages();
builder.Services.AddControllers();

// Configure HTTP Client with typed API client
// Uses MessagePack for binary serialization to improve performance
var apiUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7105";
builder.Services.AddHttpClient<IApiClient, ApiClient>(client =>
{
    client.BaseAddress = new Uri(apiUrl);
    // Prefer MessagePack for better performance, fallback to JSON
    client.DefaultRequestHeaders.Add("Accept", "application/x-msgpack, application/json;q=0.9");
})
.ConfigureHttpClient(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Add HttpClientFactory for performance service
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();

// Configure Azure Blob Storage
var blobConnectionString = builder.Configuration["AzureBlob:ConnectionString"];
if (!string.IsNullOrEmpty(blobConnectionString) && !blobConnectionString.StartsWith("${"))
{
    builder.Services.AddSingleton(x => new Azure.Storage.Blobs.BlobServiceClient(blobConnectionString));
    builder.Services.AddScoped<IBlobStorageService, BlobStorageService>();
}
else
{
    // Use a mock/local storage service for development
    builder.Services.AddScoped<IBlobStorageService, LocalBlobStorageService>();
}

// Register Services
builder.Services.AddScoped<IFeedService, FeedService>();
builder.Services.AddScoped<IAssetBundlingService, AssetBundlingService>();
builder.Services.AddScoped<IWebPerformanceService, WebPerformanceService>();

// Configure Caching
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IMemoryCacheService, MemoryCacheService>();

var redisConnection = builder.Configuration["Redis:Connection"];
if (!string.IsNullOrEmpty(redisConnection))
{
    try
    {
        builder.Services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnection;
        });
        
        builder.Services.AddSingleton<IRedisCacheService, RedisCacheService>();
    }
    catch
    {
        builder.Services.AddScoped<IMemoryCacheService, MemoryCacheService>();
    }
}

// Add response caching
builder.Services.AddResponseCaching();

// Add logging
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.AddDebug();
});

// Add session with secure cookie settings
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.Name = ".Medhasya.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure HTTPS and cookie policy
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Enforce HTTPS redirection in all environments for modern browsers
app.UseHttpsRedirection();

// Configure Cookie Policy - this ensures secure cookie handling
app.UseCookiePolicy(new CookiePolicyOptions
{
    Secure = CookieSecurePolicy.Always,
    HttpOnly = HttpOnlyPolicy.Always,
    MinimumSameSitePolicy = SameSiteMode.Lax
});

app.UseResponseCaching();
app.UseMiddleware<ResponseCachingMiddleware>();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

// Ensure uploads directory exists
var uploadsPath = Path.Combine(app.Environment.WebRootPath, "uploads", "images");
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}

// Serve static files with caching headers
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        var path = ctx.File.Name.ToLower();
        
        if (path.EndsWith(".css") || path.EndsWith(".js") || 
            path.EndsWith(".jpg") || path.EndsWith(".jpeg") || 
            path.EndsWith(".png") || path.EndsWith(".gif") || 
            path.EndsWith(".woff") || path.EndsWith(".woff2") ||
            path.EndsWith(".webp"))
        {
            ctx.Context.Response.Headers["Cache-Control"] = "public, max-age=31536000, immutable";
            ctx.Context.Response.Headers["Pragma"] = "cache";
        }
        else
        {
            ctx.Context.Response.Headers["Cache-Control"] = "public, max-age=3600";
        }

        if (!ctx.Context.Response.Headers.ContainsKey("ETag"))
        {
            var etag = $"\"{ctx.File.LastModified.Ticks}\"";
            ctx.Context.Response.Headers["ETag"] = etag;
        }
    }
});

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
