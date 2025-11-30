using MessagePack;

namespace Medhasya.Smriti.Domain.SignalR.Messages;

[MessagePackObject]
public class NotificationMessage
{
    [Key(0)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Key(1)]
    public string Type { get; set; } = string.Empty; // "Like", "Comment", "Follow", etc.

  [Key(2)]
    public string Title { get; set; } = string.Empty;

    [Key(3)]
    public string Message { get; set; } = string.Empty;

    [Key(4)]
    public Guid? RelatedEntityId { get; set; }

    [Key(5)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Key(6)]
    public bool IsRead { get; set; }

    [Key(7)]
    public string? Data { get; set; }
}
