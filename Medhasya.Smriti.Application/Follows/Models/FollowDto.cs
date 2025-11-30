using MessagePack;

namespace Medhasya.Smriti.Application.Follows.Models;

[MessagePackObject]
public class FollowDto
{
    [Key(0)]
    public Guid Id { get; set; }
    
    [Key(1)]
    public Guid FollowerId { get; set; }
    
    [Key(2)]
    public Guid FollowingId { get; set; }
    
    [Key(3)]
    public string? FollowerName { get; set; }
    
    [Key(4)]
    public string? FollowerEmail { get; set; }
    
    [Key(5)]
    public string? FollowingName { get; set; }
    
    [Key(6)]
    public string? FollowingEmail { get; set; }
    
    [Key(7)]
    public DateTime CreatedAt { get; set; }
    
    [Key(8)]
    public bool IsActive { get; set; }
}
