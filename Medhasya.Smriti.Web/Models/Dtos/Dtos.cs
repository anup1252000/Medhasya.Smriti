using MessagePack;

namespace Medhasya.Smriti.Web.Models.Dtos;

/// <summary>
/// Data Transfer Object for Post
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class PostDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string? Content { get; set; }
    public UserDto? User { get; set; }
    public string? ImageUrl { get; set; }
    public int LikeCount { get; set; }
    public int CommentCount { get; set; }
    public int ShareCount { get; set; }
    public bool IsLikedByUser { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public IEnumerable<CommentDto> Comments { get; set; } = new List<CommentDto>();
}

/// <summary>
/// Data Transfer Object for Comment
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class CommentDto
{
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public Guid UserId { get; set; }
    public string? Content { get; set; }
    public UserDto? User { get; set; }
    public int LikeCount { get; set; }
    public bool IsLikedByUser { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Data Transfer Object for User
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class UserDto
{
    public Guid Id { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Bio { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? Location { get; set; }
    public string? Website { get; set; }
    public int FollowerCount { get; set; }
    public int FollowingCount { get; set; }
    public int ConnectionCount { get; set; }
    public bool IsFollowing { get; set; }
    public string? ConnectionStatus { get; set; } // None, Pending, Connected
    public DateTime CreatedAt { get; set; }
    public DateTime? LastSeenAt { get; set; }
    public bool IsOnline { get; set; }

    [IgnoreMember]
    public string FullName => $"{FirstName} {LastName}";
}

/// <summary>
/// Data Transfer Object for Connection
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class ConnectionDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ConnectedUserId { get; set; }
    public string Status { get; set; } // Pending, Connected, Blocked
    public UserDto ConnectedUser { get; set; }
    public UserDto RequestingUser { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ConnectedAt { get; set; }
}

/// <summary>
/// Data Transfer Object for Notification
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class NotificationDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Type { get; set; } // Like, Comment, Connection, Follow, Mention
    public string Title { get; set; }
    public string Message { get; set; }
    public Guid? RelatedEntityId { get; set; } // PostId, CommentId, UserId, etc.
    public string RelatedEntityType { get; set; } // Post, Comment, User, Connection
    public UserDto SenderUser { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}

/// <summary>
/// Data Transfer Object for Search Results
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class SearchResultsDto
{
    public IEnumerable<PostDto> Posts { get; set; } = new List<PostDto>();
    public IEnumerable<UserDto> Users { get; set; } = new List<UserDto>();
    public int TotalPostsCount { get; set; }
    public int TotalUsersCount { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    
    [IgnoreMember]
    public int TotalPages => (int)Math.Ceiling((double)TotalPostsCount / PageSize);
}

/// <summary>
/// Data Transfer Object for Like
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class LikeDto
{
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public Guid UserId { get; set; }
    public UserDto User { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Data Transfer Object for Follow
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class FollowDto
{
    public Guid Id { get; set; }
    public Guid FollowerId { get; set; }
    public Guid FollowingId { get; set; }
    public UserDto Follower { get; set; }
    public UserDto Following { get; set; }
    public DateTime CreatedAt { get; set; }
}
