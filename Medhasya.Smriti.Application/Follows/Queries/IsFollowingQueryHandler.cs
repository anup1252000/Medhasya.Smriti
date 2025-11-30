using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Follows.Queries;

public class IsFollowingQueryHandler : IRequestHandler<IsFollowingQuery, bool>
{
    private readonly IFollowRepository _followRepository;

    public IsFollowingQueryHandler(IFollowRepository followRepository)
    {
        _followRepository = followRepository;
    }

    public async Task<bool> Handle(IsFollowingQuery request, CancellationToken cancellationToken)
    {
      var follow = await _followRepository.GetFollowAsync(request.FollowerId, request.FollowingId);
        return follow != null && follow.IsActive;
    }
}
