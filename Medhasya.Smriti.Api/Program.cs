using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using Medhasya.Smriti.Infrastructure;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Api.Formatters;
using Medhasya.Smriti.Api.Middleware;
using Medhasya.Smriti.Infrastructure.Optimization;
using Medhasya.Smriti.Infrastructure.SignalR;
using Medhasya.Smriti.Api.Hubs;
using Medhasya.Smriti.Api.Services;
using System.IO.Compression;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();

// OPTIMIZATION: Add response compression for 70-80% bandwidth reduction
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<GzipCompressionProvider>();
  options.Providers.Add<BrotliCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
   new[] { "application/json", "text/json", "application/x-msgpack" });
});

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});

// Configure JSON serialization options for API responses
builder.Services.Configure<JsonOptions>(options =>
{
    // Enable case-insensitive property binding for incoming requests
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
 // Format JSON output for readability in development
    options.JsonSerializerOptions.WriteIndented = true;
});

// OPTIMIZATION: Register memory optimization service
builder.Services.AddSingleton<IMemoryOptimizationService, MemoryOptimizationService>();

// Add Swagger/OpenAPI documentation with Azure B2C security
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
 Title = "Medhasya API", 
  Version = "v1",
    Description = "API for Medhasya.Smriti - A social networking platform with Azure B2C authentication"
    });

    // Configure Swagger to use Azure B2C
    var azureB2CConfig = builder.Configuration.GetSection("AzureB2C");
    var clientId = azureB2CConfig["ClientId"];
    var tenantId = azureB2CConfig["TenantId"];
    var domain = azureB2CConfig["Domain"];
    var instance = azureB2CConfig["Instance"];
    var signUpSignInPolicy = azureB2CConfig["SignUpSignInPolicyId"] ?? "B2C_1_SignUpSignIn";

    // OAuth2 configuration for Azure B2C
    c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
  Type = SecuritySchemeType.OAuth2,
        Description = "OAuth2 with Azure B2C",
    Flows = new OpenApiOAuthFlows
   {
    AuthorizationCode = new OpenApiOAuthFlow
       {
       AuthorizationUrl = new Uri($"{instance.TrimEnd('/')}/oauth2/v2.0/authorize?p={signUpSignInPolicy}"),
   TokenUrl = new Uri($"{instance.TrimEnd('/')}/oauth2/v2.0/token?p={signUpSignInPolicy}"),
       Scopes = new Dictionary<string, string>
   {
    { "openid", "OpenID" },
    { "profile", "Profile" },
     { "offline_access", "Offline Access" }
    }
       }
      }
    });

 c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
 {
     new OpenApiSecurityScheme
         {
  Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "oauth2" },
    Scheme = "oauth2",
     Name = "oauth2",
  In = ParameterLocation.Header
 },
        new List<string> { }
   }
    });
});

// Add API controllers
builder.Services.AddControllers(options =>
{
    // Add MessagePack input/output formatters for binary serialization support
    // Insert MessagePack formatters at the beginning to give them higher priority
    options.InputFormatters.Insert(0, new SafeMessagePackInputFormatter());
    options.OutputFormatters.Insert(0, new SafeMessagePackOutputFormatter());
    
    // Configure content negotiation to prefer MessagePack
    options.RespectBrowserAcceptHeader = true;
    options.ReturnHttpNotAcceptable = false;
})
.AddJsonOptions(options =>
{
    // Enable case-insensitive property binding for incoming requests
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    // Format JSON output for readability in development
    options.JsonSerializerOptions.WriteIndented = true;
});

// Register MediatR for CQRS pattern
// Scans the Application and current assembly for command/query handlers
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(CreateUserCommand).Assembly);
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
});

// Configure authentication based on environment
if (builder.Environment.IsEnvironment("Testing"))
{
    // Testing environment: Skip Azure B2C authentication and use in-memory database
    builder.Services.AddInfrastructureServices(builder.Configuration);
    
    // Add JWT for testing
    var jwtKey = builder.Configuration["Jwt:SecretKey"] ?? "your-secret-key-min-32-chars-required";
    var key = System.Text.Encoding.ASCII.GetBytes(jwtKey);
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false
            };
        });
}
else
{
    // Production/Development environment: Configure both Azure B2C and JWT
    var azureB2CSettings = builder.Configuration.GetSection("AzureB2C");
    var jwtKey = builder.Configuration["Jwt:SecretKey"] ?? "your-secret-key-min-32-chars-required";
    var keyBytes = System.Text.Encoding.ASCII.GetBytes(jwtKey);

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApp(azureB2CSettings)
        .EnableTokenAcquisitionToCallDownstreamApi()
        .AddInMemoryTokenCaches()
        .Services.AddAuthentication()
        .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(keyBytes),
                ValidateIssuer = false,
                ValidateAudience = false
            };
        });

    // Register infrastructure services (database, repositories, caching)
    builder.Services.AddInfrastructureServices(builder.Configuration);
}

// Add authorization policies
builder.Services.AddAuthorization();

// Add SignalR services (Phase 3)
builder.Services.AddSignalR(options =>
{
    options.KeepAliveInterval = TimeSpan.FromSeconds(30);
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
    options.MaximumReceiveMessageSize = 1024 * 1024; // 1MB max message size
});

// Register SignalR Connection Management (Phase 3)
builder.Services.AddSingleton<IConnectionManager, ConnectionManager>();
builder.Services.AddSingleton<IOfflineMessageStore, OfflineMessageStore>();

// Register SignalR Services (Phase 3)
builder.Services.AddScoped<SignalRService>();
builder.Services.AddScoped<ISignalRNotificationService>(sp => sp.GetRequiredService<SignalRService>());
builder.Services.AddScoped<ISignalRFeedService>(sp => sp.GetRequiredService<SignalRService>());
builder.Services.AddScoped<ISignalRPresenceService>(sp => sp.GetRequiredService<SignalRService>());
builder.Services.AddScoped<ISignalRReactionService>(sp => sp.GetRequiredService<SignalRService>());

 // Register Week 2 Services (Phase 3)
builder.Services.AddScoped<ISearchUpdateService, SearchUpdateService>();

// Register Broadcast Services for Application Layer (Phase 3 Week 2)
builder.Services.AddScoped<Medhasya.Smriti.Application.Services.INotificationBroadcastService, NotificationBroadcastService>();
builder.Services.AddScoped<Medhasya.Smriti.Application.Services.IFeedBroadcastService, FeedBroadcastService>();

// Register Presence and Engagement Services (Phase 3 Week 2 - Continued)
builder.Services.AddScoped<Medhasya.Smriti.Application.Services.IPresenceBroadcastService, PresenceBroadcastService>();
builder.Services.AddScoped<Medhasya.Smriti.Application.Services.IEngagementBroadcastService, EngagementBroadcastService>();

// Register Rate Limiting (Phase 3 Week 3)
builder.Services.AddScoped<IRateLimitingService, RateLimitingService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Enable Swagger UI in development environment
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
    var azureB2CConfig = app.Configuration.GetSection("AzureB2C");
        var clientId = azureB2CConfig["ClientId"];
    var instance = azureB2CConfig["Instance"];
var signUpSignInPolicy = azureB2CConfig["SignUpSignInPolicyId"] ?? "B2C_1_SignUpSignIn";

    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Medhasya API v1");
        c.OAuthClientId(clientId);
  c.OAuthUsePkce();

    // Explicitly set scopes for B2C
 c.OAuthScopes("openid", "profile", "offline_access");

  // Also, add the additional query parameters that B2C needs
   c.OAuthAdditionalQueryStringParams(new Dictionary<string, string>
{
 { "p", signUpSignInPolicy }
 });
    });
}

// OPTIMIZATION: Use response compression middleware (Phase 1)
app.UseResponseCompression();

// OPTIMIZATION: Add performance monitoring middleware
app.UseMiddleware<PerformanceMonitoringMiddleware>();

// OPTIMIZATION: Add cache headers middleware
app.UseMiddleware<CacheHeadersMiddleware>();

// OPTIMIZATION: Add compression optimization middleware
app.UseMiddleware<CompressionOptimizationMiddleware>();

// OPTIMIZATION: Add ETag middleware for HTTP caching support (Phase 3)
app.UseETag();

// Redirect HTTP to HTTPS in production
app.UseHttpsRedirection();

// Apply authentication and authorization middleware in non-testing environments
if (!app.Environment.IsEnvironment("Testing"))
{
    // Add authentication middleware to the pipeline
    app.UseAuthentication();
  // Add authorization middleware to check user permissions
    app.UseAuthorization();
}

// Map controller routes
app.MapControllers();

// Map SignalR Hubs (Phase 3)
app.MapHub<NotificationHub>("/hubs/notifications");
app.MapHub<FeedHub>("/hubs/feed");
app.MapHub<PresenceHub>("/hubs/presence");
app.MapHub<ReactionHub>("/hubs/reactions");

// Map Week 2 Hubs (Phase 3)
app.MapHub<TypingIndicatorHub>("/hubs/typing");
app.MapHub<SearchHub>("/hubs/search");

// Health check endpoint (no auth required)
app.MapGet("/health", () => Results.Ok("API is healthy"))
    .WithName("Health")
    .WithOpenApi()
    .AllowAnonymous();

// Start the application
app.Run();

// Make the Program class public for WebApplicationFactory integration testing
public partial class Program { }
