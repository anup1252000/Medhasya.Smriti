using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Medhasya.Smriti.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Remove any existing DbContext registrations
            var descriptor = services.SingleOrDefault(d => 
                d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Remove database provider registrations
            var providers = services.Where(d => 
                (d.ServiceType.Namespace?.Contains("EntityFrameworkCore") ?? false) &&
                (d.ServiceType.Name.Contains("Provider") || 
                 d.ServiceType.Name.Contains("Options") ||
                 d.ServiceType.Name.Contains("Extensions"))).ToList();

            foreach (var provider in providers)
            {
                services.Remove(provider);
            }

            // Add DbContext using in-memory database
            services.AddDbContext<ApplicationDbContext>((sp, options) =>
            {
                options.UseInMemoryDatabase("TestDb")
                    .UseLoggerFactory(sp.GetRequiredService<ILoggerFactory>())
                    .EnableSensitiveDataLogging()
                    .EnableDetailedErrors();
            });

            // Build a temporary service provider to ensure the database is created
            var serviceProvider = services.BuildServiceProvider();

            using (var scope = serviceProvider.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<ApplicationDbContext>();
                var logger = scopedServices.GetRequiredService<ILogger<CustomWebApplicationFactory>>();

                try
                {
                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while setting up the test database. Error: {Message}", ex.Message);
                    throw;
                }
            }
        });
    }
}