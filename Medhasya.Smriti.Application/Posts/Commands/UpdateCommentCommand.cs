using MediatR;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Command to update an existing comment.
/// Only the comment creator can update their own comments.
/// </summary>
public record UpdateCommentCommand : IRequest
{
 /// <summary>
    /// The unique identifier of the comment to update.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
  /// The unique identifier of the user updating the comment.
    /// Must be the original comment creator.
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    /// The new text content of the comment.
    /// Must not be empty or exceed maximum length.
    /// </summary>
    public string Content { get; init; } = string.Empty;
}
