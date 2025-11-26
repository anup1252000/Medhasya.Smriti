namespace Medhasya.Smriti.Infrastructure.Graph;

/// <summary>
/// Configuration settings for Azure Cosmos DB Gremlin graph database.
/// </summary>
public class CosmosDbGremlinConfiguration
{
    /// <summary>
  /// The connection string for Azure Cosmos DB.
    /// Format: AccountEndpoint=https://{account}.documents.azure.com:443/;AccountKey={key};
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// The name of the database in Cosmos DB.
    /// </summary>
    public string DatabaseId { get; set; } = "MedhasyaDb";

    /// <summary>
    /// The name of the graph collection.
    /// </summary>
    public string GraphId { get; set; } = "ConnectionsGraph";

    /// <summary>
    /// The partition key for the graph.
    /// </summary>
    public string PartitionKey { get; set; } = "/userId";

    /// <summary>
    /// The throughput (RUs) for the graph collection.
    /// </summary>
    public int Throughput { get; set; } = 400;

    /// <summary>
    /// Whether to auto-create database and graph if they don't exist.
    /// </summary>
    public bool AutoCreateGraph { get; set; } = true;

    /// <summary>
    /// Connection timeout in seconds.
    /// </summary>
    public int ConnectionTimeoutSeconds { get; set; } = 30;

    /// <summary>
  /// Retry policy configuration.
    /// </summary>
    public RetryPolicyConfiguration RetryPolicy { get; set; } = new();
}

/// <summary>
/// Retry policy configuration for Gremlin queries.
/// </summary>
public class RetryPolicyConfiguration
{
    /// <summary>
    /// Maximum number of retry attempts.
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// Initial retry delay in milliseconds.
    /// </summary>
    public int InitialDelayMs { get; set; } = 100;

    /// <summary>
    /// Maximum retry delay in milliseconds.
    /// </summary>
    public int MaxDelayMs { get; set; } = 5000;

    /// <summary>
  /// Backoff multiplier for exponential backoff.
    /// </summary>
 public double BackoffMultiplier { get; set; } = 2.0;
}
