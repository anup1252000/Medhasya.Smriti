using MessagePack;

namespace Medhasya.Smriti.Application.Posts.Models;

[MessagePackObject(keyAsPropertyName: true)]
public class UserLikeDto
{
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public DateTime LikedAt { get; set; }
}
