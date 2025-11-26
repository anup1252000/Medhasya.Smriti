using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Graph;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Application.Connections.Commands;

/// <summary>
/// Handler for sending a connection request.
/// Creates a connection in the database and adds edge to graph.
/// </summary>
public class SendConnectionRequestCommandHandler : IRequestHandler<SendConnectionRequestCommand, Guid>
{
    private readonly IRepository<Connection> _connectionRepository;
    private readonly IUserRepository _userRepository;
    private readonly IGremlinGraphService _gremlinService;

    public SendConnectionRequestCommandHandler(
 IRepository<Connection> connectionRepository,
        IUserRepository userRepository,
   IGremlinGraphService gremlinService)
    {
        _connectionRepository = connectionRepository;
        _userRepository = userRepository;
        _gremlinService = gremlinService;
    }

    public async Task<Guid> Handle(SendConnectionRequestCommand request, CancellationToken cancellationToken)
    {
        // Validate users exist
      var requester = await _userRepository.GetByIdAsync(request.RequesterId);
        if (requester == null)
   throw new KeyNotFoundException($"Requester with ID {request.RequesterId} not found");

 var receiver = await _userRepository.GetByIdAsync(request.ReceiverId);
        if (receiver == null)
            throw new KeyNotFoundException($"Receiver with ID {request.ReceiverId} not found");

        // Check if connection already exists
   var existingConnection = (await _connectionRepository.GetAllAsync())
    .FirstOrDefault(c => 
    (c.RequesterId == request.RequesterId && c.ReceiverId == request.ReceiverId) ||
                (c.RequesterId == request.ReceiverId && c.ReceiverId == request.RequesterId));

        if (existingConnection != null)
        throw new InvalidOperationException("Connection already exists between these users");

        // Create connection in database
    var connection = new Connection
        {
  Id = Guid.NewGuid(),
          RequesterId = request.RequesterId,
        ReceiverId = request.ReceiverId,
         Requester = requester,
            Receiver = receiver,
            Status = ConnectionStatus.Pending,
          CreatedAt = DateTime.UtcNow
        };

        await _connectionRepository.AddAsync(connection);

        // Add edge to Gremlin graph
        await _gremlinService.CreateConnectionAsync(
     request.RequesterId,
     request.ReceiverId,
            ConnectionStatus.Pending.ToString());

        return connection.Id;
    }
}
