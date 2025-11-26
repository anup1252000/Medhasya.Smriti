using MediatR;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Command to unlike a post. Removes the user's like from the post.
/// </summary>
public record UnlikePostCommand : IRequest<Unit>
{
    /// <summary>Gets or initializes the unique identifier of the post to unlike.</summary>
    public Guid PostId { get; init; }

    /// <summary>Gets or initializes the unique identifier of the user removing the like.</summary>
    public Guid UserId { get; init; }
}
