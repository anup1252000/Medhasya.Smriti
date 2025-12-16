using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Api.Services;

/// <summary>
/// Service interface for managing real-time notifications via SignalR
/// </summary>
public interface ISignalRNotificationService
{
    Task SendNotificationToUserAsync(string userId, NotificationMessage notification);
    Task BroadcastNotificationAsync(NotificationMessage notification);
    Task QueueOfflineNotificationAsync(string userId, NotificationMessage notification);
    Task<IEnumerable<NotificationMessage>> GetPendingNotificationsAsync(string userId);
    Task MarkAsReadAsync(Guid notificationId);
}

/// <summary>
/// Service interface for managing real-time feed updates via SignalR
/// </summary>
public interface ISignalRFeedService
{
  Task BroadcastNewPostAsync(FeedUpdate feedUpdate);
    Task BroadcastPostUpdateAsync(FeedUpdate feedUpdate);
    Task BroadcastPostDeleteAsync(Guid postId);
    Task BroadcastEngagementAsync(Guid postId, int likesCount, int commentsCount);
}

/// <summary>
/// Service interface for managing user presence via SignalR
/// </summary>
public interface ISignalRPresenceService
{
    Task BroadcastUserOnlineAsync(PresenceUpdate presenceUpdate);
    Task BroadcastUserOfflineAsync(PresenceUpdate presenceUpdate);
    Task UpdatePresenceAsync(PresenceUpdate presenceUpdate);
    Task<IEnumerable<PresenceUpdate>> GetOnlineUsersAsync();
}

/// <summary>
/// Service interface for managing real-time reactions/engagement via SignalR
/// </summary>
public interface ISignalRReactionService
{
    Task BroadcastReactionAsync(ReactionUpdate reactionUpdate);
    Task BroadcastEngagementAsync(Guid postId, int likesCount, int commentsCount);
    Task BroadcastLiveEngagementAsync(Guid postId, int newLikesCount);
}
