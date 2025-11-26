using MediatR;
using Medhasya.Smriti.Application.Posts.Models;

namespace Medhasya.Smriti.Application.Posts.Queries;

/// <summary>
/// Query to retrieve a single comment by its ID.
/// Does not require authentication - anonymous users can view comments.
/// </summary>
public record GetCommentByIdQuery : IRequest<CommentDto>
{
    /// <summary>
    /// The unique identifier of the comment to retrieve.
    /// </summary>
    public Guid CommentId { get; init; }
}
