using MediatR;
using Medhasya.Smriti.Application.Follows.Models;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Follows.Queries;

public class GetUserFollowingQueryHandler : IRequestHandler<GetUserFollowingQuery, IReadOnlyList<FollowDto>>
{
    private readonly IFollowRepository _followRepository;

    public GetUserFollowingQueryHandler(IFollowRepository followRepository)
    {
        _followRepository = followRepository;
  }

    public async Task<IReadOnlyList<FollowDto>> Handle(GetUserFollowingQuery request, CancellationToken cancellationToken)
    {
      var following = await _followRepository.GetUserFollowingAsync(request.UserId, request.Page, request.PageSize);

        return following.Select(f => new FollowDto
{
            Id = f.Id,
FollowerId = f.FollowerId,
            FollowingId = f.FollowingId,
     FollowingName = f.Following.FirstName + " " + f.Following.LastName,
  FollowingEmail = f.Following.Email,
   CreatedAt = f.CreatedAt,
         IsActive = f.IsActive
        }).ToList().AsReadOnly();
    }
}
