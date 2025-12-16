using MediatR;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Queries;

public class GetPostByIdQueryHandler : IRequestHandler<GetPostByIdQuery, PostDto>
{
    private readonly IPostRepository _postRepository;

    public GetPostByIdQueryHandler(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }

    public async Task<PostDto> Handle(GetPostByIdQuery request, CancellationToken cancellationToken)
    {
        var post = await _postRepository.GetByIdWithDetailsAsync(request.Id)
            ?? throw new KeyNotFoundException($"Post with ID {request.Id} not found");

        return new PostDto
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
            IsLikedByCurrentUser = request.CurrentUserId.HasValue && 
                post.Likes.Any(l => l.UserId == request.CurrentUserId)
        };
    }
}