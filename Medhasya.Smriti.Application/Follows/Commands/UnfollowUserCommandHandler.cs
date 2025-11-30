using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Follows.Commands;

public class UnfollowUserCommandHandler : IRequestHandler<UnfollowUserCommand, Unit>
{
    private readonly IFollowRepository _followRepository;

    public UnfollowUserCommandHandler(IFollowRepository followRepository)
    {
        _followRepository = followRepository;
    }

    public async Task<Unit> Handle(UnfollowUserCommand request, CancellationToken cancellationToken)
    {
      var follow = await _followRepository.GetFollowAsync(request.FollowerId, request.FollowingId)
         ?? throw new KeyNotFoundException($"Follow relationship not found");

        if (!follow.IsActive)
 throw new InvalidOperationException("Not following this user");

        // Soft delete - mark as inactive instead of hard delete
        follow.IsActive = false;
 await _followRepository.UpdateAsync(follow);

        return Unit.Value;
    }
}
