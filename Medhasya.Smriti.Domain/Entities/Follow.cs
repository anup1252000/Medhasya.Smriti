using System;
using System.ComponentModel.DataAnnotations.Schema;
using MessagePack;

namespace Medhasya.Smriti.Domain.Entities;

/// <summary>
/// Represents a follow relationship between users.
/// Unlike Connections (bidirectional), Follows are unidirectional.
/// User A can follow User B without User B following User A back.
/// </summary>
[MessagePackObject]
public class Follow
{
    /// <summary>Unique identifier for the follow relationship.</summary>
    [Key(0)]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>User ID of the person doing the following.</summary>
    [Key(1)]
    public Guid FollowerId { get; set; }

    /// <summary>User ID of the person being followed.</summary>
    [Key(2)]
    public Guid FollowingId { get; set; }

    /// <summary>When the follow was created.</summary>
    [Key(3)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Whether this follow relationship is active.</summary>
    [Key(4)]
    public bool IsActive { get; set; } = true;

    // Navigation Properties
    [IgnoreMember]
    [ForeignKey("FollowerId")]
    public User Follower { get; set; } = null!;

    [IgnoreMember]
    [ForeignKey("FollowingId")]
    public User Following { get; set; } = null!;
}
