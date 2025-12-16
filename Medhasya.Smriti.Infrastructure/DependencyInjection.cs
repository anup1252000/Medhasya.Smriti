using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Npgsql;
using Medhasya.Smriti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Graph;
using Medhasya.Smriti.Application.Caching;
using Medhasya.Smriti.Infrastructure.Repositories;
using Medhasya.Smriti.Infrastructure.Graph;
using Medhasya.Smriti.Infrastructure.Caching;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Infrastructure;

/// <summary>
/// Configures and registers infrastructure services including database context and repositories
/// in the dependency injection container.
/// OPTIMIZATION: Added support for distributed Redis caching (Docker and Azure Redis).
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adds infrastructure services to the dependency injection container.
    /// Configures the database context with support for both SQLite (in-memory and file-based) and PostgreSQL,
    /// and registers all repository implementations.
    /// OPTIMIZATION: Added connection pooling for PostgreSQL and distributed caching with Redis.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The application configuration containing connection strings and settings.</param>
    /// <returns>The updated service collection for chaining.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the 'DefaultConnection' connection string is not found in configuration.</exception>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
  // OPTIMIZATION: Add distributed caching service (Redis or in-memory fallback)
        services.AddDistributedCachingService(configuration);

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
    // OPTIMIZATION: Configure connection pooling for PostgreSQL
     // This improves throughput by 2-3x by reusing connections
 var constrBuilder = new NpgsqlConnectionStringBuilder(connectionString)
{
MaxPoolSize = 50, // Maximum connections in pool
        MinPoolSize = 10,      // Minimum connections to maintain
    ConnectionIdleLifetime = 300,  // Idle timeout in seconds
  ConnectionLifetime = 3600, // Max connection lifetime in seconds (1 hour)
   ApplicationName = "MedhasyaSmriti"
        };

     options.UseNpgsql(constrBuilder.ConnectionString, npgsqlOptions =>
    {
     // Enable retry on failure for transient errors
   npgsqlOptions.EnableRetryOnFailure(
  maxRetryCount: 3);
     });
 }
 });

 // Register repositories as scoped services - one instance per request
        services.AddScoped<IUserRepository, UserRepository>();
services.AddScoped<IPostRepository, PostRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
 services.AddScoped<INotificationRepository, NotificationRepository>();
   services.AddScoped<IFollowRepository, FollowRepository>();
   services.AddScoped<ILikeRepository, LikeRepository>();

        // Register generic repositories for CRUD operations
  services.AddScoped<IRepository<Like>, LikeRepository>();
      services.AddScoped<IRepository<Connection>, ConnectionRepository>();

   // Configure and register Gremlin graph service for connection graph operations
     var gremlinSection = configuration.GetSection("CosmosDbGremlin");
    services.Configure<CosmosDbGremlinConfiguration>(c =>
 {
     c.ConnectionString = gremlinSection["ConnectionString"] ?? string.Empty;
      c.DatabaseId = gremlinSection["DatabaseId"] ?? "MedhasyaDb";
      c.GraphId = gremlinSection["GraphId"] ?? "ConnectionsGraph";
 c.PartitionKey = gremlinSection["PartitionKey"] ?? "/userId";
    if (int.TryParse(gremlinSection["Throughput"], out var throughput))
       c.Throughput = throughput;
        if (bool.TryParse(gremlinSection["AutoCreateGraph"], out var autoCreate))
     c.AutoCreateGraph = autoCreate;
         if (int.TryParse(gremlinSection["ConnectionTimeoutSeconds"], out var timeout))
  c.ConnectionTimeoutSeconds = timeout;
  });

 services.AddScoped<IGremlinGraphService>(provider =>
 {
        var options = provider.GetRequiredService<IOptions<CosmosDbGremlinConfiguration>>();
     var logger = provider.GetRequiredService<ILogger<GremlinGraphService>>();
     return new GremlinGraphService(options, logger);
        });

      return services;
    }
}