using MediatR;

namespace Medhasya.Smriti.Application.Follows.Queries;

public class GetFollowerCountQuery : IRequest<int>
{
    public Guid UserId { get; set; }
}

public class GetFollowingCountQuery : IRequest<int>
{
    public Guid UserId { get; set; }
}
