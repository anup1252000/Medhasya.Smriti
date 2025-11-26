using MediatR;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Command to create a new comment on a post.
/// Does not require authentication - anonymous users can comment.
/// </summary>
public record CreateCommentCommand : IRequest<Guid>
{
    /// <summary>
    /// The unique identifier of the post to comment on.
    /// </summary>
    public Guid PostId { get; init; }

    /// <summary>
    /// The unique identifier of the user creating the comment.
    /// Can be a guest user ID for anonymous comments.
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    /// The text content of the comment.
    /// Must not be empty or exceed maximum length.
    /// </summary>
    public string Content { get; init; } = string.Empty;
}
