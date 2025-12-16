namespace Medhasya.Smriti.Infrastructure.SignalR;

/// <summary>
/// Interface for managing SignalR connections and user tracking
/// </summary>
public interface IConnectionManager
{
    /// <summary>
    /// Add a connection for a user
    /// </summary>
    Task AddConnectionAsync(string userId, string connectionId);

 /// <summary>
    /// Remove a connection for a user
    /// </summary>
    Task RemoveConnectionAsync(string userId, string connectionId);

    /// <summary>
    /// Get all connection IDs for a user
    /// </summary>
    Task<IEnumerable<string>> GetConnectionIdsAsync(string userId);

    /// <summary>
    /// Get user ID for a connection
    /// </summary>
    Task<string?> GetUserIdAsync(string connectionId);

    /// <summary>
    /// Check if a user is online
    /// </summary>
    Task<bool> IsUserOnlineAsync(string userId);

    /// <summary>
    /// Get count of active connections
    /// </summary>
  Task<int> GetActiveConnectionCountAsync();

    /// <summary>
    /// Get all online users
    /// </summary>
    Task<IEnumerable<string>> GetOnlineUsersAsync();

    /// <summary>
    /// Disconnect all connections for a user
    /// </summary>
    Task DisconnectUserAsync(string userId);
}
