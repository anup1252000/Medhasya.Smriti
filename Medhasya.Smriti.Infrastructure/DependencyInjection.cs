using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Medhasya.Smriti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Infrastructure;

/// <summary>
/// Configures and registers infrastructure services including database context and repositories
/// in the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the dependency injection container.
    /// Configures the database context with support for both SQLite (in-memory and file-based) and PostgreSQL,
    /// and registers all repository implementations.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The application configuration containing connection strings and settings.</param>
    /// <returns>The updated service collection for chaining.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the 'DefaultConnection' connection string is not found in configuration.</exception>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Add memory cache service for caching frequently accessed data
        services.AddMemoryCache();

        // Configure Entity Framework Core database context
        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            }

            // Use SQLite for in-memory databases (useful for testing)
            // Otherwise, use PostgreSQL for production/development databases
            if (connectionString.Contains(":memory:"))
            {
                options.UseSqlite(connectionString);
            }
            else
            {
                options.UseNpgsql(connectionString);
            }
        });

        // Register repositories as scoped services - one instance per request
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPostRepository, PostRepository>();
     
        // Register generic Like repository for CRUD operations
        services.AddScoped<IRepository<Like>, LikeRepository>();

        return services;
    }
}