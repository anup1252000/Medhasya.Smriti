using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Repositories;

/// <summary>
/// Interface for Like repository operations
/// </summary>
public interface ILikeRepository : IRepository<Like>
{
    /// <summary>
    /// Gets all likes for a specific post with user information
    /// </summary>
    Task<IReadOnlyList<Like>> GetLikesForPostAsync(Guid postId);
    
    /// <summary>
    /// Gets like count for a post
    /// </summary>
    Task<int> GetLikeCountAsync(Guid postId);
    
    /// <summary>
    /// Checks if a user has liked a post
    /// </summary>
    Task<bool> HasUserLikedPostAsync(Guid postId, Guid userId);
    
    /// <summary>
    /// Gets a specific like by post and user
    /// </summary>
    Task<Like?> GetLikeAsync(Guid postId, Guid userId);
}
