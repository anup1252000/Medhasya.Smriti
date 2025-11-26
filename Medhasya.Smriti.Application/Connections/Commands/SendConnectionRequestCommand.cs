using MediatR;

namespace Medhasya.Smriti.Application.Connections.Commands;

/// <summary>
/// Command to send a connection request to another user.
/// </summary>
public record SendConnectionRequestCommand : IRequest<Guid>
{
    /// <summary>
    /// The user ID sending the connection request.
    /// </summary>
    public Guid RequesterId { get; init; }

    /// <summary>
    /// The user ID to send the connection request to.
    /// </summary>
    public Guid ReceiverId { get; init; }
}
