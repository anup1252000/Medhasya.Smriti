using MediatR;
using Medhasya.Smriti.Application.Connections.Models;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// Query to get a connection by ID.
/// </summary>
public record GetConnectionByIdQuery : IRequest<ConnectionDto?>
{
    /// <summary>
    /// The connection ID to retrieve.
    /// </summary>
    public Guid ConnectionId { get; init; }
}
