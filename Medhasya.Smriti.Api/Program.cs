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
    options.InputFormatters.Add(new SafeMessagePackInputFormatter());
    options.OutputFormatters.Add(new SafeMessagePackOutputFormatter());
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
}
else
{
    // Production/Development environment: Configure Azure B2C authentication
    var azureB2CSettings = builder.Configuration.GetSection("AzureB2C");

builder.Services
        .AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApp(azureB2CSettings)
        .EnableTokenAcquisitionToCallDownstreamApi()
     .AddInMemoryTokenCaches();

    // Register infrastructure services (database, repositories, caching)
    builder.Services.AddInfrastructureServices(builder.Configuration);
}

// Add authorization policies
builder.Services.AddAuthorization();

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

// Health check endpoint (no auth required)
app.MapGet("/health", () => Results.Ok("API is healthy"))
    .WithName("Health")
    .WithOpenApi()
    .AllowAnonymous();

// Start the application
app.Run();

// Make the Program class public for WebApplicationFactory integration testing
public partial class Program { }
