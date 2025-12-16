namespace Medhasya.Smriti.Infrastructure.Caching;

/// <summary>
/// OPTIMIZATION: Redis caching configuration.
/// Supports both Docker Redis and Azure Redis Cache with flexible connection settings.
/// </summary>
public class RedisConfiguration
{
    /// <summary>
    /// Redis connection string.
    /// Examples:
    /// - Docker: "localhost:6379"
    /// - Azure Redis: "medhasya.redis.cache.windows.net:6380,password=...,ssl=True"
    /// </summary>
 public string? ConnectionString { get; set; }

    /// <summary>
    /// Redis instance name/prefix for keys to avoid collisions in shared Redis instances.
    /// Default: "MedhasyaSmriti:"
    /// </summary>
    public string InstanceName { get; set; } = "MedhasyaSmriti:";

    /// <summary>
    /// Connection timeout in milliseconds.
    /// Default: 5000 (5 seconds)
    /// </summary>
  public int ConnectionTimeout { get; set; } = 5000;

    /// <summary>
    /// Sync timeout in milliseconds.
    /// Default: 5000 (5 seconds)
    /// </summary>
    public int SyncTimeout { get; set; } = 5000;

 /// <summary>
  /// Whether to use SSL for Azure Redis Cache connections.
    /// Default: true for production, false for Docker
    /// </summary>
    public bool UseSsl { get; set; }

    /// <summary>
    /// Whether to abort on connection failure.
    /// Default: true
  /// </summary>
    public bool AbortOnConnectFail { get; set; } = true;

    /// <summary>
    /// Enable automatic reconnection on connection loss.
    /// Default: true
    /// </summary>
    public bool AllowAdmin { get; set; }

    /// <summary>
    /// Client name for identifying connections in Redis monitor.
    /// Default: "MedhasyaSmriti"
    /// </summary>
    public string ClientName { get; set; } = "MedhasyaSmriti";

    /// <summary>
    /// Connection pool size.
    /// Default: 10
    /// </summary>
    public int DefaultDatabase { get; set; } = 0;

    /// <summary>
    /// Whether this is a Docker Redis instance (local development).
    /// </summary>
    public bool IsDocker => ConnectionString?.Contains("localhost") == true;

    /// <summary>
    /// Whether this is an Azure Redis Cache instance (production).
    /// </summary>
    public bool IsAzureRedis => ConnectionString?.Contains(".redis.cache.windows.net") == true;
}
