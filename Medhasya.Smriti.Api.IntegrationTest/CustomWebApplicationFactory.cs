using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Medhasya.Smriti.Infrastructure.Persistence;
using Medhasya.Smriti.Application.Users.Queries;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Infrastructure.Repositories;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Medhasya.Smriti.Api.IntegrationTest;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private SqliteConnection _connection;
    private readonly ILoggerFactory _loggerFactory;

    public CustomWebApplicationFactory()
    {
        _loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Debug);
        });

        _connection = CreateConnection();
    }

    private SqliteConnection CreateConnection()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var logger = _loggerFactory.CreateLogger<CustomWebApplicationFactory>();

        builder.ConfigureServices(services =>
        {
            try
            {
                // Remove existing DbContext registrations
                RemoveExistingDbContextRegistrations(services);

                // Configure JSON options
                ConfigureJsonOptions(services);

                // Add SQLite database for testing
                services.AddDbContext<ApplicationDbContext>((sp, options) =>
                {
                    options.UseSqlite(_connection);
                    options.UseLoggerFactory(_loggerFactory);
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();
                }, ServiceLifetime.Singleton);

                // Register repositories and services
                services.AddMemoryCache();
                services.TryAddScoped<IUserRepository, UserRepository>();

                // Register MediatR handlers
                services.AddMediatR(cfg => 
                {
                    cfg.RegisterServicesFromAssemblyContaining<GetUserByIdQuery>();
                    cfg.Lifetime = ServiceLifetime.Scoped;
                });

                // Create database schema
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                logger.LogInformation("Creating database schema...");
                db.Database.EnsureCreated();
                logger.LogInformation("Database schema created successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while configuring the test services");
                throw;
            }
        });

        builder.ConfigureLogging(logging =>
        {
            logging.ClearProviders();
            logging.AddConsole();
            logging.SetMinimumLevel(LogLevel.Debug);
        });

        builder.UseEnvironment("Testing");
    }

    private static void RemoveExistingDbContextRegistrations(IServiceCollection services)
    {
        var descriptor = services.SingleOrDefault(
            d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
        if (descriptor != null)
        {
            services.Remove(descriptor);
        }

        services.RemoveAll<ApplicationDbContext>();
    }

    private static void ConfigureJsonOptions(IServiceCollection services)
    {
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
        {
            options.SerializerOptions.PropertyNameCaseInsensitive = jsonOptions.PropertyNameCaseInsensitive;
            options.SerializerOptions.ReferenceHandler = jsonOptions.ReferenceHandler;
            options.SerializerOptions.DefaultIgnoreCondition = jsonOptions.DefaultIgnoreCondition;
        });

        services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
        {
            options.JsonSerializerOptions.PropertyNameCaseInsensitive = jsonOptions.PropertyNameCaseInsensitive;
            options.JsonSerializerOptions.ReferenceHandler = jsonOptions.ReferenceHandler;
            options.JsonSerializerOptions.DefaultIgnoreCondition = jsonOptions.DefaultIgnoreCondition;
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_connection != null)
            {
                _connection.Close();
                _connection.Dispose();
                _connection = null;
            }
        }

        base.Dispose(disposing);
    }
}