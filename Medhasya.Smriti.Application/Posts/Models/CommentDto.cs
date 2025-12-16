using MessagePack;

namespace Medhasya.Smriti.Application.Posts.Models;

/// <summary>
/// Data transfer object for comment information.
/// Contains comment details including user info and timestamps.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class CommentDto
{
    public Guid Id { get; set; }
    public Guid PostId { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? UserProfileImage { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
