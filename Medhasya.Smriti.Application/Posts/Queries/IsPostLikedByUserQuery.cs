using MediatR;

namespace Medhasya.Smriti.Application.Posts.Queries;

/// <summary>
/// Query to check if a user has liked a specific post.
/// </summary>
public record IsPostLikedByUserQuery : IRequest<bool>
{
    /// <summary>Gets or initializes the unique identifier of the post.</summary>
    public Guid PostId { get; init; }

    /// <summary>Gets or initializes the unique identifier of the user.</summary>
    public Guid UserId { get; init; }
}
