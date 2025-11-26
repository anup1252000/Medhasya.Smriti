using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Handler for deleting a comment.
/// Validates comment ownership before deletion.
/// </summary>
public class DeleteCommentCommandHandler : IRequestHandler<DeleteCommentCommand>
{
    private readonly ICommentRepository _commentRepository;

    public DeleteCommentCommandHandler(ICommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }

    public async Task Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
    {
        // Find comment
        var comment = await _commentRepository.GetByIdAsync(request.Id);
        if (comment == null)
        {
            throw new KeyNotFoundException($"Comment with ID {request.Id} not found.");
        }

        // Verify ownership
        if (comment.UserId != request.UserId)
        {
            throw new UnauthorizedAccessException("Only the comment creator can delete this comment.");
        }

        // Delete comment
        await _commentRepository.DeleteAsync(comment);
    }
}
