using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Repositories;

public interface IPostRepository : IRepository<Post>
{
    Task<Post?> GetByIdWithDetailsAsync(Guid id);
    Task<IReadOnlyList<Post>> GetByUserIdAsync(Guid userId, int page = 1, int pageSize = 10);
    Task<IReadOnlyList<Post>> GetFeedForUserAsync(Guid userId, int page = 1, int pageSize = 10);
    Task<IReadOnlyList<Post>> SearchAsync(string searchTerm, int page = 1, int pageSize = 10);
}