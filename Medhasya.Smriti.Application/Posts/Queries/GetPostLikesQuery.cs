using MediatR;
using Medhasya.Smriti.Application.Posts.Models;

namespace Medhasya.Smriti.Application.Posts.Queries;

public record GetPostLikesQuery : IRequest<IReadOnlyList<UserLikeDto>>
{
    public Guid PostId { get; init; }
}
