using MediatR;
using Medhasya.Smriti.Application.Connections.Models;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// Query to get all connections for a user.
/// </summary>
public record GetUserConnectionsQuery : IRequest<IReadOnlyList<ConnectionDto>>
{
    /// <summary>
    /// The user ID to get connections for.
    /// </summary>
public Guid UserId { get; init; }

    /// <summary>
    /// Optional: filter by connection status.
    /// </summary>
    public string? Status { get; init; }
}
