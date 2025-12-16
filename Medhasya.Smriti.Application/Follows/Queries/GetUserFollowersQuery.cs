using MediatR;
using Medhasya.Smriti.Application.Follows.Models;

namespace Medhasya.Smriti.Application.Follows.Queries;

public class GetUserFollowersQuery : IRequest<IReadOnlyList<FollowDto>>
{
    public Guid UserId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
