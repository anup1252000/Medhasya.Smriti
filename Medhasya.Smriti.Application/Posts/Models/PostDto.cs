using MessagePack;

namespace Medhasya.Smriti.Application.Posts.Models;

[MessagePackObject]
public class PostDto
{
    [Key(0)]
    public Guid Id { get; set; }
    [Key(1)]
    public Guid UserId { get; set; }
    [Key(2)]
    public string UserName { get; set; } = string.Empty;
    [Key(3)]
    public string? UserProfileImage { get; set; }
    [Key(4)]
    public string Content { get; set; } = string.Empty;
    [Key(5)]
    public string? MediaUrl { get; set; }
    [Key(6)]
    public DateTime CreatedAt { get; set; }
    [Key(7)]
    public DateTime? UpdatedAt { get; set; }
    [Key(8)]
    public int CommentsCount { get; set; }
    [Key(9)]
    public int LikesCount { get; set; }
    [Key(10)]
    public bool IsLikedByCurrentUser { get; set; }
}