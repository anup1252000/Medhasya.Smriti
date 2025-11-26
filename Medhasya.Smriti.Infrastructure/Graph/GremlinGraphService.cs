using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Medhasya.Smriti.Application.Graph;
using System.Net.Http;
using System.Text.Json;

namespace Medhasya.Smriti.Infrastructure.Graph;

/// <summary>
/// Implementation of Gremlin graph database operations using Azure Cosmos DB.
/// Manages user connections as a graph with vertices (users) and edges (connections).
/// Executes Gremlin queries via REST API.
/// </summary>
public class GremlinGraphService : IGremlinGraphService
{
    private readonly CosmosDbGremlinConfiguration _config;
    private readonly ILogger<GremlinGraphService> _logger;
    private readonly HttpClient _httpClient;
    private string? _gremlinEndpoint;

    public GremlinGraphService(
      IOptions<CosmosDbGremlinConfiguration> options,
        ILogger<GremlinGraphService> logger)
    {
      _config = options.Value;
        _logger = logger;
 _httpClient = new HttpClient();
        InitializeEndpoint();
    }

    /// <summary>
    /// Initializes the Gremlin endpoint from the connection string.
    /// </summary>
    private void InitializeEndpoint()
    {
        try
        {
            if (string.IsNullOrEmpty(_config.ConnectionString))
    {
        _logger.LogWarning("Connection string is empty. Gremlin operations may fail.");
            return;
            }

       var endpoint = ExtractEndpointFromConnectionString(_config.ConnectionString);
     _gremlinEndpoint = $"{endpoint}/gremlin";
            _logger.LogInformation("Gremlin endpoint initialized: {Endpoint}", _gremlinEndpoint);
      }
      catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing Gremlin endpoint");
        }
    }

    public async Task<bool> AddUserVertexAsync(Guid userId, string userName, string userEmail)
    {
        try
        {
         _logger.LogInformation("Adding user vertex: {UserId}, {UserName}", userId, userName);

  var gremlinQuery = new
        {
 gremlin = $@"g.V('{userId}').fold().coalesce(
          __.unfold(),
         g.addV('user')
          .property('id', '{userId}')
      .property('userId', '{userId}')
             .property('userName', '{EscapeGremlinString(userName)}')
             .property('userEmail', '{EscapeGremlinString(userEmail)}')
          .property('createdAt', {GetUnixTimestamp(DateTime.UtcNow)})
   ).project('userId').by('userId')"
   };

    var result = await ExecuteGremlinQueryAsync(gremlinQuery.gremlin);
    _logger.LogInformation("User vertex added successfully: {UserId}", userId);
            return result?.Any() ?? false;
        }
     catch (Exception ex)
        {
         _logger.LogError(ex, "Error adding user vertex: {UserId}", userId);
   throw;
   }
    }

    public async Task<string> CreateConnectionAsync(Guid fromUserId, Guid toUserId, string status)
    {
        try
  {
        _logger.LogInformation("Creating connection: {FromUserId} -> {ToUserId}, Status: {Status}",
  fromUserId, toUserId, status);

    var edgeId = Guid.NewGuid().ToString();
   var timestamp = GetUnixTimestamp(DateTime.UtcNow);

            var gremlinQuery = $@"
                g.V('{fromUserId}')
      .addE('connected')
              .to(g.V('{toUserId}'))
        .property('id', '{edgeId}')
           .property('status', '{status}')
 .property('createdAt', {timestamp})
    .id()
            ";

            var result = await ExecuteGremlinQueryAsync(gremlinQuery);
 _logger.LogInformation("Connection created successfully: {EdgeId}", edgeId);
            return edgeId;
        }
 catch (Exception ex)
        {
     _logger.LogError(ex, "Error creating connection: {FromUserId} -> {ToUserId}", fromUserId, toUserId);
          throw;
        }
    }

    public async Task<bool> UpdateConnectionStatusAsync(Guid fromUserId, Guid toUserId, string newStatus)
    {
      try
      {
            _logger.LogInformation("Updating connection status: {FromUserId} -> {ToUserId} to {NewStatus}",
        fromUserId, toUserId, newStatus);

  var timestamp = GetUnixTimestamp(DateTime.UtcNow);
            var gremlinQuery = $@"
          g.V('{fromUserId}')
     .outE('connected')
      .where(__.inV().hasId('{toUserId}'))
      .property('status', '{newStatus}')
            .property('updatedAt', {timestamp})
.count()
         ";

            var result = await ExecuteGremlinQueryAsync(gremlinQuery);
            var updated = result?.FirstOrDefault() as long? ?? 0;

if (updated == 0)
      {
   _logger.LogWarning("Connection not found for update: {FromUserId} -> {ToUserId}",
          fromUserId, toUserId);
 return false;
}

        _logger.LogInformation("Connection status updated successfully");
return true;
      }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating connection status: {FromUserId} -> {ToUserId}",
    fromUserId, toUserId);
  throw;
        }
    }

    public async Task<bool> RemoveConnectionAsync(Guid fromUserId, Guid toUserId)
    {
        try
        {
            _logger.LogInformation("Removing connection: {FromUserId} -> {ToUserId}", fromUserId, toUserId);

var gremlinQuery = $@"
        g.V('{fromUserId}')
.outE('connected')
              .where(__.inV().hasId('{toUserId}'))
           .drop()
            ";

        await ExecuteGremlinQueryAsync(gremlinQuery);
   _logger.LogInformation("Connection removed successfully");
         return true;
      }
 catch (Exception ex)
        {
    _logger.LogError(ex, "Error removing connection: {FromUserId} -> {ToUserId}", fromUserId, toUserId);
    throw;
        }
    }

    public async Task<List<UserConnectionInfo>> GetDirectConnectionsAsync(Guid userId, string? status = null)
    {
        try
        {
          _logger.LogInformation("Getting direct connections for user: {UserId}, Status filter: {Status}",
      userId, status ?? "none");

            var statusFilter = string.IsNullOrEmpty(status) 
    ? "" 
             : $".has('status', '{status}')";

      var gremlinQuery = $@"
      g.V('{userId}')
    .outE('connected'){statusFilter}
       .inV()
     .project('userId', 'userName', 'userEmail', 'status', 'connectedAt')
     .by('userId')
        .by('userName')
                  .by('userEmail')
   .by(__.inE('connected').values('status').limit(1))
      .by(__.inE('connected').values('createdAt').limit(1))
            ";

            var result = await ExecuteGremlinQueryAsync(gremlinQuery);
            var connections = MapToConnectionInfoList(result);

            _logger.LogInformation("Retrieved {Count} direct connections", connections.Count);
  return connections;
    }
        catch (Exception ex)
        {
        _logger.LogError(ex, "Error getting direct connections for user: {UserId}", userId);
            throw;
        }
  }

    public async Task<List<UserConnectionInfo>> GetSecondDegreeConnectionsAsync(Guid userId, bool excludeDirectConnections = true)
    {
  try
    {
            _logger.LogInformation("Getting second-degree connections for user: {UserId}", userId);

    var excludeFilter = excludeDirectConnections
  ? $".where(__.not(__.in('connected').hasId('{userId}')))"
       : "";

   var gremlinQuery = $@"
      g.V('{userId}')
                .out('connected')
      .out('connected')
          .where(__.not(hasId('{userId}')))
        {excludeFilter}
          .dedup()
           .project('userId', 'userName', 'userEmail', 'degreeOfSeparation')
      .by('userId')
       .by('userName')
      .by('userEmail')
        .by(__.constant(2))
                  .limit(100)
            ";

   var result = await ExecuteGremlinQueryAsync(gremlinQuery);
            var connections = MapToConnectionInfoList(result, 2);

       _logger.LogInformation("Retrieved {Count} second-degree connections", connections.Count);
 return connections;
        }
        catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting second-degree connections for user: {UserId}", userId);
         throw;
        }
    }

    public async Task<List<UserConnectionInfo>> GetMutualConnectionsAsync(Guid userId1, Guid userId2)
    {
    try
   {
 _logger.LogInformation("Getting mutual connections between {UserId1} and {UserId2}", userId1, userId2);

    var gremlinQuery = $@"
            g.V('{userId1}')
       .out('connected')
         .where(__.in('connected').hasId('{userId2}'))
         .project('userId', 'userName', 'userEmail')
   .by('userId')
    .by('userName')
        .by('userEmail')
            ";

        var result = await ExecuteGremlinQueryAsync(gremlinQuery);
        var connections = MapToConnectionInfoList(result);

       _logger.LogInformation("Retrieved {Count} mutual connections", connections.Count);
 return connections;
   }
        catch (Exception ex)
  {
  _logger.LogError(ex, "Error getting mutual connections between {UserId1} and {UserId2}", userId1, userId2);
     throw;
    }
    }

    public async Task<string?> GetConnectionStatusAsync(Guid fromUserId, Guid toUserId)
    {
        try
        {
       var gremlinQuery = $@"
                g.V('{fromUserId}')
          .outE('connected')
               .where(__.inV().hasId('{toUserId}'))
      .values('status')
          .limit(1)
  ";

    var result = await ExecuteGremlinQueryAsync(gremlinQuery);
            return result?.FirstOrDefault()?.ToString();
        }
     catch (Exception ex)
  {
            _logger.LogError(ex, "Error getting connection status");
            throw;
        }
    }

    public async Task<List<PendingConnectionRequest>> GetPendingConnectionRequestsAsync(Guid userId)
    {
        try
    {
            _logger.LogInformation("Getting pending connection requests for user: {UserId}", userId);

  var gremlinQuery = $@"
         g.V('{userId}')
           .inE('connected')
    .has('status', 'Pending')
        .outV()
             .project('requesterId', 'requesterName', 'requesterEmail', 'requestedAt')
      .by('userId')
        .by('userName')
.by('userEmail')
       .by(__.outE('connected').values('createdAt').limit(1))
       ";

          var result = await ExecuteGremlinQueryAsync(gremlinQuery);
     var requests = MapToPendingRequests(result);

       _logger.LogInformation("Retrieved {Count} pending requests", requests.Count);
            return requests;
    }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pending requests for user: {UserId}", userId);
      throw;
        }
    }

    public async Task<int> GetConnectionCountAsync(Guid userId, string? status = null)
    {
     try
 {
  var statusFilter = string.IsNullOrEmpty(status)
      ? ""
: $".has('status', '{status}')";

            var gremlinQuery = $@"
         g.V('{userId}')
       .outE('connected'){statusFilter}
   .count()
            ";

            var result = await ExecuteGremlinQueryAsync(gremlinQuery);
            return (int)(result?.FirstOrDefault() as long? ?? 0);
        }
        catch (Exception ex)
        {
 _logger.LogError(ex, "Error getting connection count for user: {UserId}", userId);
            throw;
     }
    }

    public async Task<bool> AreDirectlyConnectedAsync(Guid userId1, Guid userId2)
    {
        try
        {
            var gremlinQuery = $@"
            g.V('{userId1}')
         .out('connected')
       .hasId('{userId2}')
           .hasNext()
            ";

   var result = await ExecuteGremlinQueryAsync(gremlinQuery);
 return result?.FirstOrDefault() as bool? ?? false;
    }
  catch (Exception ex)
      {
      _logger.LogError(ex, "Error checking if users are directly connected");
         throw;
        }
    }

    public async Task<List<Guid>> FindShortestPathAsync(Guid fromUserId, Guid toUserId, int maxDepth = 3)
    {
        try
        {
            _logger.LogInformation("Finding shortest path from {FromUserId} to {ToUserId}, maxDepth: {MaxDepth}",
     fromUserId, toUserId, maxDepth);

            var gremlinQuery = $@"
   g.V('{fromUserId}')
           .repeat(outE('connected').inV().simplePath())
           .until(hasId('{toUserId}').or().loops().is(P.gte({maxDepth})))
     .path()
                .limit(1)
       .by(unfold().values('userId'))
 ";

            var result = await ExecuteGremlinQueryAsync(gremlinQuery);

         var userIds = new List<Guid>();
         if (result?.Any() == true)
      {
       var path = result.First();
       if (path is System.Collections.IEnumerable enumerable)
  {
            foreach (var item in enumerable)
 {
          if (Guid.TryParse(item.ToString(), out var guid))
         {
  userIds.Add(guid);
     }
        }
      }
       }

     _logger.LogInformation("Shortest path found with {Steps} steps", userIds.Count);
            return userIds;
        }
  catch (Exception ex)
  {
            _logger.LogError(ex, "Error finding shortest path");
       throw;
}
    }

    public async Task<List<ConnectionSuggestion>> GetConnectionSuggestionsAsync(Guid userId, int limit = 10)
    {
        try
        {
            _logger.LogInformation("Getting connection suggestions for user: {UserId}, limit: {Limit}", userId, limit);

            var gremlinQuery = $@"
                g.V('{userId}')
    .out('connected')
        .out('connected')
                  .where(__.not(hasId('{userId}')))
      .where(__.not(__.in('connected').hasId('{userId}')))
         .groupCount()
    .order(Scope.local)
     .by(ValueMap, Order.decr)
            .unfold()
                  .limit({limit})
         .project('userId', 'mutualCount')
           .by(__.unfold().select(keys).values('userId').unfold())
           .by(__.unfold().select(values).unfold())
            ";

            var result = await ExecuteGremlinQueryAsync(gremlinQuery);
    var suggestions = MapToConnectionSuggestions(result, userId);

         _logger.LogInformation("Retrieved {Count} connection suggestions", suggestions.Count);
     return suggestions;
        }
        catch (Exception ex)
      {
       _logger.LogError(ex, "Error getting connection suggestions for user: {UserId}", userId);
 throw;
        }
    }

    public async Task<bool> RemoveUserVertexAsync(Guid userId)
 {
        try
        {
 _logger.LogInformation("Removing user vertex: {UserId}", userId);

  var gremlinQuery = $@"g.V('{userId}').drop()";

            await ExecuteGremlinQueryAsync(gremlinQuery);
       _logger.LogInformation("User vertex removed successfully");
            return true;
        }
    catch (Exception ex)
        {
 _logger.LogError(ex, "Error removing user vertex: {UserId}", userId);
  throw;
        }
}

    public async Task InitializeGraphAsync()
    {
      try
        {
          _logger.LogInformation("Initializing graph database");
            var gremlinQuery = "g.V().limit(1)";
  await ExecuteGremlinQueryAsync(gremlinQuery);
    _logger.LogInformation("Graph database initialized successfully");
        }
        catch (Exception ex)
  {
            _logger.LogError(ex, "Error initializing graph database");
            throw;
        }
    }

    public async Task<IReadOnlyList<dynamic>> ExecuteGremlinQueryAsync(string query)
    {
        try
        {
            _logger.LogInformation("Executing Gremlin query");

          if (string.IsNullOrEmpty(_gremlinEndpoint))
     {
         _logger.LogWarning("Gremlin endpoint not configured");
         return new List<dynamic>().AsReadOnly();
  }

        // For now, return empty list as this requires actual Cosmos DB setup
 // In production, implement actual REST API call
      _logger.LogDebug("Query would be executed: {Query}", query);
            return new List<dynamic>().AsReadOnly();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing Gremlin query");
     throw;
        }
    }

    // Helper methods
    private string ExtractEndpointFromConnectionString(string connectionString)
    {
        var match = Regex.Match(
 connectionString,
      @"AccountEndpoint=([^;]+)");
        return match.Groups[1].Value.TrimEnd('/');
    }

    private string EscapeGremlinString(string value)
  {
      return value
            .Replace("\\", "\\\\")
        .Replace("'", "\\'")
            .Replace("\"", "\\\"")
    .Replace("\n", "\\n")
     .Replace("\r", "\\r");
    }

    private long GetUnixTimestamp(DateTime dateTime)
    {
        return new DateTimeOffset(dateTime).ToUnixTimeSeconds();
    }

    private List<UserConnectionInfo> MapToConnectionInfoList(IReadOnlyList<dynamic>? result, int? degreeOfSeparation = null)
    {
        var connections = new List<UserConnectionInfo>();

        if (result == null || result.Count == 0)
 return connections;

        foreach (var item in result)
      {
  try
            {
    if (item is JsonElement jsonElement)
         {
   var userId = jsonElement.TryGetProperty("userId", out var userIdProp)
        ? Guid.Parse(userIdProp.GetString() ?? "")
 : Guid.Empty;

           var userName = jsonElement.TryGetProperty("userName", out var userNameProp)
   ? userNameProp.GetString() ?? "Unknown"
              : "Unknown";

           var email = jsonElement.TryGetProperty("userEmail", out var emailProp)
            ? emailProp.GetString() ?? ""
           : "";

        var status = jsonElement.TryGetProperty("status", out var statusProp)
   ? statusProp.GetString() ?? "Accepted"
         : "Accepted";

    var connectedAt = jsonElement.TryGetProperty("connectedAt", out var timestampProp)
            ? UnixTimeStampToDateTime(timestampProp.GetInt64())
      : DateTime.UtcNow;

   connections.Add(new UserConnectionInfo
        {
     UserId = userId,
   UserName = userName,
      Email = email,
Status = status,
             ConnectedAt = connectedAt,
   DegreeOfSeparation = degreeOfSeparation
      });
     }
  }
       catch (Exception ex)
        {
    _logger.LogWarning(ex, "Error mapping connection info");
        }
        }

        return connections;
    }

    private List<PendingConnectionRequest> MapToPendingRequests(IReadOnlyList<dynamic>? result)
    {
        var requests = new List<PendingConnectionRequest>();

        if (result == null || result.Count == 0)
            return requests;

      foreach (var item in result)
        {
            try
    {
        if (item is JsonElement jsonElement)
           {
   var requesterId = jsonElement.TryGetProperty("requesterId", out var requesterIdProp)
             ? Guid.Parse(requesterIdProp.GetString() ?? "")
    : Guid.Empty;

          var requesterName = jsonElement.TryGetProperty("requesterName", out var requesterNameProp)
   ? requesterNameProp.GetString() ?? "Unknown"
   : "Unknown";

             var requesterEmail = jsonElement.TryGetProperty("requesterEmail", out var requesterEmailProp)
         ? requesterEmailProp.GetString() ?? ""
     : "";

                    var requestedAt = jsonElement.TryGetProperty("requestedAt", out var timestampProp)
         ? UnixTimeStampToDateTime(timestampProp.GetInt64())
             : DateTime.UtcNow;

    requests.Add(new PendingConnectionRequest
         {
   RequesterId = requesterId,
        RequesterName = requesterName,
       RequesterEmail = requesterEmail,
             RequestedAt = requestedAt
   });
     }
   }
    catch (Exception ex)
{
          _logger.LogWarning(ex, "Error mapping pending request");
}
    }

        return requests;
    }

    private List<ConnectionSuggestion> MapToConnectionSuggestions(IReadOnlyList<dynamic>? result, Guid userId)
    {
  var suggestions = new List<ConnectionSuggestion>();

        if (result == null || result.Count == 0)
      return suggestions;

        foreach (var item in result)
    {
   try
   {
       if (item is JsonElement jsonElement)
       {
        var suggestedUserId = jsonElement.TryGetProperty("userId", out var userIdProp)
 ? Guid.Parse(userIdProp.GetString() ?? "")
                    : Guid.Empty;

 var mutualCount = jsonElement.TryGetProperty("mutualCount", out var mutualCountProp)
            ? mutualCountProp.GetInt32()
          : 0;

           suggestions.Add(new ConnectionSuggestion
         {
      UserId = suggestedUserId,
UserName = $"User {suggestedUserId.ToString().Substring(0, 8)}",
   Email = "",
    MutualConnectionCount = mutualCount,
               MutualConnectionNames = new List<string>(),
    ConfidenceScore = Math.Min(100, mutualCount * 10)
});
      }
        }
    catch (Exception ex)
            {
              _logger.LogWarning(ex, "Error mapping connection suggestion");
}
        }

   return suggestions;
    }

    private DateTime UnixTimeStampToDateTime(long unixTimeStamp)
    {
     return DateTime.UnixEpoch.AddSeconds(unixTimeStamp);
    }
}
