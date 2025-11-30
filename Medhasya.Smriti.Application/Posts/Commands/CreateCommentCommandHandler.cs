using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Application.Services;
using Medhasya.Smriti.Domain.SignalR.Messages;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Handler for creating a new comment on a post.
/// Validates post exists, validates comment content, and persists the comment.
/// Broadcasts real-time notifications via SignalR.
/// </summary>
public class CreateCommentCommandHandler : IRequestHandler<CreateCommentCommand, Guid>
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationBroadcastService _notificationService;
    private readonly IFeedBroadcastService _feedService;
    private readonly ILogger<CreateCommentCommandHandler> _logger;

    public CreateCommentCommandHandler(
        ICommentRepository commentRepository,
        IPostRepository postRepository,
        IUserRepository userRepository,
        INotificationBroadcastService notificationService,
        IFeedBroadcastService feedService,
        ILogger<CreateCommentCommandHandler> logger)
    {
        _commentRepository = commentRepository;
        _postRepository = postRepository;
        _userRepository = userRepository;
        _notificationService = notificationService;
        _feedService = feedService;
        _logger = logger;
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

        try
        {
            // Send notification to post author
            if (post.UserId != request.UserId)
            {
                var notification = new NotificationMessage
                {
                    Id = Guid.NewGuid(),
                    Type = "Comment",
                    Title = $"{user.FirstName} commented on your post",
                    Message = request.Content.Length > 50 ? request.Content.Substring(0, 50) + "..." : request.Content,
                    RelatedEntityId = post.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsRead = false
                };

                await _notificationService.SendNotificationToUserAsync(post.UserId.ToString(), notification);
                _logger.LogInformation("Comment notification sent to post author {PostAuthorId}", post.UserId);
            }

            // Broadcast feed update for live comment display
            var feedUpdate = new FeedUpdate
            {
                PostId = post.Id,
                UserId = user.Id,
                AuthorName = $"{user.FirstName} {user.LastName}",
                Content = request.Content,
                CreatedAt = DateTime.UtcNow,
                UpdateType = "Comment",
                CommentsCount = (await _commentRepository.GetCommentsByPostIdAsync(post.Id)).Count
            };

            await _feedService.BroadcastPostUpdateAsync(feedUpdate);
            _logger.LogInformation("Comment feed update broadcasted for post {PostId}", post.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error broadcasting comment notification for post {PostId}", post.Id);
            // Don't throw - comment is already saved
        }

        return comment.Id;
    }
}
