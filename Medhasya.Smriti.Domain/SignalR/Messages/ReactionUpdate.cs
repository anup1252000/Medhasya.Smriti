using MessagePack;

namespace Medhasya.Smriti.Domain.SignalR.Messages;

[MessagePackObject]
public class ReactionUpdate
{
    [Key(0)]
    public Guid PostId { get; set; }

    [Key(1)]
    public Guid UserId { get; set; }

    [Key(2)]
public string ReactionType { get; set; } = string.Empty; // "Like", "Dislike", etc.

  [Key(3)]
    public bool IsActive { get; set; } = true;

    [Key(4)]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Key(5)]
    public int TotalLikes { get; set; }
}
