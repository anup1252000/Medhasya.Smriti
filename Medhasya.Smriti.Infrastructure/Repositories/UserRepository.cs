using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Search.Filters;
using Medhasya.Smriti.Application.Search.Models;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    private const string CacheKeyPrefix = "User_";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

    public UserRepository(ApplicationDbContext context, IMemoryCache cache)
        : base(context, cache)
    {
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));

        var cacheKey = $"{CacheKeyPrefix}Email_{email.ToLowerInvariant()}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheDuration);
            entry.SetPriority(CacheItemPriority.High);

            return await _dbSet
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower(), cancellationToken);
        });
    }

    public async Task<(IReadOnlyList<User> Items, int Total)> SearchPeopleAsync(PeopleSearchFilter filter)
    {
        var query = _dbSet.AsQueryable();

        // Apply search term filter
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var searchLower = filter.SearchTerm.ToLower();
            query = query.Where(u =>
               EF.Functions.Like(u.FirstName.ToLower(), $"%{searchLower}%") ||
              EF.Functions.Like(u.LastName.ToLower(), $"%{searchLower}%") ||
           EF.Functions.Like(u.Email.ToLower(), $"%{searchLower}%") ||
          (u.Headline != null && EF.Functions.Like(u.Headline.ToLower(), $"%{searchLower}%")));
        }

        // Apply location filter
        if (!string.IsNullOrWhiteSpace(filter.Location))
        {
            var locationLower = filter.Location.ToLower();
            query = query.Where(u => u.Location != null && EF.Functions.Like(u.Location.ToLower(), $"%{locationLower}%"));
        }

        // Apply headline filter
        if (!string.IsNullOrWhiteSpace(filter.Headline))
        {
            var headlineLower = filter.Headline.ToLower();
            query = query.Where(u => u.Headline != null && EF.Functions.Like(u.Headline.ToLower(), $"%{headlineLower}%"));
        }

        // Get total count
        var total = await query.CountAsync();

        // Apply sorting
        query = filter.SortBy switch
        {
            SearchSortOrder.MostRecent => query.OrderByDescending(u => u.CreatedAt),
            SearchSortOrder.Alphabetical => query.OrderBy(u => u.FirstName).ThenBy(u => u.LastName),
            _ => query.OrderBy(u => u.FirstName).ThenBy(u => u.LastName)
        };

        // Apply pagination
        var items = await query
            .AsNoTracking()
    .Include(u => u.Connections)
         .Skip((filter.Page - 1) * filter.PageSize)
        .Take(filter.PageSize)
            .ToListAsync();

        return (items.AsReadOnly(), total);
    }

    public async Task<IReadOnlyList<User>> GetSearchSuggestionsAsync(string searchTerm, int maxResults)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return Array.Empty<User>();

        var searchLower = searchTerm.ToLower();
        return await _dbSet
          .AsNoTracking()
            .Where(u =>
    EF.Functions.Like(u.FirstName.ToLower(), $"%{searchLower}%") ||
       EF.Functions.Like(u.LastName.ToLower(), $"%{searchLower}%"))
      .OrderBy(u => u.FirstName)
            .Take(maxResults)
            .ToListAsync();
    }

    public override async Task<User?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Id cannot be empty", nameof(id));

        var cacheKey = $"{CacheKeyPrefix}{id}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheDuration);
            entry.SetPriority(CacheItemPriority.High);

            return await _dbSet
      .FirstOrDefaultAsync(u => u.Id == id);
        });
    }

    public async Task<IReadOnlyList<User>> SearchAsync(string searchTerm, int page = 1, int pageSize = 10)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return Array.Empty<User>();

        searchTerm = searchTerm.ToLower();
        return await _dbSet
   .AsNoTracking()
          .Where(u =>
 EF.Functions.Like(u.FirstName.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(u.LastName.ToLower(), $"%{searchTerm}%") ||
                EF.Functions.Like(u.Email.ToLower(), $"%{searchTerm}%") ||
          (u.Headline != null && EF.Functions.Like(u.Headline.ToLower(), $"%{searchTerm}%")) ||
                (u.Location != null && EF.Functions.Like(u.Location.ToLower(), $"%{searchTerm}%")))
            .OrderBy(u => u.FirstName)
  .ThenBy(u => u.LastName)
       .Skip((page - 1) * pageSize)
        .Take(pageSize)
     .ToListAsync();
    }

    /// <summary>
    /// Search users by name or email - implements IUserRepository
    /// </summary>
    public async Task<IReadOnlyList<User>> SearchUsersAsync(string searchTerm, int pageNumber = 1, int pageSize = 20)
    {
        return await SearchAsync(searchTerm, pageNumber, pageSize);
    }

    public override async Task<User> AddAsync(User entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        // Check for duplicate email
        var existingUser = await GetByEmailAsync(entity.Email);
        if (existingUser != null)
            throw new InvalidOperationException($"User with email {entity.Email} already exists");

        var strategy = _context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            await InvalidateUserCacheAsync(entity);
            return entity;
        });
    }

    public override async Task UpdateAsync(User entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        // Check if user exists
        var existingUser = await _dbSet.FindAsync(entity.Id);
        if (existingUser == null)
            throw new KeyNotFoundException($"User with ID {entity.Id} not found");

        // Check for duplicate email if email is being changed
        if (entity.Email != existingUser.Email)
        {
            var userWithSameEmail = await _dbSet
     .AsNoTracking()
   .FirstOrDefaultAsync(u => u.Email.ToLower() == entity.Email.ToLower() && u.Id != entity.Id);

            if (userWithSameEmail != null)
                throw new InvalidOperationException($"User with email {entity.Email} already exists");
        }

        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
          {
              existingUser.Email = entity.Email;
              existingUser.FirstName = entity.FirstName;
              existingUser.LastName = entity.LastName;
              existingUser.Headline = entity.Headline;
              existingUser.About = entity.About;
              existingUser.Location = entity.Location;
              existingUser.ProfileImageUrl = entity.ProfileImageUrl;
              existingUser.UpdatedAt = DateTime.UtcNow;

              await _context.SaveChangesAsync();
              await InvalidateUserCacheAsync(existingUser);
              return (object?)null;
          });
    }

    public override async Task DeleteAsync(User entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
    {
        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
        await InvalidateUserCacheAsync(entity);
        return (object?)null;
    });
    }

    private async Task InvalidateUserCacheAsync(User user)
    {
        var keysToRemove = new[]
        {
         $"{CacheKeyPrefix}{user.Id}",
            $"{CacheKeyPrefix}Email_{user.Email.ToLowerInvariant()}",
            $"{CacheKeyPrefix}Details_{user.Id}"
     };

        foreach (var key in keysToRemove)
        {
            _cache.Remove(key);
        }

        await Task.CompletedTask;
    }
}
