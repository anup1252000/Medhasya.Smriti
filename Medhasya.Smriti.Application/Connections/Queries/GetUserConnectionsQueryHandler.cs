using MediatR;
using Medhasya.Smriti.Application.Connections.Models;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// Handler for retrieving user connections.
/// Gets all connections for a user with optional status filter.
/// </summary>
public class GetUserConnectionsQueryHandler : IRequestHandler<GetUserConnectionsQuery, IReadOnlyList<ConnectionDto>>
{
    private readonly IRepository<Connection> _connectionRepository;

    public GetUserConnectionsQueryHandler(
        IRepository<Connection> connectionRepository)
    {
      _connectionRepository = connectionRepository;
    }

    public async Task<IReadOnlyList<ConnectionDto>> Handle(
    GetUserConnectionsQuery request, 
        CancellationToken cancellationToken)
    {
    // Get all connections - Requester is eagerly loaded
        var allConnections = await _connectionRepository.GetAllAsync();
        
     // Filter by user and status
    var userConnections = allConnections
           .Where(c => c.RequesterId == request.UserId || c.ReceiverId == request.UserId)
            .ToList();

        if (!string.IsNullOrEmpty(request.Status))
        {
     userConnections = userConnections
        .Where(c => c.Status.ToString() == request.Status)
          .ToList();
      }

        return MapToConnectionDtos(userConnections);
    }

    /// <summary>
    /// Maps connection entities to DTOs with proper user information.
    /// </summary>
    private static IReadOnlyList<ConnectionDto> MapToConnectionDtos(
  IEnumerable<Connection> connections)
    {
        return connections
    .Select(c => new ConnectionDto
 {
             Id = c.Id,
         RequesterId = c.RequesterId,
   RequesterName = GetUserFullName(c.Requester),
          RequesterProfileImage = c.Requester?.ProfileImageUrl,
        ReceiverId = c.ReceiverId,
ReceiverName = GetUserFullName(c.Receiver), // May be null if not eager loaded
 ReceiverProfileImage = c.Receiver?.ProfileImageUrl,
      Status = c.Status.ToString(),
      ConnectedAt = c.CreatedAt,
    UpdatedAt = c.UpdatedAt
})
            .ToList()
     .AsReadOnly();
    }

    /// <summary>
    /// Gets user full name or returns "Unknown".
    /// </summary>
  private static string GetUserFullName(User? user)
    {
  if (user == null)
         return "Unknown";

        var fullName = $"{user.FirstName} {user.LastName}".Trim();
      return string.IsNullOrEmpty(fullName) ? "Unknown" : fullName;
 }
}
