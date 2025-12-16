using MessagePack;

namespace Medhasya.Smriti.Domain.Entities;

[MessagePackObject]
public class Post
{
    [Key(0)]
    public Guid Id { get; set; }
    [Key(1)]
    public Guid UserId { get; set; }
    [Key(2)]
    public string Content { get; set; } = string.Empty;
    [Key(3)]
    public string? MediaUrl { get; set; }
    [Key(4)]
    public DateTime CreatedAt { get; set; }
    [Key(5)]
    public DateTime? UpdatedAt { get; set; }
    [Key(6)]
    public User User { get; set; } = null!;
    [Key(7)]
    public List<Comment> Comments { get; set; } = new();
    [Key(8)]
    public List<Like> Likes { get; set; } = new();
    [Key(9)]
    public int ShareCount { get; set; } = 0;
}