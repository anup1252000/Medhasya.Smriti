using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Infrastructure.SignalR;

/// <summary>
/// Thread-safe connection manager for tracking SignalR user connections
/// </summary>
public class ConnectionManager : IConnectionManager
{
    private readonly ConcurrentDictionary<string, HashSet<string>> _userConnections;
    private readonly ConcurrentDictionary<string, string> _connectionUsers;
    private readonly ILogger<ConnectionManager> _logger;

    public ConnectionManager(ILogger<ConnectionManager> logger)
    {
        _userConnections = new();
        _connectionUsers = new();
        _logger = logger;
    }

    public async Task AddConnectionAsync(string userId, string connectionId)
    {
   try
  {
            _userConnections.AddOrUpdate(userId,
          new HashSet<string> { connectionId },
          (key, set) =>
      {
    set.Add(connectionId);
 return set;
                });

            _connectionUsers.TryAdd(connectionId, userId);

       _logger.LogInformation(
     "Connection added: UserId={UserId}, ConnectionId={ConnectionId}",
     userId,
   connectionId);

          await Task.CompletedTask;
  }
        catch (Exception ex)
   {
            _logger.LogError(ex, "Error adding connection for user {UserId}", userId);
        throw;
        }
  }

    public async Task RemoveConnectionAsync(string userId, string connectionId)
    {
        try
        {
         if (_userConnections.TryGetValue(userId, out var connections))
       {
     connections.Remove(connectionId);
   if (connections.Count == 0)
              {
          _userConnections.TryRemove(userId, out _);
        }
        }

            _connectionUsers.TryRemove(connectionId, out _);

      _logger.LogInformation(
     "Connection removed: UserId={UserId}, ConnectionId={ConnectionId}",
           userId,
       connectionId);

            await Task.CompletedTask;
        }
   catch (Exception ex)
        {
    _logger.LogError(ex, "Error removing connection for user {UserId}", userId);
       throw;
        }
    }

    public async Task<IEnumerable<string>> GetConnectionIdsAsync(string userId)
    {
        try
        {
    _userConnections.TryGetValue(userId, out var connections);
await Task.CompletedTask;
     return connections?.ToList() ?? new List<string>();
     }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting connections for user {UserId}", userId);
        return Enumerable.Empty<string>();
    }
    }

  public async Task<string?> GetUserIdAsync(string connectionId)
    {
        try
        {
      _connectionUsers.TryGetValue(connectionId, out var userId);
          await Task.CompletedTask;
            return userId;
        }
      catch (Exception ex)
        {
      _logger.LogError(ex, "Error getting user for connection {ConnectionId}", connectionId);
     return null;
        }
    }

    public async Task<bool> IsUserOnlineAsync(string userId)
    {
       try
      {
            var connected = await GetConnectionIdsAsync(userId);
     return connected.Any();
   }
        catch (Exception ex)
       {
     _logger.LogError(ex, "Error checking if user is online {UserId}", userId);
            return false;
        }
    }

    public async Task<int> GetActiveConnectionCountAsync()
 {
       try
{
   await Task.CompletedTask;
       return _connectionUsers.Count;
        }
       catch (Exception ex)
        {
          _logger.LogError(ex, "Error getting active connection count");
      return 0;
        }
    }

  public async Task<IEnumerable<string>> GetOnlineUsersAsync()
   {
        try
        {
            await Task.CompletedTask;
        return _userConnections.Keys.ToList();
   }
        catch (Exception ex)
   {
          _logger.LogError(ex, "Error getting online users");
          return Enumerable.Empty<string>();
        }
   }

 public async Task DisconnectUserAsync(string userId)
    {
        try
        {
      if (_userConnections.TryGetValue(userId, out var connections))
   {
     foreach (var connectionId in connections.ToList())
  {
           await RemoveConnectionAsync(userId, connectionId);
              }
            }

      _logger.LogInformation("User {UserId} disconnected all connections", userId);
        }
        catch (Exception ex)
 {
       _logger.LogError(ex, "Error disconnecting user {UserId}", userId);
          throw;
        }
    }
}
