using MediatR;

namespace Medhasya.Smriti.Application.Follows.Commands;

public class UnfollowUserCommand : IRequest<Unit>
{
    public Guid FollowerId { get; set; }
    public Guid FollowingId { get; set; }
}
