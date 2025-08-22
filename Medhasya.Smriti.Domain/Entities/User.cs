using MessagePack;

namespace Medhasya.Smriti.Domain.Entities;

[MessagePackObject]
public class User
{
    [Key(0)]
    public Guid Id { get; set; }
    [Key(1)]
    public string Email { get; set; } = string.Empty;
    [Key(2)]
    public string FirstName { get; set; } = string.Empty;
    [Key(3)]
    public string LastName { get; set; } = string.Empty;
    [Key(4)]
    public string Headline { get; set; } = string.Empty;
    [Key(5)]
    public string About { get; set; } = string.Empty;
    [Key(6)]
    public string Location { get; set; } = string.Empty;
    [Key(7)]
    public string ProfileImageUrl { get; set; } = string.Empty;
    [Key(8)]
    public DateTime CreatedAt { get; set; }
    [Key(9)]
    public DateTime? UpdatedAt { get; set; }
    [Key(10)]
    public List<Experience> Experiences { get; set; } = new();
    [Key(11)]
    public List<Education> Education { get; set; } = new();
    [Key(12)]
    public List<Skill> Skills { get; set; } = new();
    [Key(13)]
    public List<Connection> Connections { get; set; } = new();
    [Key(14)]
    public List<Post> Posts { get; set; } = new();
}