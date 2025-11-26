using MessagePack;

namespace Medhasya.Smriti.Application.Posts.Models;

/// <summary>
/// Data transfer object for comment information.
/// Contains comment details including user info and timestamps.
/// </summary>
[MessagePackObject]
public class CommentDto
{
    [Key(0)]
    public Guid Id { get; set; }

    [Key(1)]
    public Guid PostId { get; set; }

    [Key(2)]
    public Guid UserId { get; set; }

    [Key(3)]
    public string UserName { get; set; } = string.Empty;

    [Key(4)]
    public string? UserProfileImage { get; set; }

    [Key(5)]
    public string Content { get; set; } = string.Empty;

    [Key(6)]
    public DateTime CreatedAt { get; set; }

    [Key(7)]
    public DateTime? UpdatedAt { get; set; }
}
