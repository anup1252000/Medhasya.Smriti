using System;

namespace Medhasya.Smriti.Domain.Entities;

/// <summary>
/// Represents a notification for a user.
/// Notifications can be for connection requests, likes, comments, messages, etc.
/// </summary>
public class Notification
{
    /// <summary>Unique identifier for the notification.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>User ID who sends/triggers the notification.</summary>
   public Guid SenderId { get; set; }

    /// <summary>User ID who receives the notification.</summary>
    public Guid ReceiverId { get; set; }

    /// <summary>Type of notification (e.g., ConnectionRequest, Like, Comment, Message).</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Notification title/subject.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Notification message body.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// JSON data containing additional information.
    /// Example: {"sourceUserId": "...", "postId": "...", "commentId": "...}
    /// </summary>
    public string? Data { get; set; }

 /// <summary>ID of the entity that triggered the notification (post, comment, etc.).</summary>
    public Guid? RelatedEntityId { get; set; }

    /// <summary>Whether the notification has been read by the receiver.</summary>
    public bool IsRead { get; set; } = false;

    /// <summary>When the notification was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>When the notification was marked as read.</summary>
    public DateTime? ReadAt { get; set; }

    // Navigation Properties
    public User Sender { get; set; } = null!;
    public User Receiver { get; set; } = null!;
}
