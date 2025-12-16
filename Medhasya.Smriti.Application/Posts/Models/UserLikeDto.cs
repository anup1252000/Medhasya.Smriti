using MessagePack;

namespace Medhasya.Smriti.Application.Posts.Models;

[MessagePackObject]
public class UserLikeDto
{
    [Key(0)]
    public Guid UserId { get; set; }
    
    [Key(1)]
    public string FirstName { get; set; } = string.Empty;
    
    [Key(2)]
    public string LastName { get; set; } = string.Empty;
    
    [Key(3)]
    public string FullName { get; set; } = string.Empty;
    
    [Key(4)]
    public string? ProfileImageUrl { get; set; }
    
    [Key(5)]
    public DateTime LikedAt { get; set; }
}
