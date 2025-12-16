using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Infrastructure.SignalR;

/// <summary>
/// In-memory implementation of offline message storage with automatic expiry
/// </summary>
public class OfflineMessageStore : IOfflineMessageStore
{
    private readonly ConcurrentDictionary<string, Queue<(object Message, DateTime Expiry)>> _messages;
    private readonly TimeSpan _messageExpiry;
    private readonly ILogger<OfflineMessageStore> _logger;
    private readonly Timer _cleanupTimer;

    public OfflineMessageStore(ILogger<OfflineMessageStore> logger)
    {
   _messages = new();
        _messageExpiry = TimeSpan.FromHours(24);
  _logger = logger;

      // Start cleanup timer to run every 10 minutes
        _cleanupTimer = new Timer(
     _ => ClearExpiredMessagesAsync().GetAwaiter().GetResult(),
   null,
        TimeSpan.FromMinutes(10),
            TimeSpan.FromMinutes(10));
    }

  public async Task StoreMessageAsync(string userId, object message)
    {
        try
        {
        var expiry = DateTime.UtcNow.Add(_messageExpiry);
      var newQueue = new Queue<(object, DateTime)>();
            newQueue.Enqueue((message, expiry));

      _messages.AddOrUpdate(userId,
     newQueue,
  (key, queue) =>
                {
          queue.Enqueue((message, expiry));
    return queue;
           });

            _logger.LogInformation(
    "Message stored for offline user {UserId}. Queue size: {QueueSize}",
      userId,
   _messages[userId].Count);

     await Task.CompletedTask;
      }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error storing message for user {UserId}", userId);
     throw;
        }
    }

 public async Task<IEnumerable<T>> GetMessagesAsync<T>(string userId)
    {
        try
        {
 if (_messages.TryGetValue(userId, out var queue))
      {
 var validMessages = new List<T>();
      var now = DateTime.UtcNow;

        while (queue.Count > 0)
 {
   var (message, expiry) = queue.Peek();

 // Check if message has expired
     if (now > expiry)
       {
     queue.Dequeue();
  _logger.LogDebug("Expired message removed for user {UserId}", userId);
   continue;
           }

           // Try to cast to desired type
        if (message is T typedMessage)
          {
       validMessages.Add(typedMessage);
  queue.Dequeue();
          }
          else
       {
       queue.Dequeue();
  }
   }

           // Remove user key if queue is empty
     if (queue.Count == 0)
       {
                _messages.TryRemove(userId, out _);
            }

   _logger.LogInformation(
"Retrieved {MessageCount} pending messages for user {UserId}",
   validMessages.Count,
            userId);

  await Task.CompletedTask;
  return validMessages;
     }

        await Task.CompletedTask;
        return Enumerable.Empty<T>();
  }
catch (Exception ex)
    {
    _logger.LogError(ex, "Error retrieving messages for user {UserId}", userId);
          return Enumerable.Empty<T>();
     }
    }

    public async Task ClearMessagesAsync(string userId)
    {
       try
     {
     _messages.TryRemove(userId, out _);

            _logger.LogInformation("All messages cleared for user {UserId}", userId);

        await Task.CompletedTask;
        }
     catch (Exception ex)
        {
 _logger.LogError(ex, "Error clearing messages for user {UserId}", userId);
   throw;
        }
    }

    public async Task<int> GetMessageCountAsync(string userId)
   {
 try
      {
 _messages.TryGetValue(userId, out var queue);
   await Task.CompletedTask;
  return queue?.Count ?? 0;
      }
     catch (Exception ex)
        {
  _logger.LogError(ex, "Error getting message count for user {UserId}", userId);
          return 0;
      }
    }

  public async Task ClearExpiredMessagesAsync()
    {
    try
        {
   var now = DateTime.UtcNow;
         var expiredCount = 0;

       foreach (var kvp in _messages.ToList())
         {
     var queue = kvp.Value;

         while (queue.Count > 0 && now > queue.Peek().Expiry)
        {
       queue.Dequeue();
    expiredCount++;
             }

          if (queue.Count == 0)
   {
        _messages.TryRemove(kvp.Key, out _);
    }
        }

         if (expiredCount > 0)
         {
     _logger.LogInformation("Cleanup: Removed {ExpiredCount} expired messages", expiredCount);
         }

             await Task.CompletedTask;
         }
        catch (Exception ex)
      {
_logger.LogError(ex, "Error during message cleanup");
        }
    }

 ~OfflineMessageStore()
    {
        _cleanupTimer?.Dispose();
    }
}
