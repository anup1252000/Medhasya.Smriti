using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Repositories;

public interface IFollowRepository : IRepository<Follow>
{
    Task<Follow?> GetFollowAsync(Guid followerId, Guid followingId);

  Task<IReadOnlyList<Follow>> GetUserFollowersAsync(Guid userId, int page = 1, int pageSize = 20);

    Task<IReadOnlyList<Follow>> GetUserFollowingAsync(Guid userId, int page = 1, int pageSize = 20);

    Task<int> GetFollowerCountAsync(Guid userId);

    Task<int> GetFollowingCountAsync(Guid userId);

    Task<bool> IsFollowingAsync(Guid followerId, Guid followingId);
}
