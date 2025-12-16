using MediatR;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Posts.Queries;

/// <summary>
/// Handler for the GetPostLikeCountQuery. Returns the number of likes on a post.
/// </summary>
public class GetPostLikeCountQueryHandler : IRequestHandler<GetPostLikeCountQuery, int>
{
    private readonly IPostRepository _postRepository;

    /// <summary>
    /// Initializes a new instance of the GetPostLikeCountQueryHandler.
    /// </summary>
    /// <param name="postRepository">The repository for managing posts.</param>
    public GetPostLikeCountQueryHandler(IPostRepository postRepository)
  {
     _postRepository = postRepository ?? throw new ArgumentNullException(nameof(postRepository));
    }

    /// <summary>
    /// Handles the GetPostLikeCountQuery by retrieving the like count for a post.
    /// </summary>
    /// <param name="request">The GetPostLikeCountQuery containing the post ID.</param>
    /// <param name="cancellationToken">The cancellation token for the operation.</param>
    /// <returns>The number of likes on the post.</returns>
    /// <exception cref="KeyNotFoundException">Thrown if the post is not found.</exception>
    public async Task<int> Handle(GetPostLikeCountQuery request, CancellationToken cancellationToken)
    {
        // Retrieve the post with all details including likes
        var post = await _postRepository.GetByIdWithDetailsAsync(request.PostId)
            ?? throw new KeyNotFoundException($"Post with ID {request.PostId} not found");

        // Return the count of likes
        return post.Likes.Count;
    }
}
