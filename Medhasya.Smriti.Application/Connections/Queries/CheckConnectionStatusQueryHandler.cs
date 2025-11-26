using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Graph;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// Handler for checking connection status between two users.
/// </summary>
public class CheckConnectionStatusQueryHandler : IRequestHandler<CheckConnectionStatusQuery, string?>
{
    private readonly IRepository<Connection> _connectionRepository;
    private readonly IGremlinGraphService _gremlinService;

    public CheckConnectionStatusQueryHandler(
        IRepository<Connection> connectionRepository,
        IGremlinGraphService gremlinService)
    {
        _connectionRepository = connectionRepository;
        _gremlinService = gremlinService;
    }

    public async Task<string?> Handle(CheckConnectionStatusQuery request, CancellationToken cancellationToken)
    {
        // Get all connections
        var allConnections = await _connectionRepository.GetAllAsync();

    // Find connection between the two users
        var connection = allConnections
            .FirstOrDefault(c =>
      (c.RequesterId == request.UserId1 && c.ReceiverId == request.UserId2) ||
            (c.RequesterId == request.UserId2 && c.ReceiverId == request.UserId1));

      return connection?.Status.ToString();
   }
}
