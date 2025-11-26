using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Graph;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Connections.Commands;

/// <summary>
/// Handler for removing a connection.
/// Deletes connection from database and removes edge from graph.
/// </summary>
public class RemoveConnectionCommandHandler : IRequestHandler<RemoveConnectionCommand>
{
    private readonly IRepository<Connection> _connectionRepository;
    private readonly IGremlinGraphService _gremlinService;

    public RemoveConnectionCommandHandler(
    IRepository<Connection> connectionRepository,
        IGremlinGraphService gremlinService)
    {
_connectionRepository = connectionRepository;
        _gremlinService = gremlinService;
    }

    public async Task Handle(RemoveConnectionCommand request, CancellationToken cancellationToken)
    {
        // Find connection
      var connection = await _connectionRepository.GetByIdAsync(request.ConnectionId);
     if (connection == null)
   throw new KeyNotFoundException($"Connection with ID {request.ConnectionId} not found");

  // Verify user is either requester or receiver
        if (connection.RequesterId != request.UserId && connection.ReceiverId != request.UserId)
            throw new UnauthorizedAccessException("Only participants in the connection can remove it");

    // Delete connection from database
        await _connectionRepository.DeleteAsync(connection);

   // Remove edge from Gremlin graph
        await _gremlinService.RemoveConnectionAsync(
  connection.RequesterId,
        connection.ReceiverId);
    }
}
