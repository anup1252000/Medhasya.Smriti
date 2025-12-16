using MediatR;

namespace Medhasya.Smriti.Application.Connections.Commands;

/// <summary>
/// Command to decline a pending connection request.
/// </summary>
public record DeclineConnectionRequestCommand : IRequest
{
    /// <summary>
    /// The connection request ID to decline.
    /// </summary>
    public Guid ConnectionId { get; init; }

    /// <summary>
 /// The user ID declining the request.
    /// </summary>
    public Guid UserId { get; init; }
}
