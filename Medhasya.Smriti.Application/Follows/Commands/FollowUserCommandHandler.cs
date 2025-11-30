using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Follows.Commands;

public class FollowUserCommandHandler : IRequestHandler<FollowUserCommand, Guid>
{
private readonly IFollowRepository _followRepository;
    private readonly IUserRepository _userRepository;

    public FollowUserCommandHandler(
        IFollowRepository followRepository,
 IUserRepository userRepository)
    {
        _followRepository = followRepository;
     _userRepository = userRepository;
    }

    public async Task<Guid> Handle(FollowUserCommand request, CancellationToken cancellationToken)
    {
        // Verify follower exists
        var follower = await _userRepository.GetByIdAsync(request.FollowerId)
  ?? throw new KeyNotFoundException($"User with ID {request.FollowerId} not found");

      // Verify following user exists
        var following = await _userRepository.GetByIdAsync(request.FollowingId)
?? throw new KeyNotFoundException($"User with ID {request.FollowingId} not found");

      // Cannot follow yourself
        if (request.FollowerId == request.FollowingId)
          throw new InvalidOperationException("You cannot follow yourself");

        // Check if already following
        var existingFollow = await _followRepository.GetFollowAsync(request.FollowerId, request.FollowingId);
        if (existingFollow != null && existingFollow.IsActive)
            throw new InvalidOperationException("Already following this user");

        // Reactivate if was previously unfollowed
 if (existingFollow != null && !existingFollow.IsActive)
  {
          existingFollow.IsActive = true;
            existingFollow.CreatedAt = DateTime.UtcNow;
    await _followRepository.UpdateAsync(existingFollow);
   return existingFollow.Id;
        }

  var follow = new Follow
      {
  FollowerId = request.FollowerId,
       FollowingId = request.FollowingId,
   IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _followRepository.AddAsync(follow);
        return follow.Id;
    }
}
