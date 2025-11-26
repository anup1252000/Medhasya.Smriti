using MediatR;
using Medhasya.Smriti.Application.Connections.Models;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// Query to get pending connection requests for a user.
/// </summary>
public record GetPendingConnectionRequestsQuery : IRequest<IReadOnlyList<PendingConnectionRequestDto>>
{
    /// <summary>
    /// The user ID to get pending requests for.
    /// </summary>
    public Guid UserId { get; init; }
}
