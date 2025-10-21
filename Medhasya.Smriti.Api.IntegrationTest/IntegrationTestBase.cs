using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Medhasya.Smriti.Infrastructure.Persistence;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Xunit;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class IntegrationTestBase : IDisposable
{
    protected readonly HttpClient Client;
    private readonly SqliteConnection _connection;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly IServiceScope _scope;

    protected IntegrationTestBase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((context, config) =>
                {
                    config.Sources.Clear();
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:DefaultConnection"] = "DataSource=:memory:;Cache=Shared"
                    });
                });

                builder.UseEnvironment("Testing");

                builder.ConfigureServices(services =>
                {
                    // Remove existing DB registrations
                    RemoveDbContext<ApplicationDbContext>(services);

                    // Remove existing authentication
                    services.RemoveAll(typeof(JwtBearerHandler));
                    services.RemoveAll(typeof(AuthenticationHandler<JwtBearerOptions>));

                    // Configure test DB context
                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseSqlite(_connection);
                        options.EnableSensitiveDataLogging();
                    });

                    // Configure no authentication
                    services.PostConfigure<AuthenticationOptions>(options =>
                    {
                        options.DefaultScheme = null;
                        options.DefaultAuthenticateScheme = null;
                        options.DefaultChallengeScheme = null;
                    });

                    services.PostConfigureAll<JwtBearerOptions>(options =>
                    {
                        options.Authority = "";
                        options.Audience = "";
                        options.RequireHttpsMetadata = false;
                        options.TokenValidationParameters.ValidateIssuer = false;
                        options.TokenValidationParameters.ValidateAudience = false;
                        options.TokenValidationParameters.ValidateLifetime = false;
                        options.TokenValidationParameters.ValidateIssuerSigningKey = false;
                    });
                });
            });

        _scope = _factory.Services.CreateScope();

        // Ensure database is created
        var context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();

        Client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        Client.DefaultRequestHeaders.Accept.Clear();
        Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    private static void RemoveDbContext<T>(IServiceCollection services) where T : DbContext
    {
        var descriptors = services.Where(d =>
            d.ServiceType == typeof(DbContextOptions<T>) ||
            d.ServiceType == typeof(DbContextOptions) ||
            d.ServiceType == typeof(T)).ToList();

        foreach (var descriptor in descriptors)
        {
            services.Remove(descriptor);
        }
    }

    protected async Task ResetDatabaseAsync()
    {
        var context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
    }

    public virtual void Dispose()
    {
        _scope.Dispose();
        Client.Dispose();
        _connection.Dispose();
        _factory.Dispose();
    }
}