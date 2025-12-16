using MediatR;

namespace Medhasya.Smriti.Application.Connections.Commands;

/// <summary>
/// Command to remove a connection with another user.
/// </summary>
public record RemoveConnectionCommand : IRequest
{
    /// <summary>
    /// The connection ID to remove.
    /// </summary>
    public Guid ConnectionId { get; init; }

    /// <summary>
    /// The user ID removing the connection.
    /// </summary>
    public Guid UserId { get; init; }
}
