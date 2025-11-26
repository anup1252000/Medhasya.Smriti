using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Handler for the LikePostCommand. Creates a new Like record linking a user to a post.
/// Performs validation to ensure the post exists and the user hasn't already liked the post.
/// </summary>
public class LikePostCommandHandler : IRequestHandler<LikePostCommand, Guid>
{
    private readonly IPostRepository _postRepository;
    private readonly IRepository<Like> _likeRepository;

    /// <summary>
    /// Initializes a new instance of the LikePostCommandHandler.
    /// </summary>
    /// <param name="postRepository">The repository for managing posts.</param>
    /// <param name="likeRepository">The repository for managing likes.</param>
    public LikePostCommandHandler(IPostRepository postRepository, IRepository<Like> likeRepository)
    {
        _postRepository = postRepository ?? throw new ArgumentNullException(nameof(postRepository));
        _likeRepository = likeRepository ?? throw new ArgumentNullException(nameof(likeRepository));
    }

    /// <summary>
    /// Handles the LikePostCommand by creating a new like record.
    /// </summary>
    /// <param name="request">The LikePostCommand containing post ID and user ID.</param>
    /// <param name="cancellationToken">The cancellation token for the operation.</param>
    /// <returns>The ID of the newly created like.</returns>
  /// <exception cref="KeyNotFoundException">Thrown if the post is not found.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the user has already liked the post.</exception>
    public async Task<Guid> Handle(LikePostCommand request, CancellationToken cancellationToken)
    {
        // Validate that the post exists
        var post = await _postRepository.GetByIdAsync(request.PostId)
  ?? throw new KeyNotFoundException($"Post with ID {request.PostId} not found");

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
        // Get all likes and filter by post and user (temporary solution)
        // TODO: Implement a dedicated query method in ILikeRepository for better performance
        var allLikes = await _likeRepository.GetAllAsync();
 return allLikes.FirstOrDefault(l => l.PostId == postId && l.UserId == userId);
    }
}
