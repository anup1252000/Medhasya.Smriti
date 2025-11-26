using MediatR;
using Medhasya.Smriti.Application.Posts.Models;

namespace Medhasya.Smriti.Application.Posts.Queries;

/// <summary>
/// Query to retrieve all comments for a specific post with pagination.
/// Does not require authentication - anonymous users can view comments.
/// </summary>
public record GetPostCommentsQuery : IRequest<IReadOnlyList<CommentDto>>
{
    /// <summary>
    /// The unique identifier of the post.
    /// </summary>
    public Guid PostId { get; init; }

    /// <summary>
    /// The page number (1-based). Defaults to 1.
    /// </summary>
    public int Page { get; init; } = 1;

    /// <summary>
    /// The number of comments per page. Defaults to 10, maximum 100.
    /// </summary>
    public int PageSize { get; init; } = 10;
}
