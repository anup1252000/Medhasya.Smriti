using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Medhasya.Smriti.Infrastructure.Persistence;
using System.Net.Http.Headers;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Hosting;
using Xunit;

namespace Medhasya.Smriti.Api.IntegrationTest;

public abstract class IntegrationTest : IAsyncLifetime
{
    protected readonly HttpClient Client;
    private readonly IServiceScope _scope;
    private readonly SqliteConnection _connection;
    private readonly WebApplicationFactory<Program> _factory;

    protected IntegrationTest()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");

                builder.ConfigureServices(services =>
                {
                    // Remove the app's DbContext registration
                    services.RemoveDbContext<ApplicationDbContext>();

                    // Add SQLite DbContext
                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseSqlite(_connection);
                    }, ServiceLifetime.Scoped, ServiceLifetime.Scoped);
                });
            });

        _scope = _factory.Services.CreateScope();
        
        // Ensure database is created
        var context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();

        Client = _factory.CreateClient();
        Client.DefaultRequestHeaders.Accept.Clear();
        Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public virtual async Task InitializeAsync()
    {
        var context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
    }

    public virtual async Task DisposeAsync()
    {
        _scope.Dispose();
        await _connection.DisposeAsync();
        await _factory.DisposeAsync();
    }
}

public static class ServiceCollectionExtensions
{
    public static void RemoveDbContext<T>(this IServiceCollection services) where T : DbContext
    {
        var descriptor = services.SingleOrDefault(
            d => d.ServiceType == typeof(DbContextOptions<T>));
        
        if (descriptor != null)
        {
            services.Remove(descriptor);
        }

        var contextDescriptor = services.SingleOrDefault(
            d => d.ServiceType == typeof(T));
        
        if (contextDescriptor != null)
        {
            services.Remove(contextDescriptor);
        }
    }
}