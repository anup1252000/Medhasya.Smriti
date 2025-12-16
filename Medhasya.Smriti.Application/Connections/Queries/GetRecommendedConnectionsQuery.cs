using MediatR;
using Medhasya.Smriti.Application.Connections.Models;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// Query to get second-degree connections (friends of friends).
/// </summary>
public record GetRecommendedConnectionsQuery : IRequest<IReadOnlyList<ConnectionRecommendationDto>>
{
    /// <summary>
    /// The user ID to get recommendations for.
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    /// Maximum number of recommendations to return.
    /// </summary>
  public int Limit { get; init; } = 10;
}
