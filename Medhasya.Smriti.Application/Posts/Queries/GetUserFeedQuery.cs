using MediatR;
using Medhasya.Smriti.Application.Posts.Models;

namespace Medhasya.Smriti.Application.Posts.Queries;

public record GetUserFeedQuery : IRequest<IReadOnlyList<PostDto>>
{
    public Guid UserId { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}