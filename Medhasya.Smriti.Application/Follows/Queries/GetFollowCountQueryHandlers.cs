using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Follows.Queries;

public class GetFollowerCountQueryHandler : IRequestHandler<GetFollowerCountQuery, int>
{
    private readonly IFollowRepository _followRepository;

    public GetFollowerCountQueryHandler(IFollowRepository followRepository)
    {
        _followRepository = followRepository;
    }

    public async Task<int> Handle(GetFollowerCountQuery request, CancellationToken cancellationToken)
    {
        return await _followRepository.GetFollowerCountAsync(request.UserId);
    }
}

public class GetFollowingCountQueryHandler : IRequestHandler<GetFollowingCountQuery, int>
{
 private readonly IFollowRepository _followRepository;

    public GetFollowingCountQueryHandler(IFollowRepository followRepository)
  {
  _followRepository = followRepository;
    }

    public async Task<int> Handle(GetFollowingCountQuery request, CancellationToken cancellationToken)
    {
        return await _followRepository.GetFollowingCountAsync(request.UserId);
    }
}
