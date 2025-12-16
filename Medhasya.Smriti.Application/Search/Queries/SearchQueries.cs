using MediatR;
using Medhasya.Smriti.Application.Search.Filters;
using Medhasya.Smriti.Application.Search.Models;

namespace Medhasya.Smriti.Application.Search.Queries;

public class AdvancedPeopleSearchQuery : IRequest<SearchResult<PeopleSearchResultDto>>
{
    public PeopleSearchFilter Filter { get; set; } = new();
}

public class AdvancedPostSearchQuery : IRequest<SearchResult<PostSearchResultDto>>
{
    public PostSearchFilter Filter { get; set; } = new();
}

public class GetSearchSuggestionsQuery : IRequest<IReadOnlyList<SearchSuggestionDto>>
{
    public string SearchTerm { get; set; } = string.Empty;
    public int MaxResults { get; set; } = 10;
}

public class GetTrendingSearchesQuery : IRequest<IReadOnlyList<SearchSuggestionDto>>
{
    public int Limit { get; set; } = 10;
}
