using MessagePack;

namespace Medhasya.Smriti.Domain.Entities;

[MessagePackObject]
public class Education
{
    [Key(0)]
    public Guid Id { get; set; }
    [Key(1)]
    public Guid UserId { get; set; }
    [Key(2)]
    public string School { get; set; } = string.Empty;
    [Key(3)]
    public string Degree { get; set; } = string.Empty;
    [Key(4)]
    public string FieldOfStudy { get; set; } = string.Empty;
    [Key(5)]
    public DateTime StartDate { get; set; }
    [Key(6)]
    public DateTime? EndDate { get; set; }
    [Key(7)]
    public string Description { get; set; } = string.Empty;
    [Key(8)]
    public User User { get; set; } = null!;
}