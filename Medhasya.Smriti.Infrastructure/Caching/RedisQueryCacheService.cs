using System;
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Medhasya.Smriti.Application.Caching;

namespace Medhasya.Smriti.Infrastructure.Caching;

/// <summary>
/// OPTIMIZATION: Redis-based distributed caching service.
/// Replaces in-memory caching with Redis for better scalability and distributed scenarios.
/// Supports Docker Redis (development) and Azure Redis Cache (production).
/// </summary>
public class RedisQueryCacheService : IQueryCacheService
{
    private readonly IDistributedCache _distributedCache;
    private readonly RedisConfiguration _configuration;
    private readonly ILogger<RedisQueryCacheService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Cache duration policies for different data types.
    /// These durations apply to Redis with expiration keys.
    /// </summary>
    private static readonly Dictionary<string, TimeSpan> CacheDurations = new()
    {
        // Hot data - changes frequently
        { "Feed", TimeSpan.FromMinutes(2) },
      { "PendingRequests", TimeSpan.FromMinutes(3) },
        { "LikeCount", TimeSpan.FromMinutes(1) },
        
  // Warm data - changes occasionally
        { "UserConnections", TimeSpan.FromMinutes(5) },
        { "PostComments", TimeSpan.FromMinutes(5) },
        
        // Cold data - changes rarely
        { "UserProfile", TimeSpan.FromMinutes(15) },
     { "PostDetails", TimeSpan.FromMinutes(10) },
      
  // Default
    { "Default", TimeSpan.FromMinutes(5) }
    };

    public RedisQueryCacheService(
        IDistributedCache distributedCache,
        RedisConfiguration configuration,
      ILogger<RedisQueryCacheService> logger)
    {
      _distributedCache = distributedCache ?? throw new ArgumentNullException(nameof(distributedCache));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

 _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
      WriteIndented = false
        };
    }

    /// <summary>
    /// Gets a value from Redis cache or executes the query if not cached.
    /// OPTIMIZATION: Distributed caching for multi-instance deployments.
    /// </summary>
    public async Task<T?> GetOrSetAsync<T>(string cacheKey, Func<Task<T?>> factory, TimeSpan? duration = null) 
  where T : class
    {
        try
        {
        // Add instance name to key for isolation
      var prefixedKey = $"{_configuration.InstanceName}{cacheKey}";

          // Try to get from Redis
         var cachedData = await _distributedCache.GetStringAsync(prefixedKey);
     if (!string.IsNullOrEmpty(cachedData))
  {
        try
  {
      var cachedValue = JsonSerializer.Deserialize<T>(cachedData, _jsonOptions);
     _logger.LogDebug("Cache hit for key: {CacheKey}", cacheKey);
 return cachedValue;
     }
    catch (JsonException ex)
          {
_logger.LogWarning(ex, "Failed to deserialize cached value for key: {CacheKey}", cacheKey);
      // If deserialization fails, remove the corrupted entry
          await _distributedCache.RemoveAsync(prefixedKey);
   }
  }

  // Cache miss - call factory
            _logger.LogDebug("Cache miss for key: {CacheKey}", cacheKey);
        var value = await factory();

 if (value != null)
            {
         try
          {
                var cacheDuration = duration ?? GetCacheDurationForKey(cacheKey);
                 var serializedValue = JsonSerializer.Serialize(value, _jsonOptions);

        var cacheOptions = new DistributedCacheEntryOptions
                 {
     AbsoluteExpirationRelativeToNow = cacheDuration,
          SlidingExpiration = TimeSpan.FromMinutes(1) // Refresh if accessed
     };

       await _distributedCache.SetStringAsync(prefixedKey, serializedValue, cacheOptions);
         _logger.LogDebug("Cache set for key: {CacheKey} with duration: {Duration}", cacheKey, cacheDuration);
    }
         catch (Exception ex)
                {
            _logger.LogWarning(ex, "Failed to set cache for key: {CacheKey}", cacheKey);
              // Fail gracefully - return the value even if caching fails
        }
 }

            return value;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in cache operation for key: {CacheKey}", cacheKey);
 // Fail gracefully - execute factory without caching
          return await factory();
     }
    }

    /// <summary>
    /// Invalidates a cache entry in Redis.
    /// </summary>
  public async void Invalidate(string cacheKey)
    {
        try
        {
   var prefixedKey = $"{_configuration.InstanceName}{cacheKey}";
      await _distributedCache.RemoveAsync(prefixedKey);
  _logger.LogDebug("Cache invalidated for key: {CacheKey}", cacheKey);
    }
        catch (Exception ex)
        {
    _logger.LogWarning(ex, "Failed to invalidate cache for key: {CacheKey}", cacheKey);
        }
 }

    /// <summary>
    /// Invalidates all cache entries matching a pattern.
    /// OPTIMIZATION: Enables targeted cache invalidation.
    /// Note: Pattern-based invalidation in Redis requires pub/sub or Lua scripts.
    /// For simplicity, this implementation logs the operation and should be called
    /// when specific cache entries need to be cleared.
    /// </summary>
    public async void InvalidateByPattern(string pattern)
  {
  try
{
         _logger.LogInformation(
"Pattern-based invalidation requested for pattern: {Pattern}. " +
              "This requires manual implementation with Redis Lua scripts or pub/sub. " +
    "Current implementation: Clients should call Invalidate() with specific keys.",
           pattern);

    // In a production scenario with Azure Redis or advanced Redis setup,
            // you would use Lua scripts or implement a pub/sub system.
  // For now, applications should use specific Invalidate() calls.
        }
   catch (Exception ex)
        {
      _logger.LogWarning(ex, "Error in pattern-based invalidation for pattern: {Pattern}", pattern);
        }
    }

    /// <summary>
    /// Gets the appropriate cache duration based on cache key type.
    /// </summary>
    private static TimeSpan GetCacheDurationForKey(string cacheKey)
    {
        foreach (var (pattern, duration) in CacheDurations)
    {
       if (cacheKey.Contains(pattern, StringComparison.OrdinalIgnoreCase))
       {
  return duration;
        }
    }

        return CacheDurations["Default"];
    }

    /// <summary>
    /// Checks if Redis connection is healthy.
    /// Useful for monitoring and health checks.
    /// </summary>
    public async Task<bool> IsHealthyAsync()
    {
        try
        {
          var testKey = $"{_configuration.InstanceName}health-check";
     var testValue = DateTime.UtcNow.Ticks.ToString();

   await _distributedCache.SetStringAsync(testKey, testValue, 
      new DistributedCacheEntryOptions 
        { 
    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10) 
     });

    var retrieved = await _distributedCache.GetStringAsync(testKey);
         var isHealthy = retrieved == testValue;

     if (isHealthy)
            {
 await _distributedCache.RemoveAsync(testKey);
         }

       return isHealthy;
}
        catch (Exception ex)
     {
   _logger.LogError(ex, "Redis health check failed");
            return false;
        }
    }

    /// <summary>
    /// Gets cache statistics/info.
    /// For Docker Redis, this provides basic statistics.
    /// For Azure Redis, this shows connection info.
    /// </summary>
    public string GetCacheInfo()
    {
        return $"Redis Cache Configuration - " +
        $"Instance: {_configuration.InstanceName}, " +
               $"Type: {((_configuration.IsAzureRedis ? "Azure Redis Cache" : "Docker Redis"))}, " +
         $"ConnectionString: {MaskConnectionString(_configuration.ConnectionString)}, " +
    $"SSL: {_configuration.UseSsl}";
    }

    /// <summary>
    /// Masks sensitive information in connection string for logging.
    /// </summary>
    private static string MaskConnectionString(string? connectionString)
 {
        if (string.IsNullOrEmpty(connectionString))
     return "Not configured";

        if (connectionString.Contains("password"))
        {
            return System.Text.RegularExpressions.Regex.Replace(
      connectionString, 
@"password=[^,]*", 
        "password=***");
        }

        return connectionString;
    }
}
