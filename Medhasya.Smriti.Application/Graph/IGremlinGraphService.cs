namespace Medhasya.Smriti.Application.Graph;

/// <summary>
/// Interface for Gremlin graph database operations.
/// Handles connection graphs and network traversals using Azure Cosmos DB Gremlin API.
/// </summary>
public interface IGremlinGraphService
{
    /// <summary>
    /// Adds a user vertex to the graph.
    /// </summary>
    Task<bool> AddUserVertexAsync(Guid userId, string userName, string userEmail);

 /// <summary>
    /// Creates a connection edge between two users.
    /// </summary>
    Task<string> CreateConnectionAsync(Guid fromUserId, Guid toUserId, string status);

    /// <summary>
    /// Updates the status of a connection edge.
    /// </summary>
    Task<bool> UpdateConnectionStatusAsync(Guid fromUserId, Guid toUserId, string newStatus);

    /// <summary>
    /// Removes a connection edge between two users.
    /// </summary>
    Task<bool> RemoveConnectionAsync(Guid fromUserId, Guid toUserId);

    /// <summary>
    /// Gets all direct connections (degree 1) for a user.
    /// </summary>
    Task<List<UserConnectionInfo>> GetDirectConnectionsAsync(Guid userId, string? status = null);

    /// <summary>
    /// Gets second-degree connections (degree 2) - friends of friends.
    /// </summary>
    Task<List<UserConnectionInfo>> GetSecondDegreeConnectionsAsync(Guid userId, bool excludeDirectConnections = true);

    /// <summary>
    /// Finds mutual connections between two users.
    /// </summary>
    Task<List<UserConnectionInfo>> GetMutualConnectionsAsync(Guid userId1, Guid userId2);

    /// <summary>
    /// Gets connection status between two users.
    /// </summary>
    Task<string?> GetConnectionStatusAsync(Guid fromUserId, Guid toUserId);

    /// <summary>
    /// Gets pending connection requests for a user.
    /// </summary>
    Task<List<PendingConnectionRequest>> GetPendingConnectionRequestsAsync(Guid userId);

    /// <summary>
    /// Gets the count of connections for a user.
    /// </summary>
    Task<int> GetConnectionCountAsync(Guid userId, string? status = null);

    /// <summary>
    /// Checks if two users are directly connected.
    /// </summary>
    Task<bool> AreDirectlyConnectedAsync(Guid userId1, Guid userId2);

    /// <summary>
    /// Finds the shortest path between two users (degrees of separation).
  /// </summary>
    Task<List<Guid>> FindShortestPathAsync(Guid fromUserId, Guid toUserId, int maxDepth = 3);

    /// <summary>
    /// Gets connection suggestions based on mutual connections.
    /// </summary>
    Task<List<ConnectionSuggestion>> GetConnectionSuggestionsAsync(Guid userId, int limit = 10);

    /// <summary>
    /// Removes a user vertex and all associated edges from the graph.
    /// </summary>
    Task<bool> RemoveUserVertexAsync(Guid userId);

    /// <summary>
    /// Initializes the graph database (creates database and graph if needed).
    /// </summary>
    Task InitializeGraphAsync();

    /// <summary>
    /// Executes a raw Gremlin query.
    /// </summary>
    Task<IReadOnlyList<dynamic>> ExecuteGremlinQueryAsync(string query);
}

/// <summary>
/// Information about a user connection.
/// </summary>
public class UserConnectionInfo
{
    /// <summary>
    /// The connected user's ID.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// The connected user's name.
  /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
 /// The connected user's email.
    /// </summary>
    public string Email { get; set; } = string.Empty;

  /// <summary>
    /// The status of the connection (Pending, Accepted, Declined).
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// When the connection was established.
    /// </summary>
    public DateTime ConnectedAt { get; set; }

    /// <summary>
    /// The degree of separation (1 = direct connection, 2 = friend of friend, etc).
    /// </summary>
    public int? DegreeOfSeparation { get; set; }
}

/// <summary>
/// A pending connection request.
/// </summary>
public class PendingConnectionRequest
{
    /// <summary>
    /// The user requesting the connection.
    /// </summary>
    public Guid RequesterId { get; set; }

 /// <summary>
    /// The requester's full name.
    /// </summary>
    public string RequesterName { get; set; } = string.Empty;

    /// <summary>
    /// The requester's email.
    /// </summary>
    public string RequesterEmail { get; set; } = string.Empty;

    /// <summary>
/// When the request was made.
    /// </summary>
    public DateTime RequestedAt { get; set; }
}

/// <summary>
/// A connection suggestion based on mutual connections.
/// </summary>
public class ConnectionSuggestion
{
    /// <summary>
    /// The suggested user's ID.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// The suggested user's name.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// The suggested user's email.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Number of mutual connections with the current user.
    /// </summary>
    public int MutualConnectionCount { get; set; }

    /// <summary>
    /// List of mutual connection names (sample).
    /// </summary>
    public List<string> MutualConnectionNames { get; set; } = new();

    /// <summary>
    /// Suggestion confidence score (0-100).
    /// Based on number of mutual connections.
    /// </summary>
    public int ConfidenceScore { get; set; }
}
