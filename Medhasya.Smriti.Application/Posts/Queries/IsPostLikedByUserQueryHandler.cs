using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Queries;

/// <summary>
/// Handler for the IsPostLikedByUserQuery. Checks if a user has liked a specific post.
/// </summary>
public class IsPostLikedByUserQueryHandler : IRequestHandler<IsPostLikedByUserQuery, bool>
{
    private readonly IPostRepository _postRepository;

    /// <summary>
/// Initializes a new instance of the IsPostLikedByUserQueryHandler.
    /// </summary>
    /// <param name="postRepository">The repository for managing posts.</param>
    public IsPostLikedByUserQueryHandler(IPostRepository postRepository)
    {
     _postRepository = postRepository ?? throw new ArgumentNullException(nameof(postRepository));
    }

    /// <summary>
    /// Handles the IsPostLikedByUserQuery by checking if a user has liked a post.
    /// </summary>
    /// <param name="request">The IsPostLikedByUserQuery containing post ID and user ID.</param>
    /// <param name="cancellationToken">The cancellation token for the operation.</param>
    /// <returns>True if the user has liked the post; otherwise, false.</returns>
    /// <exception cref="KeyNotFoundException">Thrown if the post is not found.</exception>
    public async Task<bool> Handle(IsPostLikedByUserQuery request, CancellationToken cancellationToken)
    {
        // Retrieve the post with all details including likes
      var post = await _postRepository.GetByIdWithDetailsAsync(request.PostId)
            ?? throw new KeyNotFoundException($"Post with ID {request.PostId} not found");

      // Check if the user has liked this post
return post.Likes.Any(l => l.UserId == request.UserId);
    }
}
