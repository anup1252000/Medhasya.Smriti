using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Application.Services;

/// <summary>
/// Service interface for sending real-time notifications via SignalR
/// </summary>
public interface INotificationBroadcastService
{
    Task SendNotificationToUserAsync(string userId, NotificationMessage notification);
    Task BroadcastNotificationAsync(NotificationMessage notification);
}

/// <summary>
/// Service interface for broadcasting feed updates via SignalR
/// </summary>
public interface IFeedBroadcastService
{
    Task BroadcastNewPostAsync(FeedUpdate feedUpdate);
 Task BroadcastPostUpdateAsync(FeedUpdate feedUpdate);
    Task BroadcastPostDeleteAsync(Guid postId);
    Task BroadcastEngagementAsync(Guid postId, int likesCount, int commentsCount);
}
