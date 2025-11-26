using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Caching;

namespace Medhasya.Smriti.Infrastructure.Caching;

/// <summary>
/// OPTIMIZATION: Factory for selecting the appropriate caching implementation.
/// Supports both in-memory (for testing) and Redis (for production/distributed scenarios).
/// </summary>
public static class CachingServiceFactory
{
    /// <summary>
    /// Adds the appropriate caching service based on configuration.
    /// Supports:
    /// - Redis (Docker or Azure Redis Cache) for production
    /// - In-memory for testing
    /// </summary>
    public static IServiceCollection AddDistributedCachingService(
        this IServiceCollection services,
   IConfiguration configuration)
    {
        var redisConfig = configuration.GetSection("Redis");
  var connectionString = redisConfig["ConnectionString"];
   var enableRedis = bool.TryParse(redisConfig["Enabled"], out var enabled) && enabled;

    // Register Redis configuration
        services.Configure<RedisConfiguration>(c =>
  {
     c.ConnectionString = connectionString;
        c.InstanceName = redisConfig["InstanceName"] ?? "MedhasyaSmriti:";
  c.UseSsl = bool.TryParse(redisConfig["UseSsl"], out var ssl) && ssl;
     c.AbortOnConnectFail = bool.TryParse(redisConfig["AbortOnConnectFail"], out var abort) ? abort : true;
            c.AllowAdmin = bool.TryParse(redisConfig["AllowAdmin"], out var admin) && admin;
c.ClientName = redisConfig["ClientName"] ?? "MedhasyaSmriti";
     if (int.TryParse(redisConfig["DefaultDatabase"], out var dbNumber))
 {
  c.DefaultDatabase = dbNumber;
   }
      });

    if (enableRedis && !string.IsNullOrEmpty(connectionString))
{
         return AddRedisDistributedCache(services, configuration);
  }

     // Fallback to in-memory cache for testing/local development
      return AddInMemoryDistributedCache(services);
    }

  /// <summary>
    /// Adds Redis distributed cache with support for Docker and Azure Redis Cache.
 /// </summary>
    private static IServiceCollection AddRedisDistributedCache(
 IServiceCollection services,
 IConfiguration configuration)
    {
        var redisConfig = configuration.GetSection("Redis");
   var connectionString = redisConfig["ConnectionString"];

 services.AddStackExchangeRedisCache(options =>
    {
 options.Configuration = connectionString;
     });

// Register Redis query cache service
    services.AddScoped<IQueryCacheService>(provider =>
        {
      var distributedCache = provider.GetRequiredService<IDistributedCache>();
  var options = provider.GetRequiredService<IOptions<RedisConfiguration>>();
  var logger = provider.GetRequiredService<ILogger<RedisQueryCacheService>>();
      return new RedisQueryCacheService(distributedCache, options.Value, logger);
     });

        // Log that Redis is enabled
      services.AddSingleton<ICacheServiceInfo>(provider =>
{
 var options = provider.GetRequiredService<IOptions<RedisConfiguration>>();
       return new CacheServiceInfo 
   {
     Type = CacheType.Redis,
         IsDocker = options.Value.IsDocker,
       IsAzureRedis = options.Value.IsAzureRedis,
       ConnectionInfo = options.Value.ConnectionString ?? "Not configured"
      };
 });

   return services;
    }

    /// <summary>
    /// Adds in-memory distributed cache fallback (for testing/local development).
    /// </summary>
    private static IServiceCollection AddInMemoryDistributedCache(IServiceCollection services)
    {
  // Add both memory cache and distributed memory cache
      services.AddMemoryCache();
  services.AddDistributedMemoryCache();

  // Register in-memory query cache service
  services.AddScoped<IQueryCacheService>(provider =>
       {
  var memoryCache = provider.GetRequiredService<IMemoryCache>();
          return new QueryCacheService(memoryCache);
    });

    // Log that in-memory is being used
  services.AddSingleton<ICacheServiceInfo>(provider =>
   {
  return new CacheServiceInfo 
     {
    Type = CacheType.Memory,
    IsDocker = false,
    IsAzureRedis = false,
 ConnectionInfo = "In-Memory Cache"
 };
   });

     return services;
    }
}

/// <summary>
/// Information about the active caching service.
/// </summary>
public interface ICacheServiceInfo
{
  CacheType Type { get; }
    bool IsDocker { get; }
    bool IsAzureRedis { get; }
    string ConnectionInfo { get; }
}

/// <summary>
/// Information about the active caching service implementation.
/// </summary>
public class CacheServiceInfo : ICacheServiceInfo
{
   public CacheType Type { get; set; }
  public bool IsDocker { get; set; }
    public bool IsAzureRedis { get; set; }
    public string ConnectionInfo { get; set; } = string.Empty;
}

/// <summary>
/// Cache service type enum.
/// </summary>
public enum CacheType
{
    Memory = 0,
    Redis = 1,
  AzureRedis = 2
}
