using MediatR;
using Medhasya.Smriti.Application.Follows.Models;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Follows.Queries;

public class GetUserFollowersQueryHandler : IRequestHandler<GetUserFollowersQuery, IReadOnlyList<FollowDto>>
{
    private readonly IFollowRepository _followRepository;

    public GetUserFollowersQueryHandler(IFollowRepository followRepository)
    {
        _followRepository = followRepository;
    }

    public async Task<IReadOnlyList<FollowDto>> Handle(GetUserFollowersQuery request, CancellationToken cancellationToken)
    {
        var followers = await _followRepository.GetUserFollowersAsync(request.UserId, request.Page, request.PageSize);

        return followers.Select(f => new FollowDto
        {
           Id = f.Id,
        FollowerId = f.FollowerId,
            FollowingId = f.FollowingId,
           FollowerName = f.Follower.FirstName + " " + f.Follower.LastName,
   FollowerEmail = f.Follower.Email,
    CreatedAt = f.CreatedAt,
      IsActive = f.IsActive
        }).ToList().AsReadOnly();
}
}
