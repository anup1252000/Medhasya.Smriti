using MediatR;
using Medhasya.Smriti.Application.Connections.Models;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Graph;

namespace Medhasya.Smriti.Application.Connections.Queries;

/// <summary>
/// Handler for retrieving connection recommendations.
/// Uses Gremlin graph to find suggested connections based on mutual connections.
/// </summary>
public class GetRecommendedConnectionsQueryHandler : IRequestHandler<GetRecommendedConnectionsQuery, IReadOnlyList<ConnectionRecommendationDto>>
{
    private readonly IGremlinGraphService _gremlinService;

    public GetRecommendedConnectionsQueryHandler(IGremlinGraphService gremlinService)
    {
        _gremlinService = gremlinService;
    }

   public async Task<IReadOnlyList<ConnectionRecommendationDto>> Handle(GetRecommendedConnectionsQuery request, CancellationToken cancellationToken)
    {
   // Get connection suggestions from Gremlin graph
        var suggestions = await _gremlinService.GetConnectionSuggestionsAsync(request.UserId, request.Limit);

 // Map to DTOs
      var dtos = suggestions
            .Select(s => new ConnectionRecommendationDto
            {
    UserId = s.UserId,
        UserName = s.UserName,
           ProfileImageUrl = null, // Would be populated from user service
   Headline = null, // Would be populated from user service
         MutualConnectionCount = s.MutualConnectionCount,
MutualConnectionNames = s.MutualConnectionNames,
   ConfidenceScore = s.ConfidenceScore
            })
    .ToList()
        .AsReadOnly();

        return dtos;
    }
}
