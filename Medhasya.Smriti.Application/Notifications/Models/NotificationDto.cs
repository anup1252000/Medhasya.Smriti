using MessagePack;

namespace Medhasya.Smriti.Application.Notifications.Models;

[MessagePackObject]
public class NotificationDto
{
  [Key(0)]
    public Guid Id { get; set; }
    
    [Key(1)]
    public Guid UserId { get; set; }
 
    [Key(2)]
    public string Type { get; set; } = string.Empty;
    
    [Key(3)]
    public string Title { get; set; } = string.Empty;
    
    [Key(4)]
    public string Message { get; set; } = string.Empty;
    
    [Key(5)]
    public string? Data { get; set; }
    
    [Key(6)]
    public Guid? RelatedEntityId { get; set; }
    
  [Key(7)]
    public bool IsRead { get; set; }
    
    [Key(8)]
    public DateTime CreatedAt { get; set; }
    
    [Key(9)]
    public DateTime? ReadAt { get; set; }
}
