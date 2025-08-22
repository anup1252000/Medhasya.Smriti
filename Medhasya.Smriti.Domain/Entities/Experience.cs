using MessagePack;

namespace Medhasya.Smriti.Domain.Entities;

[MessagePackObject]
public class Experience
{
    [Key(0)]
    public Guid Id { get; set; }
    [Key(1)]
    public Guid UserId { get; set; }
    [Key(2)]
    public string Title { get; set; } = string.Empty;
    [Key(3)]
    public string CompanyName { get; set; } = string.Empty;
    [Key(4)]
    public string Location { get; set; } = string.Empty;
    [Key(5)]
    public bool IsCurrentRole { get; set; }
    [Key(6)]
    public DateTime StartDate { get; set; }
    [Key(7)]
    public DateTime? EndDate { get; set; }
    [Key(8)]
    public string Description { get; set; } = string.Empty;
    [Key(9)]
    public User User { get; set; } = null!;
}