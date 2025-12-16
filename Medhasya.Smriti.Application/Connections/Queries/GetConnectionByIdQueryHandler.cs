using MediatR;
using Medhasya.Smriti.Application.Connections.Models;
using Medhasya.Smriti.Application.Repositories;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// Handler for getting a connection by ID.
/// Loads requester information.
/// </summary>
public class GetConnectionByIdQueryHandler : IRequestHandler<GetConnectionByIdQuery, ConnectionDto?>
{
    private readonly IRepository<Domain.Entities.Connection> _connectionRepository;

    public GetConnectionByIdQueryHandler(IRepository<Domain.Entities.Connection> connectionRepository)
    {
        _connectionRepository = connectionRepository;
    }

    public async Task<ConnectionDto?> Handle(GetConnectionByIdQuery request, CancellationToken cancellationToken)
    {
        var connection = await _connectionRepository.GetByIdAsync(request.ConnectionId);

        if (connection == null)
            return null;

        var dto = new ConnectionDto
        {
            Id = connection.Id,
            RequesterId = connection.RequesterId,
            RequesterName = GetUserFullName(connection.Requester),
            ReceiverId = connection.ReceiverId,
            ReceiverName = GetUserFullName(connection.Receiver),
            Status = connection.Status.ToString(),
            ConnectedAt = connection.CreatedAt,
            UpdatedAt = connection.UpdatedAt
        };

        return dto;
    }

    /// <summary>
    /// Gets user full name or returns "Unknown".
    /// </summary>
    private static string GetUserFullName(Domain.Entities.User? user)
    {
        if (user == null)
            return "Unknown";

        var fullName = $"{user.FirstName} {user.LastName}".Trim();
        return string.IsNullOrEmpty(fullName) ? "Unknown" : fullName;
    }
}
