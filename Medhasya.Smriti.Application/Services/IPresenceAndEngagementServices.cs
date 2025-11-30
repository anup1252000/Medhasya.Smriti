using Medhasya.Smriti.Domain.SignalR.Messages;

namespace Medhasya.Smriti.Application.Services;

/// <summary>
/// Service interface for broadcasting presence/online status updates
/// </summary>
public interface IPresenceBroadcastService
{
    Task BroadcastUserOnlineAsync(string userId, PresenceUpdate presenceUpdate);
    Task BroadcastUserOfflineAsync(string userId, PresenceUpdate presenceUpdate);
    Task BroadcastUserActivityAsync(string userId, string activity);
    Task BroadcastLastSeenAsync(string userId, DateTime lastSeen);
}

/// <summary>
/// Service interface for broadcasting engagement/reaction updates
/// </summary>
public interface IEngagementBroadcastService
{
    Task BroadcastLikeCountUpdateAsync(Guid postId, int likeCount);
    Task BroadcastCommentCountUpdateAsync(Guid postId, int commentCount);
    Task BroadcastReactionAsync(Guid postId, string reactionType, int count);
    Task BroadcastEngagementMetricsAsync(Guid postId, int likes, int comments, int shares);
}
