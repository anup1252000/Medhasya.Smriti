using MessagePack;

namespace Medhasya.Smriti.Domain.Entities;

[MessagePackObject]
public class Like
{
    [Key(0)]
    public Guid Id { get; set; }
    [Key(1)]
    public Guid UserId { get; set; }
    [Key(2)]
    public Guid PostId { get; set; }
    [Key(3)]
    public DateTime CreatedAt { get; set; }
    [Key(4)]
    public User User { get; set; } = null!;
    [Key(5)]
    public Post Post { get; set; } = null!;
}