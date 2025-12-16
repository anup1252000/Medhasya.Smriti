using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Handler for updating an existing comment.
/// Validates comment ownership and content before updating.
/// </summary>
public class UpdateCommentCommandHandler : IRequestHandler<UpdateCommentCommand>
{
    private readonly ICommentRepository _commentRepository;

    public UpdateCommentCommandHandler(ICommentRepository commentRepository)
    {
    _commentRepository = commentRepository;
    }

    public async Task Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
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
     throw new UnauthorizedAccessException("Only the comment creator can update this comment.");
    }

   // Validate content
        if (string.IsNullOrWhiteSpace(request.Content))
        {
         throw new ArgumentException("Comment content cannot be empty.");
        }

    if (request.Content.Length > 1000)
        {
     throw new ArgumentException("Comment content cannot exceed 1000 characters.");
        }

        // Update comment
 comment.Content = request.Content.Trim();
        comment.UpdatedAt = DateTime.UtcNow;

        await _commentRepository.UpdateAsync(comment);
    }
}
