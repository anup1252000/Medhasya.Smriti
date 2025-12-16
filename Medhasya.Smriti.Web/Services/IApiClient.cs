using Medhasya.Smriti.Web.Models.Dtos;

namespace Medhasya.Smriti.Web.Services;

/// <summary>
/// Interface for API communication with the backend services
/// Defines all available API endpoints
/// </summary>
public interface IApiClient
{
    #region Posts

    /// <summary>
    /// Get user's feed with paginated results
    /// </summary>
    Task<IEnumerable<PostDto>> GetFeedAsync(int pageNumber = 1, int pageSize = 20, Guid? userId = null);

    /// <summary>
    /// Get a specific post by ID
    /// </summary>
    Task<PostDto> GetPostAsync(Guid postId);

    /// <summary>
    /// Create a new post
    /// </summary>
    Task<PostDto> CreatePostAsync(string content, Guid userId);

    /// <summary>
    /// Create a new post with image
    /// </summary>
    Task<PostDto> CreatePostWithImageAsync(string content, Guid userId, Stream imageStream, string fileName);

    /// <summary>
    /// Create a new post with media URL (image already uploaded to blob storage)
    /// </summary>
    Task<PostDto> CreatePostWithMediaUrlAsync(string content, Guid userId, string mediaUrl);

    /// <summary>
    /// Update an existing post
    /// </summary>
    Task<PostDto> UpdatePostAsync(Guid postId, string content);

    /// <summary>
    /// Delete a post
    /// </summary>
    Task DeletePostAsync(Guid postId);

    #endregion

    #region Likes

    /// <summary>
    /// Like a post
    /// </summary>
    Task<Guid> LikePostAsync(Guid postId, Guid userId);

    /// <summary>
    /// Unlike a post
    /// </summary>
    Task UnlikePostAsync(Guid postId, Guid userId);

    /// <summary>
    /// Get like count for a post
    /// </summary>
    Task<int> GetPostLikeCountAsync(Guid postId);

    /// <summary>
    /// Check if current user has liked a post
    /// </summary>
    Task<bool> IsPostLikedByUserAsync(Guid postId, Guid userId);

    /// <summary>
    /// Get users who liked a post
    /// </summary>
    Task<IEnumerable<UserDto>> GetPostLikesAsync(Guid postId);

    #endregion

    #region Comments

    /// <summary>
    /// Get comments for a post
    /// </summary>
    Task<IEnumerable<CommentDto>> GetPostCommentsAsync(Guid postId);

    /// <summary>
    /// Get a specific comment
    /// </summary>
    Task<CommentDto> GetCommentAsync(Guid commentId);

    /// <summary>
    /// Create a new comment
    /// </summary>
    Task<CommentDto> CreateCommentAsync(Guid postId, string content, Guid userId);

    /// <summary>
    /// Update a comment
    /// </summary>
    Task<CommentDto> UpdateCommentAsync(Guid commentId, string content);

    /// <summary>
    /// Delete a comment
    /// </summary>
    Task DeleteCommentAsync(Guid commentId);

    #endregion

    #region Users

    /// <summary>
    /// Get user profile by ID
    /// </summary>
    Task<UserDto> GetUserAsync(Guid userId);

    /// <summary>
    /// Get current user's profile
    /// </summary>
    Task<UserDto> GetCurrentUserAsync();

    /// <summary>
    /// Update user profile
    /// </summary>
    Task<UserDto> UpdateUserAsync(UserDto userDto);

    /// <summary>
    /// Search users by name or email
    /// </summary>
    Task<IEnumerable<UserDto>> SearchUsersAsync(string query, int pageNumber = 1, int pageSize = 20);

    #endregion

    #region Connections

    /// <summary>
    /// Get user's connections
    /// </summary>
    Task<IEnumerable<ConnectionDto>> GetUserConnectionsAsync(Guid userId);

    /// <summary>
    /// Get pending connection requests for a user
    /// </summary>
    Task<IEnumerable<ConnectionDto>> GetPendingConnectionsAsync(Guid userId);

    /// <summary>
    /// Get pending connection requests (deprecated - use GetPendingConnectionsAsync)
    /// </summary>
    Task<IEnumerable<ConnectionDto>> GetPendingRequestsAsync();

    /// <summary>
    /// Send a connection request
    /// </summary>
    Task SendConnectionRequestAsync(Guid targetUserId, Guid? requesterId = null);

    /// <summary>
    /// Accept a connection request
    /// </summary>
    Task AcceptConnectionRequestAsync(Guid connectionId);

    /// <summary>
    /// Decline a connection request
    /// </summary>
    Task DeclineConnectionRequestAsync(Guid connectionId);

    /// <summary>
    /// Remove a connection
    /// </summary>
    Task RemoveConnectionAsync(Guid connectionId);

    /// <summary>
    /// Check connection status with another user
    /// </summary>
    Task<string> CheckConnectionStatusAsync(Guid targetUserId);

    /// <summary>
    /// Get connection suggestions/recommendations for a user
    /// </summary>
    Task<IEnumerable<UserDto>> GetConnectionSuggestionsAsync(Guid userId);

    /// <summary>
    /// Get recommended connections (deprecated - use GetConnectionSuggestionsAsync)
    /// </summary>
    Task<IEnumerable<UserDto>> GetRecommendedConnectionsAsync();

    #endregion

    #region Follows

    /// <summary>
    /// Follow a user
    /// </summary>
    Task FollowUserAsync(Guid userId);

    /// <summary>
    /// Unfollow a user
    /// </summary>
    Task UnfollowUserAsync(Guid userId);

    /// <summary>
    /// Get user's followers
    /// </summary>
    Task<IEnumerable<UserDto>> GetFollowersAsync(Guid userId);

    /// <summary>
    /// Get users that a user is following
    /// </summary>
    Task<IEnumerable<UserDto>> GetFollowingAsync(Guid userId);

    /// <summary>
    /// Check if following a user
    /// </summary>
    Task<bool> IsFollowingAsync(Guid userId);

    /// <summary>
    /// Get follow counts
    /// </summary>
    Task<(int followers, int following)> GetFollowCountsAsync(Guid userId);

    #endregion

    #region Notifications

    /// <summary>
    /// Get user's notifications
    /// </summary>
    Task<IEnumerable<NotificationDto>> GetNotificationsAsync(int pageNumber = 1, int pageSize = 20);

    /// <summary>
    /// Get unread notification count
    /// </summary>
    Task<int> GetUnreadCountAsync();

    /// <summary>
    /// Mark notification as read
    /// </summary>
    Task MarkAsReadAsync(Guid notificationId);

    /// <summary>
    /// Mark all notifications as read
    /// </summary>
    Task MarkAllAsReadAsync();

    /// <summary>
    /// Delete a notification
    /// </summary>
    Task DeleteNotificationAsync(Guid notificationId);

    #endregion

    #region Search

    /// <summary>
    /// Advanced search across posts and users
    /// </summary>
    Task<SearchResultsDto> SearchAsync(
        string query,
        string[] filters = null,
        int pageNumber = 1,
        int pageSize = 20);

    /// <summary>
    /// Get trending topics
    /// </summary>
    Task<IEnumerable<string>> GetTrendingTopicsAsync();

    /// <summary>
    /// Get trending hashtags
    /// </summary>
    Task<IEnumerable<string>> GetTrendingHashtagsAsync();

    #endregion

    #region Health

    /// <summary>
    /// Check API health
    /// </summary>
    Task<bool> HealthCheckAsync();

    #endregion
}
