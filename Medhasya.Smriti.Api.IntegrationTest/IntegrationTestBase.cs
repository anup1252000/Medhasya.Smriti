using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Persistence;
using Medhasya.Smriti.Infrastructure.Repositories;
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

public class IntegrationTestFixture : WebApplicationFactory<Program>
{
    private readonly string _databaseName;

    public IntegrationTestFixture()
    {
        _databaseName = $"TestDb_{Guid.NewGuid()}";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

            if (descriptor != null)
                services.Remove(descriptor);

            // Remove existing repository registrations to avoid duplicates
            var repositoryDescriptors = services.Where(d => 
                d.ServiceType == typeof(IPostRepository) ||
                d.ServiceType == typeof(IUserRepository)).ToList();
            
            foreach (var repo in repositoryDescriptors)
            {
                services.Remove(repo);
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            // Register repositories for testing
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            // Configure test authentication
            services.AddAuthentication(defaultScheme: "TestScheme")
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    "TestScheme", options => { });
        });
    }
}

public abstract class IntegrationTestBase : IClassFixture<IntegrationTestFixture>
{
    protected readonly HttpClient Client;
    protected readonly IServiceScope Scope;
    protected readonly ApplicationDbContext DbContext;

    protected IntegrationTestBase(IntegrationTestFixture fixture)
    {
        var application = fixture.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services => { });
        });

        Client = application.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        Scope = application.Services.CreateScope();
        DbContext = Scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        DbContext.Database.EnsureCreated();
    }

    protected async Task AuthenticateAsync(Guid userId, string email)
    {
        var claims = new Dictionary<string, object>
        {
            { "sub", userId.ToString() },
            { "email", email },
            { "exp", DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds() }
        };

        var token = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(claims)
            )
        );

        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        TestAuthHandler.Claims = claims;

        await Task.CompletedTask;
    }
}