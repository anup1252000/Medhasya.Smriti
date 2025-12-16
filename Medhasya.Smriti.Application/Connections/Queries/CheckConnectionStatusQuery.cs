using MediatR;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// Query to check if two users are connected.
/// </summary>
public record CheckConnectionStatusQuery : IRequest<string?>
{
    /// <summary>
 /// First user ID.
    /// </summary>
    public Guid UserId1 { get; init; }

    /// <summary>
    /// Second user ID.
    /// </summary>
    public Guid UserId2 { get; init; }
}
