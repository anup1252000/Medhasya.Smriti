using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Repositories;

namespace Medhasya.Smriti.Infrastructure.Persistence;

public static class PersistenceServiceRegistration
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? Environment.GetEnvironmentVariable("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' not found. Ensure it is properly configured in appsettings.json or environment variables");

        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseNpgsql(connectionString)
                  .UseLoggerFactory(sp.GetRequiredService<ILoggerFactory>());
        });

        // Register repositories
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>)); 
        services.AddScoped<IUserRepository, UserRepository>();
        
        return services;
    }
}
