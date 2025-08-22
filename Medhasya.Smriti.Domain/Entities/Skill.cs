using MessagePack;

namespace Medhasya.Smriti.Domain.Entities;

[MessagePackObject]
public class Skill
{
    [Key(0)]
    public Guid Id { get; set; }
    [Key(1)]
    public string Name { get; set; } = string.Empty;
    [Key(2)]
    public List<User> Users { get; set; } = new();
}