using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Repositories;
using Medhasya.Smriti.Domain.Entities;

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

        // Add memory cache
        services.AddMemoryCache();

        // Register repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRepository<Experience>, ExperienceRepository>();
        services.AddScoped<IRepository<Education>, EducationRepository>();
        services.AddScoped<IRepository<Skill>, SkillRepository>();
        services.AddScoped<IRepository<Connection>, ConnectionRepository>();
        services.AddScoped<IRepository<Post>, PostRepository>();
        services.AddScoped<IRepository<Comment>, CommentRepository>();
        services.AddScoped<IRepository<Like>, LikeRepository>();

        return services;
    }
}
