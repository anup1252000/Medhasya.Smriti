using MediatR;

namespace Medhasya.Smriti.Application.Follows.Commands;

public class FollowUserCommand : IRequest<Guid>
{
    public Guid FollowerId { get; set; }
    public Guid FollowingId { get; set; }
}
