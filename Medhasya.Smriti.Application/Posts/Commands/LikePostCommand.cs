using MediatR;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Command to like a post. Returns the ID of the created like.
/// </summary>
public record LikePostCommand : IRequest<Guid>
{
/// <summary>Gets or initializes the unique identifier of the post to like.</summary>
    public Guid PostId { get; init; }

    /// <summary>Gets or initializes the unique identifier of the user liking the post.</summary>
  public Guid UserId { get; init; }
}
