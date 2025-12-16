using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Persistence;
using Medhasya.Smriti.Infrastructure.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Medhasya.Smriti.Api.IntegrationTest;

/// <summary>
/// WebApplicationFactory for creating a test instance of the web application.
/// Configures the application to use an in-memory database for testing and sets up test authentication.
/// </summary>
public class IntegrationTestFixture : WebApplicationFactory<Program>
{
    private readonly string _databaseName;

    /// <summary>
    /// Initializes a new instance of the IntegrationTestFixture.
    /// Creates a unique in-memory database name for test isolation.
    /// </summary>
    public IntegrationTestFixture()
    {
        _databaseName = $"TestDb_{Guid.NewGuid()}";
    }

    /// <summary>
    /// Configures the web host for testing by replacing the production database
    /// configuration with an in-memory database and setting up test authentication.
    /// </summary>
    /// <param name="builder">The IWebHostBuilder to configure.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Step 1: Remove ALL database-related services to avoid provider conflicts
            // This is critical to prevent "multiple database providers" error
            var descriptorsToRemove = services
                .Where(d => 
                    d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                    d.ServiceType == typeof(DbContextOptions) ||
                    d.ServiceType == typeof(ApplicationDbContext) ||
                    d.ServiceType.Name.Contains("DbContext") ||
                    d.ServiceType.Namespace?.Contains("EntityFrameworkCore") == true ||
                    d.ImplementationType?.Namespace?.Contains("Npgsql") == true ||
                    d.ServiceType.ToString().Contains("Npgsql"))
                .ToList();

            foreach (var descriptor in descriptorsToRemove)
            {
                services.Remove(descriptor);
            }

            // Step 2: Remove existing repository registrations to ensure clean slate
            var repositoryDescriptors = services
                .Where(d => 
                    d.ServiceType == typeof(IPostRepository) ||
                    d.ServiceType == typeof(IUserRepository) ||
                    d.ServiceType == typeof(IRepository<Like>) ||
                    d.ServiceType == typeof(IRepository<Comment>) ||
                    d.ServiceType == typeof(IRepository<Connection>) ||
                    d.ServiceType == typeof(IRepository<Education>) ||
                    d.ServiceType == typeof(IRepository<Experience>) ||
                    d.ServiceType == typeof(IRepository<Skill>))
                .ToList();
    
            foreach (var repo in repositoryDescriptors)
            {
                services.Remove(repo);
            }

            // Step 3: Register in-memory database for testing
            // Use a unique database name for test isolation
            services.AddDbContext<ApplicationDbContext>(
                options => options.UseInMemoryDatabase(_databaseName),
                ServiceLifetime.Scoped);

            // Step 4: Register repositories for testing
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRepository<Like>, LikeRepository>();
            services.AddScoped<IRepository<Comment>, CommentRepository>();
            services.AddScoped<IRepository<Connection>, ConnectionRepository>();
            services.AddScoped<IRepository<Education>, EducationRepository>();
            services.AddScoped<IRepository<Experience>, ExperienceRepository>();
            services.AddScoped<IRepository<Skill>, SkillRepository>();

            // Step 5: Configure test authentication
            // Remove any existing authentication configuration
            var authDescriptor = services.FirstOrDefault(
                d => d.ServiceType == typeof(IAuthenticationSchemeProvider));
            if (authDescriptor != null)
            {
                services.Remove(authDescriptor);
            }

            // Add test authentication scheme
            services.AddAuthentication(defaultScheme: "TestScheme")
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                "TestScheme", options => { });
        });
    }
}

/// <summary>
/// Base class for integration tests providing common setup and utilities.
/// Inherits from xUnit's IClassFixture to utilize the IntegrationTestFixture.
/// </summary>
public abstract class IntegrationTestBase : IClassFixture<IntegrationTestFixture>
{
    protected readonly HttpClient Client;
    protected readonly IServiceScope Scope;
    protected readonly ApplicationDbContext DbContext;

    /// <summary>
    /// Initializes a new instance of the IntegrationTestBase.
    /// Sets up the HTTP client, service scope, and database context for testing.
    /// </summary>
    /// <param name="fixture">The IntegrationTestFixture providing the test web application.</param>
    protected IntegrationTestBase(IntegrationTestFixture fixture)
    {
        // Use the factory directly without calling WithWebHostBuilder again
        // The ConfigureWebHost method already handles all configuration
        var application = fixture;

        // Create an HTTP client for making requests to the test application
        // AllowAutoRedirect is disabled to test redirect responses explicitly
        Client = application.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        // Create a service scope for accessing application services like DbContext
        Scope = application.Services.CreateScope();
        
        // Get the DbContext instance for database assertions and setup
        DbContext = Scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        // Create the database schema in the in-memory database
        DbContext.Database.EnsureCreated();
    }

    /// <summary>
    /// Authenticates the HTTP client with test claims.
    /// Sets up a bearer token and claims for authenticated requests.
    /// </summary>
    /// <param name="userId">The unique identifier of the user to authenticate as.</param>
    /// <param name="email">The email address of the user.</param>
    protected async Task AuthenticateAsync(Guid userId, string email)
    {
        // Create claims that simulate an authenticated user
        // These claims are used by the TestAuthHandler
        var claims = new Dictionary<string, object>
        {
            { "sub", userId.ToString() },       // Subject (user ID)
            { "email", email },
            { "exp", DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds() }  // Expiration
        };

        // Create a test JWT token by encoding claims as Base64
        // This is a simplified token for testing purposes (not cryptographically signed)
        var token = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(claims)
            )
        );

        // Set the Authorization header with the Bearer token
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
   
        // Store claims in the static TestAuthHandler for identity verification
        TestAuthHandler.Claims = claims;

        await Task.CompletedTask;
    }
}