using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Concurrent;
using Medhasya.Smriti.Application.Caching;

namespace Medhasya.Smriti.Infrastructure.Caching;

/// <summary>
/// OPTIMIZATION: Implementation of query result caching service.
/// Manages cache lifecycle and expiration policies for different data types.
/// </summary>
public class QueryCacheService : IQueryCacheService
{
    private readonly IMemoryCache _cache;
    private readonly ConcurrentDictionary<string, byte> _cacheKeys;

    /// <summary>
    /// Cache duration policies for different data types.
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

    public QueryCacheService(IMemoryCache cache)
    {
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _cacheKeys = new ConcurrentDictionary<string, byte>();
    }

    /// <summary>
    /// Gets a value from cache or executes the query if not cached.
 /// OPTIMIZATION: Tracks cache keys for pattern-based invalidation.
    /// </summary>
    public async Task<T?> GetOrSetAsync<T>(string cacheKey, Func<Task<T?>> factory, TimeSpan? duration = null) where T : class
    {
        if (_cache.TryGetValue(cacheKey, out T? cached))
        {
            return cached;
        }

        var value = await factory();
 if (value != null)
        {
            var cacheDuration = duration ?? GetCacheDurationForKey(cacheKey);
       _cache.Set(cacheKey, value, cacheDuration);
    _cacheKeys.TryAdd(cacheKey, 0); // Track for pattern invalidation
        }

        return value;
    }

    /// <summary>
  /// Invalidates a cache entry.
  /// </summary>
    public void Invalidate(string cacheKey)
    {
        _cache.Remove(cacheKey);
        _cacheKeys.TryRemove(cacheKey, out _);
    }

    /// <summary>
    /// Invalidates all cache entries matching a pattern.
    /// OPTIMIZATION: Enables targeted cache invalidation.
    /// </summary>
    public void InvalidateByPattern(string pattern)
    {
        var keysToRemove = _cacheKeys.Keys
    .Where(k => k.Contains(pattern, StringComparison.OrdinalIgnoreCase))
     .ToList();

        foreach (var key in keysToRemove)
        {
      Invalidate(key);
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
}
