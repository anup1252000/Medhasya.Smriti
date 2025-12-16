namespace Medhasya.Smriti.Infrastructure.SignalR;

/// <summary>
/// Interface for managing offline messages
/// </summary>
public interface IOfflineMessageStore
{
    /// <summary>
    /// Store a message for an offline user
    /// </summary>
    Task StoreMessageAsync(string userId, object message);

    /// <summary>
    /// Get all pending messages for a user
    /// </summary>
    Task<IEnumerable<T>> GetMessagesAsync<T>(string userId);

    /// <summary>
    /// Delete all messages for a user
    /// </summary>
    Task ClearMessagesAsync(string userId);

    /// <summary>
    /// Get message count for a user
    /// </summary>
    Task<int> GetMessageCountAsync(string userId);

  /// <summary>
    /// Clear expired messages
    /// </summary>
    Task ClearExpiredMessagesAsync();
}
