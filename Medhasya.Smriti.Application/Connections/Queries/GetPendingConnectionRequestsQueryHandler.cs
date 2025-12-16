using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Connections.Models;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// Handler for getting pending connection requests for a user.
/// Returns all pending (incoming) connection requests with complete requester information.
/// </summary>
public class GetPendingConnectionRequestsQueryHandler : IRequestHandler<GetPendingConnectionRequestsQuery, IReadOnlyList<PendingConnectionRequestDto>>
{
    private readonly IRepository<Connection> _connectionRepository;

    public GetPendingConnectionRequestsQueryHandler(IRepository<Connection> connectionRepository)
    {
        _connectionRepository = connectionRepository;
    }

    public async Task<IReadOnlyList<PendingConnectionRequestDto>> Handle(
        GetPendingConnectionRequestsQuery request,
     CancellationToken cancellationToken)
    {
     // Get all connections where this user is the receiver and status is Pending
        // Navigation properties (Requester) are eagerly loaded by the ConnectionRepository
        var allConnections = await _connectionRepository.GetAllAsync();

        var pendingRequests = allConnections
       .Where(c => c.ReceiverId == request.UserId && c.Status == ConnectionStatus.Pending)
       .OrderByDescending(c => c.CreatedAt)
   .Select(c => new PendingConnectionRequestDto
   {
 ConnectionId = c.Id,
        RequesterId = c.RequesterId,
  RequesterName = GetFullName(c.Requester),
          RequesterEmail = c.Requester?.Email ?? string.Empty,
RequesterProfileImage = c.Requester?.ProfileImageUrl,
    RequesterHeadline = c.Requester?.Headline,
  RequestedAt = c.CreatedAt
            })
 .ToList()
        .AsReadOnly();

        return pendingRequests;
    }

    /// <summary>
    /// Gets the full name from a user, or returns "Unknown" if user is null.
    /// </summary>
    private static string GetFullName(User? user)
    {
 if (user == null)
    return "Unknown";

     var fullName = $"{user.FirstName} {user.LastName}".Trim();
  return string.IsNullOrEmpty(fullName) ? "Unknown" : fullName;
    }
}
