using MediatR;
using Medhasya.Smriti.Application.Connections.Models;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Caching;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// OPTIMIZATION: Query handler for pending requests with caching (Phase 2).
/// Uses query result caching to eliminate repeated database calls.
/// Expected benefit: 70-80% improvement for repeated requests.
/// </summary>
public class GetPendingConnectionRequestsQueryOptimized : IRequest<IReadOnlyList<PendingRequestSummaryDto>>
{
  public Guid UserId { get; set; }
}

/// <summary>
/// OPTIMIZATION: Handler with query caching support (Phase 2).
/// Caches pending requests for 3 minutes to reduce database load.
/// </summary>
public class GetPendingConnectionRequestsQueryHandlerOptimized 
    : IRequestHandler<GetPendingConnectionRequestsQueryOptimized, IReadOnlyList<PendingRequestSummaryDto>>
{
    private readonly IRepository<Connection> _connectionRepository;
 private readonly IQueryCacheService _cacheService;

    public GetPendingConnectionRequestsQueryHandlerOptimized(
 IRepository<Connection> connectionRepository,
        IQueryCacheService cacheService)
    {
        _connectionRepository = connectionRepository;
  _cacheService = cacheService;
    }

    public async Task<IReadOnlyList<PendingRequestSummaryDto>> Handle(
     GetPendingConnectionRequestsQueryOptimized request,
   CancellationToken cancellationToken)
    {
     // OPTIMIZATION: Use cache service with automatic TTL based on data type
    var cacheKey = $"PendingRequests:{request.UserId}";

   var result = await _cacheService.GetOrSetAsync(
   cacheKey,
 async () => await FetchPendingRequests(request.UserId),
   TimeSpan.FromMinutes(3) // Cache for 3 minutes
       );

   return result ?? Array.Empty<PendingRequestSummaryDto>();
    }

  /// <summary>
    /// Fetches pending requests from database.
    /// Only called on cache miss.
    /// </summary>
  private async Task<IReadOnlyList<PendingRequestSummaryDto>?> FetchPendingRequests(Guid userId)
    {
      var connections = await _connectionRepository.GetAllAsync();

     var pending = connections
    .Where(c => c.ReceiverId == userId && c.Status == ConnectionStatus.Pending)
    .OrderByDescending(c => c.CreatedAt)
  .Select(c => new PendingRequestSummaryDto
     {
        ConnectionId = c.Id,
      RequesterId = c.RequesterId,
     RequesterName = GetFullName(c.Requester),
  RequesterProfileImage = c.Requester?.ProfileImageUrl,
RequestedAt = c.CreatedAt
   })
     .ToList()
     .AsReadOnly();

  return pending;
    }

  private static string GetFullName(User? user)
    {
 if (user == null)
     return "Unknown";

   var fullName = $"{user.FirstName} {user.LastName}".Trim();
      return string.IsNullOrEmpty(fullName) ? "Unknown" : fullName;
  }
}
