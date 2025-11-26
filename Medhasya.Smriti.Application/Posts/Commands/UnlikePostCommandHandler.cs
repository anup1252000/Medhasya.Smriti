using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Posts.Commands;

/// <summary>
/// Handler for the UnlikePostCommand. Removes a user's like from a post.
/// Performs validation to ensure the post exists and the user has previously liked it.
/// </summary>
public class UnlikePostCommandHandler : IRequestHandler<UnlikePostCommand, Unit>
{
    private readonly IPostRepository _postRepository;
    private readonly IRepository<Like> _likeRepository;

    /// <summary>
    /// Initializes a new instance of the UnlikePostCommandHandler.
    /// </summary>
    /// <param name="postRepository">The repository for managing posts.</param>
    /// <param name="likeRepository">The repository for managing likes.</param>
    public UnlikePostCommandHandler(IPostRepository postRepository, IRepository<Like> likeRepository)
    {
        _postRepository = postRepository ?? throw new ArgumentNullException(nameof(postRepository));
        _likeRepository = likeRepository ?? throw new ArgumentNullException(nameof(likeRepository));
    }

    /// <summary>
    /// Handles the UnlikePostCommand by removing a like record.
    /// </summary>
    /// <param name="request">The UnlikePostCommand containing post ID and user ID.</param>
    /// <param name="cancellationToken">The cancellation token for the operation.</param>
    /// <returns>A completed task.</returns>
    /// <exception cref="KeyNotFoundException">Thrown if the post is not found or the user hasn't liked the post.</exception>
    public async Task<Unit> Handle(UnlikePostCommand request, CancellationToken cancellationToken)
    {
        // Validate that the post exists
        var post = await _postRepository.GetByIdAsync(request.PostId)
            ?? throw new KeyNotFoundException($"Post with ID {request.PostId} not found");

        // Find the existing like record
        var like = await GetUserLikeAsync(request.PostId, request.UserId)
            ?? throw new KeyNotFoundException($"User has not liked this post");

        // Remove the like from the database
        await _likeRepository.DeleteAsync(like);
        
        return Unit.Value;
    }

    /// <summary>
    /// Helper method to find a user's like on a specific post.
    /// </summary>
    /// <param name="postId">The post ID.</param>
    /// <param name="userId">The user ID.</param>
    /// <returns>The like record if found; otherwise, null.</returns>
    private async Task<Like?> GetUserLikeAsync(Guid postId, Guid userId)
    {
        // Get all likes and filter by post and user (temporary solution)
        // TODO: Implement a dedicated query method in ILikeRepository for better performance
        var allLikes = await _likeRepository.GetAllAsync();
        return allLikes.FirstOrDefault(l => l.PostId == postId && l.UserId == userId);
    }
}
