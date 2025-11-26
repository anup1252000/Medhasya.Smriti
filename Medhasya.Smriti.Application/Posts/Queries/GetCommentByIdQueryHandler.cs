using MediatR;
using Medhasya.Smriti.Application.Posts.Models;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Queries;

/// <summary>
/// Handler for retrieving a single comment by ID.
/// Includes user information for display purposes.
/// </summary>
public class GetCommentByIdQueryHandler : IRequestHandler<GetCommentByIdQuery, CommentDto>
{
    private readonly ICommentRepository _commentRepository;

    public GetCommentByIdQueryHandler(ICommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }

    public async Task<CommentDto> Handle(GetCommentByIdQuery request, CancellationToken cancellationToken)
    {
        var comment = await _commentRepository.GetByIdWithDetailsAsync(request.CommentId);

        if (comment == null)
        {
            throw new KeyNotFoundException($"Comment with ID {request.CommentId} not found.");
        }

        return new CommentDto
        {
            Id = comment.Id,
            PostId = comment.PostId,
            UserId = comment.UserId,
            UserName = comment.User?.FirstName + " " + comment.User?.LastName ?? "Anonymous",
            UserProfileImage = comment.User?.ProfileImageUrl,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt
        };
    }
}
