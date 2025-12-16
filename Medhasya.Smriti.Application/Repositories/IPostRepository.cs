using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Application.Search.Filters;

namespace Medhasya.Smriti.Application.Repositories;

public interface IPostRepository : IRepository<Post>
{
    Task<Post?> GetByIdWithDetailsAsync(Guid id);
    Task<IReadOnlyList<Post>> GetByUserIdAsync(Guid userId, int page = 1, int pageSize = 10);
    Task<IReadOnlyList<Post>> GetFeedForUserAsync(Guid userId, int page = 1, int pageSize = 10);
    Task<IReadOnlyList<Post>> SearchAsync(string searchTerm, int page = 1, int pageSize = 10);
    
    Task<(IReadOnlyList<Post> Items, int Total)> SearchPostsAsync(PostSearchFilter filter);
    
    Task<IReadOnlyList<string>> GetHashtagSuggestionsAsync(string searchTerm, int maxResults);
    
    Task<IReadOnlyList<(string Hashtag, int Count)>> GetTrendingHashtagsAsync(int limit);
}