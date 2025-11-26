using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Handler for creating a new comment on a post.
/// Validates post exists, validates comment content, and persists the comment.
/// </summary>
public class CreateCommentCommandHandler : IRequestHandler<CreateCommentCommand, Guid>
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;

    public CreateCommentCommandHandler(ICommentRepository commentRepository, IPostRepository postRepository, IUserRepository userRepository)
    {
        _commentRepository = commentRepository;
        _postRepository = postRepository;
        _userRepository = userRepository;
    }

    public async Task<Guid> Handle(CreateCommentCommand request, CancellationToken cancellationToken)
    {
        // Validate post exists
        var post = await _postRepository.GetByIdAsync(request.PostId);
        if (post == null)
        {
            throw new KeyNotFoundException($"Post with ID {request.PostId} not found.");
        }

        // Validate user exists
        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with ID {request.UserId} not found.");
        }

        // Validate comment content
        if (string.IsNullOrWhiteSpace(request.Content))
        {
            throw new ArgumentException("Comment content cannot be empty.");
        }

        if (request.Content.Length > 1000)
        {
            throw new ArgumentException("Comment content cannot exceed 1000 characters.");
        }

        // Create and save comment
        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            PostId = request.PostId,
            UserId = request.UserId,
            Content = request.Content.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        await _commentRepository.AddAsync(comment);
        return comment.Id;
    }
}
