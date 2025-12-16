using MessagePack;

namespace Medhasya.Smriti.Domain.SignalR.Messages;

[MessagePackObject]
public class PresenceUpdate
{
    [Key(0)]
    public Guid UserId { get; set; }

    [Key(1)]
    public string UserName { get; set; } = string.Empty;

    [Key(2)]
    public bool IsOnline { get; set; }

    [Key(3)]
    public DateTime LastSeen { get; set; } = DateTime.UtcNow;

 [Key(4)]
    public string? CurrentActivity { get; set; }

 [Key(5)]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
