using Medhasya.Smriti.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Medhasya.Smriti.Application.Users.Commands;
using Medhasya.Smriti.Application.Users.Queries;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Repositories;
using MediatR;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove all EF Core related services including providers
            var descriptors = services.Where(d => 
                d.ServiceType.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true ||
                d.ImplementationType?.Namespace?.StartsWith("Microsoft.EntityFrameworkCore") == true ||
                d.ServiceType == typeof(ApplicationDbContext)).ToList();

            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }

            // Add new InMemory database registration with pooling disabled for tests
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase("TestDb")
                       .EnableDetailedErrors()
                       .EnableSensitiveDataLogging();
            }, contextLifetime: ServiceLifetime.Scoped, optionsLifetime: ServiceLifetime.Scoped);

            // Register repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

            // Register MediatR handlers
            var assembly = typeof(CreateUserCommand).Assembly;
            services.AddMediatR(assembly);

            // Build the service provider
            var sp = services.BuildServiceProvider();

            // Create a scope to obtain a reference to the database context
            using (var scope = sp.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<ApplicationDbContext>();

                try
                {
                    // Ensure the database is created and in a clean state
                    db.Database.EnsureDeleted();
                    db.Database.EnsureCreated();
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while setting up the test database", ex);
                }
            }
        });
    }
}