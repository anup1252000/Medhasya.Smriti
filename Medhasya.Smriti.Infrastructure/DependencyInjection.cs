using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Medhasya.Smriti.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Repositories;

namespace Medhasya.Smriti.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Add memory cache service first
        services.AddMemoryCache();

        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            }

            if (connectionString.Contains(":memory:"))
            {
                options.UseSqlite(connectionString);
            }
            else
            {
                options.UseNpgsql(connectionString);
            }
        });

        // Register repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPostRepository, PostRepository>();

        return services;
    }
}