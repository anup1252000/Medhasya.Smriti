using MediatR;

namespace Medhasya.Smriti.Application.Posts.Queries;

/// <summary>
/// Query to retrieve the count of likes on a post.
/// </summary>
public record GetPostLikeCountQuery : IRequest<int>
{
    /// <summary>Gets or initializes the unique identifier of the post.</summary>
    public Guid PostId { get; init; }
}
