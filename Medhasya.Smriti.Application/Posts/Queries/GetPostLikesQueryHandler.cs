using MediatR;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Queries;

public class GetPostLikesQueryHandler : IRequestHandler<GetPostLikesQuery, IReadOnlyList<UserLikeDto>>
{
    private readonly ILikeRepository _likeRepository;

    public GetPostLikesQueryHandler(ILikeRepository likeRepository)
    {
        _likeRepository = likeRepository;
    }

    public async Task<IReadOnlyList<UserLikeDto>> Handle(GetPostLikesQuery request, CancellationToken cancellationToken)
    {
        var likes = await _likeRepository.GetLikesForPostAsync(request.PostId);

        return likes.Select(like => new UserLikeDto
        {
            UserId = like.UserId,
            FirstName = like.User?.FirstName ?? "Unknown",
            LastName = like.User?.LastName ?? "",
            FullName = like.User?.GetFullName() ?? "Unknown User",
            ProfileImageUrl = like.User?.ProfileImageUrl,
            LikedAt = like.CreatedAt
        }).ToList();
    }
}
