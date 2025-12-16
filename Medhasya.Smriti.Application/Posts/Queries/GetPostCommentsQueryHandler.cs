using MediatR;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Queries;

/// <summary>
/// Handler for retrieving paginated comments for a post.
/// Returns comments in reverse chronological order (newest first).
/// </summary>
public class GetPostCommentsQueryHandler : IRequestHandler<GetPostCommentsQuery, IReadOnlyList<CommentDto>>
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPostRepository _postRepository;

    public GetPostCommentsQueryHandler(ICommentRepository commentRepository, IPostRepository postRepository)
    {
        _commentRepository = commentRepository;
        _postRepository = postRepository;
    }

    public async Task<IReadOnlyList<CommentDto>> Handle(GetPostCommentsQuery request, CancellationToken cancellationToken)
    {
        // Validate page and pageSize
        if (request.Page < 1)
        {
            throw new ArgumentException("Page number must be greater than 0.", nameof(request.Page));
        }

        if (request.PageSize < 1 || request.PageSize > 100)
        {
            throw new ArgumentException("Page size must be between 1 and 100.", nameof(request.PageSize));
        }

        // Verify post exists
        var post = await _postRepository.GetByIdAsync(request.PostId);
        if (post == null)
        {
            throw new KeyNotFoundException($"Post with ID {request.PostId} not found.");
        }

        // Retrieve comments
        var comments = await _commentRepository.GetByPostIdAsync(request.PostId, request.Page, request.PageSize);

        // Map to DTO
        var commentDtos = comments
            .Select(c => new CommentDto
            {
                Id = c.Id,
                PostId = c.PostId,
                UserId = c.UserId,
                UserName = c.User?.FirstName + " " + c.User?.LastName ?? "Anonymous",
                UserProfileImage = c.User?.ProfileImageUrl,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            })
            .ToList()
            .AsReadOnly();

        return commentDtos;
    }
}
