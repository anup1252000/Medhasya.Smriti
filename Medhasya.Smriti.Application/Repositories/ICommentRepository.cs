using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Repositories;

/// <summary>
/// Repository interface for comment operations.
/// Provides data access methods for comment entities.
/// </summary>
public interface ICommentRepository : IRepository<Comment>
{
    /// <summary>
    /// Retrieves all comments for a specific post with pagination.
    /// </summary>
    /// <param name="postId">The unique identifier of the post.</param>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="pageSize">The number of comments per page.</param>
    /// <returns>A read-only list of comments for the post.</returns>
    Task<IReadOnlyList<Comment>> GetByPostIdAsync(Guid postId, int page = 1, int pageSize = 10);

    /// <summary>
    /// Retrieves all comments by a specific user with pagination.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <param name="page">The page number (1-based).</param>
    /// <param name="pageSize">The number of comments per page.</param>
    /// <returns>A read-only list of comments by the user.</returns>
    Task<IReadOnlyList<Comment>> GetByUserIdAsync(Guid userId, int page = 1, int pageSize = 10);

    /// <summary>
    /// Retrieves a comment with its related user and post information.
    /// </summary>
    /// <param name="id">The unique identifier of the comment.</param>
    /// <returns>The comment with full details, or null if not found.</returns>
    Task<Comment?> GetByIdWithDetailsAsync(Guid id);

    /// <summary>
    /// Gets the count of comments for a specific post.
    /// </summary>
    /// <param name="postId">The unique identifier of the post.</param>
    /// <returns>The number of comments on the post.</returns>
    Task<int> GetCommentCountAsync(Guid postId);

    /// <summary>
    /// Gets all comments for a specific post without pagination.
    /// Used for getting comment count and full lists.
    /// </summary>
    /// <param name="postId">The unique identifier of the post.</param>
    /// <returns>A read-only list of all comments for the post.</returns>
    Task<IReadOnlyList<Comment>> GetCommentsByPostIdAsync(Guid postId);
}
