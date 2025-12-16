using MediatR;

namespace Medhasya.Smriti.Application.Connections.Commands;

/// <summary>
/// Command to accept a pending connection request.
/// </summary>
public record AcceptConnectionRequestCommand : IRequest
{
    /// <summary>
    /// The connection request ID to accept.
    /// </summary>
    public Guid ConnectionId { get; init; }

    /// <summary>
    /// The user ID accepting the request.
    /// </summary>
    public Guid UserId { get; init; }
}
