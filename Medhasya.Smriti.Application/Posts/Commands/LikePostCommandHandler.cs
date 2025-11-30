using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Application.Services;
using Medhasya.Smriti.Domain.SignalR.Messages;
using Microsoft.Extensions.Logging;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Handler for the LikePostCommand. Creates a new Like record linking a user to a post.
/// Performs validation to ensure the post exists and the user hasn't already liked the post.
/// Broadcasts real-time notification via SignalR.
/// </summary>
public class LikePostCommandHandler : IRequestHandler<LikePostCommand, Guid>
{
    private readonly IPostRepository _postRepository;
    private readonly IRepository<Like> _likeRepository;
    private readonly IUserRepository _userRepository;
    private readonly INotificationBroadcastService _notificationService;
 private readonly ILogger<LikePostCommandHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the LikePostCommandHandler.
    /// </summary>
    /// <param name="postRepository">The repository for managing posts.</param>
    /// <param name="likeRepository">The repository for managing likes.</param>
    /// <param name="userRepository">The repository for managing users.</param>
    /// <param name="notificationService">The service for broadcasting real-time notifications.</param>
    /// <param name="logger">Logger for diagnostics.</param>
    public LikePostCommandHandler(
        IPostRepository postRepository,
        IRepository<Like> likeRepository,
   IUserRepository userRepository,
        INotificationBroadcastService notificationService,
        ILogger<LikePostCommandHandler> logger)
    {
        _postRepository = postRepository ?? throw new ArgumentNullException(nameof(postRepository));
        _likeRepository = likeRepository ?? throw new ArgumentNullException(nameof(likeRepository));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles the LikePostCommand by creating a new like record and broadcasting a real-time notification.
  /// </summary>
    /// <param name="request">The LikePostCommand containing post ID and user ID.</param>
    /// <param name="cancellationToken">The cancellation token for the operation.</param>
    /// <returns>The ID of the newly created like.</returns>
/// <exception cref="KeyNotFoundException">Thrown if the post or user is not found.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the user has already liked the post.</exception>
    public async Task<Guid> Handle(LikePostCommand request, CancellationToken cancellationToken)
    {
        // Validate that the post exists
        var post = await _postRepository.GetByIdAsync(request.PostId)
    ?? throw new KeyNotFoundException($"Post with ID {request.PostId} not found");

   // Validate that the user exists
    var likerUser = await _userRepository.GetByIdAsync(request.UserId)
            ?? throw new KeyNotFoundException($"User with ID {request.UserId} not found");

        // Check if the user has already liked this post
        var existingLike = await GetUserLikeAsync(request.PostId, request.UserId);
        if (existingLike != null)
        {
            throw new InvalidOperationException("User has already liked this post");
        }

        // Create a new like record
        var like = new Like
        {
            Id = Guid.NewGuid(),
  PostId = request.PostId,
            UserId = request.UserId,
  CreatedAt = DateTime.UtcNow
        };

        // Save the like to the database
        var createdLike = await _likeRepository.AddAsync(like);

 try
        {
         // Broadcast real-time notification to the post author
            if (post.UserId != request.UserId)
            {
           var notification = new NotificationMessage
        {
        Id = Guid.NewGuid(),
         Type = "Like",
       Title = $"{likerUser.FirstName} liked your post",
         Message = post.Content?.Length > 50 ? post.Content.Substring(0, 50) + "..." : post.Content,
         RelatedEntityId = post.Id,
                 CreatedAt = DateTime.UtcNow,
      IsRead = false
        };

  await _notificationService.SendNotificationToUserAsync(post.UserId.ToString(), notification);
           _logger.LogInformation("Like notification sent to user {PostAuthorId} for post {PostId}", post.UserId, post.Id);
    }
   }
     catch (Exception ex)
        {
  _logger.LogError(ex, "Error broadcasting like notification for post {PostId}", post.Id);
            // Don't throw - we want the like to be saved even if notification broadcast fails
  }

        return createdLike.Id;
    }

    /// <summary>
    /// Helper method to check if a user has already liked a specific post.
    /// </summary>
    /// <param name="postId">The post ID.</param>
    /// <param name="userId">The user ID.</param>
    /// <returns>The existing like if found; otherwise, null.</returns>
    private async Task<Like?> GetUserLikeAsync(Guid postId, Guid userId)
    {
        var allLikes = await _likeRepository.GetAllAsync();
        return allLikes.FirstOrDefault(l => l.PostId == postId && l.UserId == userId);
    }
}
