using MediatR;

namespace Medhasya.Smriti.Application.Follows.Queries;

public class IsFollowingQuery : IRequest<bool>
{
    public Guid FollowerId { get; set; }
    public Guid FollowingId { get; set; }
}
