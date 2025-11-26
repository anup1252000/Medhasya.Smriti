using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Graph;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Connections.Commands;

/// <summary>
/// Handler for declining a connection request.
/// Updates connection status in database and graph.
/// </summary>
public class DeclineConnectionRequestCommandHandler : IRequestHandler<DeclineConnectionRequestCommand>
{
 private readonly IRepository<Connection> _connectionRepository;
    private readonly IGremlinGraphService _gremlinService;

    public DeclineConnectionRequestCommandHandler(
      IRepository<Connection> connectionRepository,
    IGremlinGraphService gremlinService)
    {
        _connectionRepository = connectionRepository;
 _gremlinService = gremlinService;
   }

    public async Task Handle(DeclineConnectionRequestCommand request, CancellationToken cancellationToken)
  {
        // Find connection
        var connection = await _connectionRepository.GetByIdAsync(request.ConnectionId);
        if (connection == null)
            throw new KeyNotFoundException($"Connection with ID {request.ConnectionId} not found");

   // Verify user is the receiver
        if (connection.ReceiverId != request.UserId)
            throw new UnauthorizedAccessException("Only the receiver can decline this connection request");

        // Verify status is pending
        if (connection.Status != ConnectionStatus.Pending)
     throw new InvalidOperationException($"Cannot decline connection with status {connection.Status}");

        // Update connection in database
        connection.Status = ConnectionStatus.Declined;
  connection.UpdatedAt = DateTime.UtcNow;
        await _connectionRepository.UpdateAsync(connection);

     // Update edge in Gremlin graph
     await _gremlinService.UpdateConnectionStatusAsync(
    connection.RequesterId,
            connection.ReceiverId,
  ConnectionStatus.Declined.ToString());
    }
}
