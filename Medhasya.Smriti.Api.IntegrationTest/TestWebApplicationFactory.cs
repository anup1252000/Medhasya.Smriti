using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Medhasya.Smriti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly DatabaseFixture _dbFixture;

    public TestWebApplicationFactory(DatabaseFixture dbFixture)
    {
        _dbFixture = dbFixture;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove existing DbContext registrations
            var descriptor = services.SingleOrDefault(d => 
                d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            var contextDescriptor = services.SingleOrDefault(d => 
                d.ServiceType == typeof(ApplicationDbContext));
            
            if (contextDescriptor != null)
            {
                services.Remove(contextDescriptor);
            }

            // Register test database context
            services.AddScoped(_ => _dbFixture.CreateDbContext());
        });
    }

    public async Task ResetDatabaseAsync()
    {
        using var context = _dbFixture.CreateDbContext();
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
    }
}