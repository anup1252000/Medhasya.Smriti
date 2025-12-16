using MediatR;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Command to delete a comment.
/// Only the comment creator can delete their own comments.
/// </summary>
public record DeleteCommentCommand : IRequest
{
    /// <summary>
    /// The unique identifier of the comment to delete.
 /// </summary>
    public Guid Id { get; init; }

    /// <summary>
/// The unique identifier of the user deleting the comment.
    /// Must be the original comment creator.
    /// </summary>
    public Guid UserId { get; init; }
}
