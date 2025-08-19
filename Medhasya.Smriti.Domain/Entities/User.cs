namespace Medhasya.Smriti.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty;
    public string About { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string ProfileImageUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<Experience> Experiences { get; set; } = new();
    public List<Education> Education { get; set; } = new();
    public List<Skill> Skills { get; set; } = new();
    public List<Connection> Connections { get; set; } = new();
    public List<Post> Posts { get; set; } = new();
}