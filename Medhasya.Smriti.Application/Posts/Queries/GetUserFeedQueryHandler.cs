using MediatR;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Queries;

public class GetUserFeedQueryHandler : IRequestHandler<GetUserFeedQuery, IReadOnlyList<PostDto>>
{
    private readonly IPostRepository _postRepository;

    public GetUserFeedQueryHandler(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }

    public async Task<IReadOnlyList<PostDto>> Handle(GetUserFeedQuery request, CancellationToken cancellationToken)
    {
        var posts = await _postRepository.GetFeedForUserAsync(request.UserId, request.Page, request.PageSize);

        return posts.Select(post => new PostDto
        {
            Id = post.Id,
            UserId = post.UserId,
            UserName = post.User.GetFullName(),
            UserProfileImage = post.User.ProfileImageUrl,
            Content = post.Content,
            MediaUrl = post.MediaUrl,
            CreatedAt = post.CreatedAt,
            UpdatedAt = post.UpdatedAt,
            CommentsCount = post.Comments.Count,
            LikesCount = post.Likes.Count,
            IsLikedByCurrentUser = post.Likes.Any(l => l.UserId == request.UserId)
        }).ToList();
    }
}