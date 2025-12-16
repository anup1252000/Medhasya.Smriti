using MessagePack;

namespace Medhasya.Smriti.Application.Follows.Models;

[MessagePackObject(keyAsPropertyName: true)]
public class FollowDto
{
    public Guid Id { get; set; }
    public Guid FollowerId { get; set; }
    public Guid FollowingId { get; set; }
    public string? FollowerName { get; set; }
    public string? FollowerEmail { get; set; }
    public string? FollowingName { get; set; }
    public string? FollowingEmail { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }
}
