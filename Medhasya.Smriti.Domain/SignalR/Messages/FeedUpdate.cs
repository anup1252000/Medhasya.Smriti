using MessagePack;

namespace Medhasya.Smriti.Domain.SignalR.Messages;

[MessagePackObject]
public class FeedUpdate
{
    [Key(0)]
    public Guid PostId { get; set; }

    [Key(1)]
    public Guid UserId { get; set; }

    [Key(2)]
    public string AuthorName { get; set; } = string.Empty;

    [Key(3)]
    public string Content { get; set; } = string.Empty;

    [Key(4)]
    public string? MediaUrl { get; set; }

    [Key(5)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Key(6)]
    public string UpdateType { get; set; } = "Created"; // "Created", "Updated", "Deleted"

    [Key(7)]
    public int LikesCount { get; set; }

    [Key(8)]
    public int CommentsCount { get; set; }
}
