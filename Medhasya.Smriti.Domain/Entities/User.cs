using System.ComponentModel.DataAnnotations;
using MessagePack;

namespace Medhasya.Smriti.Domain.Entities;

[MessagePackObject]
public partial class User
{
    [System.ComponentModel.DataAnnotations.Key]
    [MessagePack.Key(0)]
    public Guid Id { get; set; }

    [Required]
    [EmailAddress]
    [MessagePack.Key(1)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MessagePack.Key(2)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MessagePack.Key(3)]
    public string LastName { get; set; } = string.Empty;

    [MessagePack.Key(4)]
    public string? Headline { get; set; }

    [MessagePack.Key(5)]
    public string? About { get; set; }

    [MessagePack.Key(6)]
    public string? Location { get; set; }

    [MessagePack.Key(7)]
    public string? ProfileImageUrl { get; set; }

    // External Authentication Providers
    [MessagePack.Key(17)]
    public string? FacebookId { get; set; }

    [MessagePack.Key(18)]
    public string? GoogleId { get; set; }

    [MessagePack.Key(19)]
    public string? MicrosoftId { get; set; }

    [MessagePack.Key(20)]
    public string? AuthenticationProvider { get; set; }

    [Required]
    [MessagePack.Key(8)]
    public DateTime CreatedAt { get; set; }

    [Required]
    [MessagePack.Key(9)]
    public DateTime UpdatedAt { get; set; }

    [MessagePack.Key(10)]
    public ICollection<Experience> Experiences { get; private set; } = new List<Experience>();

    [MessagePack.Key(11)]
    public ICollection<Education> Education { get; private set; } = new List<Education>();

    [MessagePack.Key(12)]
    public ICollection<Skill> Skills { get; private set; } = new List<Skill>();

    [MessagePack.Key(13)]
    public ICollection<Post> Posts { get; private set; } = new List<Post>();

    [MessagePack.Key(14)]
    public ICollection<Connection> Connections { get; private set; } = new List<Connection>();

    [MessagePack.Key(15)]
    public ICollection<Follow> Followers { get; private set; } = new List<Follow>();

    [MessagePack.Key(16)]
    public ICollection<Follow> Following { get; private set; } = new List<Follow>();

    public User()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public User(string email, string firstName, string lastName, string? headline = null, string? about = null, string? location = null, string? profileImageUrl = null)
        : this()
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));

        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty", nameof(lastName));

        Email = email;
        FirstName = firstName;
        LastName = lastName;
        Headline = headline;
        About = about;
        Location = location;
        ProfileImageUrl = profileImageUrl;
    }

    public void AddExperience(Experience experience)
    {
        if (experience == null)
            throw new ArgumentNullException(nameof(experience));

        Experiences.Add(experience);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddEducation(Education education)
    {
        if (education == null)
            throw new ArgumentNullException(nameof(education));

        Education.Add(education);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddSkill(Skill skill)
    {
        if (skill == null)
            throw new ArgumentNullException(nameof(skill));

        Skills.Add(skill);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddPost(Post post)
    {
        if (post == null)
            throw new ArgumentNullException(nameof(post));

        Posts.Add(post);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddConnection(Connection connection)
    {
        if (connection == null)
            throw new ArgumentNullException(nameof(connection));

        Connections.Add(connection);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddFollower(Follow follower)
    {
        if (follower == null)
            throw new ArgumentNullException(nameof(follower));

        Followers.Add(follower);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddFollowing(Follow following)
    {
        if (following == null)
            throw new ArgumentNullException(nameof(following));

        Following.Add(following);
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveExperience(Guid experienceId)
    {
        var experience = Experiences.FirstOrDefault(e => e.Id == experienceId);
        if (experience != null)
        {
            Experiences.Remove(experience);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void RemoveEducation(Guid educationId)
    {
        var education = Education.FirstOrDefault(e => e.Id == educationId);
        if (education != null)
        {
            Education.Remove(education);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void RemoveSkill(Guid skillId)
    {
        var skill = Skills.FirstOrDefault(s => s.Id == skillId);
        if (skill != null)
        {
            Skills.Remove(skill);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void RemovePost(Guid postId)
    {
        var post = Posts.FirstOrDefault(p => p.Id == postId);
        if (post != null)
        {
            Posts.Remove(post);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void RemoveConnection(Guid connectionId)
    {
        var connection = Connections.FirstOrDefault(c => c.Id == connectionId);
        if (connection != null)
        {
            Connections.Remove(connection);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void RemoveFollower(Guid followerId)
    {
        var follower = Followers.FirstOrDefault(f => f.Id == followerId);
        if (follower != null)
        {
            Followers.Remove(follower);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void RemoveFollowing(Guid followingId)
    {
        var following = Following.FirstOrDefault(f => f.Id == followingId);
        if (following != null)
        {
            Following.Remove(following);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public string GetFullName()
    {
        return $"{FirstName} {LastName}".Trim();
    }

    public void Update(string email, string firstName, string lastName, string? headline = null, string? about = null, string? location = null, string? profileImageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));

        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be empty", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be empty", nameof(lastName));

        Email = email;
        FirstName = firstName;
        LastName = lastName;
        Headline = headline;
        About = about;
        Location = location;
        ProfileImageUrl = profileImageUrl;
        UpdatedAt = DateTime.UtcNow;
    }
}