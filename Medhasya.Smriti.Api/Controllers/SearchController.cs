using MediatR;
using Microsoft.AspNetCore.Mvc;
using Medhasya.Smriti.Application.Search.Filters;
using Medhasya.Smriti.Application.Search.Models;
using Medhasya.Smriti.Application.Search.Queries;

namespace Medhasya.Smriti.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly IMediator _mediator;

    public SearchController(IMediator mediator)
    {
      _mediator = mediator;
    }

    /// <summary>
    /// Advanced search for people.
    /// </summary>
    [HttpPost("people")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(SearchResult<PeopleSearchResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SearchResult<PeopleSearchResultDto>>> SearchPeople([FromBody] PeopleSearchFilter filter)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

      if (!filter.IsValid())
  return BadRequest("Invalid search parameters");

        var query = new AdvancedPeopleSearchQuery { Filter = filter };
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Advanced search for posts.
    /// </summary>
    [HttpPost("posts")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(SearchResult<PostSearchResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SearchResult<PostSearchResultDto>>> SearchPosts([FromBody] PostSearchFilter filter)
    {
     if (!ModelState.IsValid)
    return BadRequest(ModelState);

        if (!filter.IsValid())
          return BadRequest("Invalid search parameters");

   var query = new AdvancedPostSearchQuery { Filter = filter };
var result = await _mediator.Send(query);
      return Ok(result);
    }

    /// <summary>
    /// Get search suggestions based on search term.
 /// </summary>
    [HttpGet("suggestions")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(IReadOnlyList<SearchSuggestionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SearchSuggestionDto>>> GetSuggestions(
 [FromQuery] string searchTerm = "",
   [FromQuery] int maxResults = 10)
    {
        var query = new GetSearchSuggestionsQuery
        {
 SearchTerm = searchTerm,
   MaxResults = maxResults
  };

        var suggestions = await _mediator.Send(query);
      return Ok(suggestions);
    }

    /// <summary>
    /// Get trending searches.
    /// </summary>
    [HttpGet("trending")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(IReadOnlyList<SearchSuggestionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SearchSuggestionDto>>> GetTrending(
        [FromQuery] int limit = 10)
    {
        var query = new GetTrendingSearchesQuery { Limit = limit };
        var trending = await _mediator.Send(query);
        return Ok(trending);
    }
}
