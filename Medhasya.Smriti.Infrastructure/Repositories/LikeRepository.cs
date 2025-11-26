using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Medhasya.Smriti.Domain.Entities;
using Medhasya.Smriti.Infrastructure.Persistence;

namespace Medhasya.Smriti.Infrastructure.Repositories;

/// <summary>
/// Repository for managing Like entities.
/// Provides CRUD operations for post likes with caching support.
/// </summary>
public class LikeRepository : GenericRepository<Like>
{
  /// <summary>
    /// Initializes a new instance of the LikeRepository.
    /// </summary>
    /// <param name="context">The Entity Framework DbContext.</param>
    /// <param name="cache">The memory cache for storing like data.</param>
    public LikeRepository(ApplicationDbContext context, IMemoryCache cache) 
        : base(context, cache) { }
}
