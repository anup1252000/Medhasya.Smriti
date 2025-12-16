using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Api.Services;

/// <summary>
/// Service interface for rate limiting SignalR connections and messages
/// </summary>
public interface IRateLimitingService
{
    Task<bool> IsWithinLimitAsync(string userId, string action, int maxRequests, TimeSpan window);
    Task<int> GetRemainingAttemptsAsync(string userId, string action, int maxRequests, TimeSpan window);
    Task<TimeSpan> GetResetTimeAsync(string userId, string action);
    Task ResetLimitAsync(string userId, string action);
    Task RecordActionAsync(string userId, string action);
}

/// <summary>
/// Rate limiting service implementation using in-memory cache
/// </summary>
public class RateLimitingService : IRateLimitingService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<RateLimitingService> _logger;

    public RateLimitingService(IMemoryCache cache, ILogger<RateLimitingService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<bool> IsWithinLimitAsync(string userId, string action, int maxRequests, TimeSpan window)
    {
   var key = GetCacheKey(userId, action);
        var count = _cache.Get<int>(key);
        return count < maxRequests;
    }

    public async Task<int> GetRemainingAttemptsAsync(string userId, string action, int maxRequests, TimeSpan window)
    {
     var key = GetCacheKey(userId, action);
        var count = _cache.Get<int>(key);
 return Math.Max(0, maxRequests - count);
    }

    public async Task<TimeSpan> GetResetTimeAsync(string userId, string action)
    {
        var key = GetCacheKey(userId, action);
        if (_cache.TryGetValue(key + ":expiry", out DateTime expiry))
     {
            var remaining = expiry - DateTime.UtcNow;
     return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }
        return TimeSpan.Zero;
    }

    public async Task ResetLimitAsync(string userId, string action)
    {
        var key = GetCacheKey(userId, action);
        _cache.Remove(key);
        _cache.Remove(key + ":expiry");
    _logger.LogInformation("Rate limit reset for user {UserId}, action {Action}", userId, action);
    }

    public async Task RecordActionAsync(string userId, string action)
    {
     var key = GetCacheKey(userId, action);
      var count = _cache.Get<int>(key);
        count++;
      
        var cacheOptions = new MemoryCacheEntryOptions()
      .SetAbsoluteExpiration(TimeSpan.FromMinutes(1));
        
    _cache.Set(key, count, cacheOptions);
      _cache.Set(key + ":expiry", DateTime.UtcNow.AddMinutes(1));
        
        _logger.LogInformation("Action recorded for user {UserId}: {Action} (count: {Count})", userId, action, count);
  }

    private static string GetCacheKey(string userId, string action)
 {
        return $"ratelimit:{userId}:{action}";
}
}
