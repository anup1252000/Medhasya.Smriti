using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Application.Repositories;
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

    public async Task<User?> GetByEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty", nameof(email));

        var cacheKey = $"{CacheKeyPrefix}Email_{email.ToLowerInvariant()}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheDuration);
            entry.SetPriority(CacheItemPriority.High);
            
            return await _dbSet
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        });
    }

    public async Task<User?> GetByIdWithDetailsAsync(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Id cannot be empty", nameof(id));

        var cacheKey = $"{CacheKeyPrefix}Details_{id}";
        return await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SetAbsoluteExpiration(CacheDuration);
            entry.SetPriority(CacheItemPriority.Normal);
            
            return await _dbSet
                .Include(u => u.Experiences.OrderByDescending(e => e.StartDate))
                .Include(u => u.Education.OrderByDescending(e => e.StartDate))
                .Include(u => u.Skills)
                .Include(u => u.Posts
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(10))
                .Include(u => u.Connections)
                .AsSplitQuery()
                .FirstOrDefaultAsync(u => u.Id == id);
        });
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

    public override async Task<User> AddAsync(User entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        // Check for duplicate email
        var existingUser = await GetByEmailAsync(entity.Email);
        if (existingUser != null)
            throw new InvalidOperationException($"User with email {entity.Email} already exists");

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            await InvalidateUserCacheAsync(entity);
            return entity;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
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

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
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
            await transaction.CommitAsync();
            await InvalidateUserCacheAsync(existingUser);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public override async Task DeleteAsync(User entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            await InvalidateUserCacheAsync(entity);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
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
