using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using Medhasya.Smriti.Api.Controllers;
using Medhasya.Smriti.Application.Search.Filters;
using Medhasya.Smriti.Application.Search.Models;
using Medhasya.Smriti.Application.Search.Queries;

namespace Medhasya.Smriti.Api.UnitTest;

public class SearchControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly SearchController _controller;

    public SearchControllerTests()
    {
     _mediatorMock = new Mock<IMediator>();
        _controller = new SearchController(_mediatorMock.Object);
    }

    [Fact]
    public async Task SearchPeople_WithValidFilter_ReturnsOkWithResults()
    {
      // Arrange
  var filter = new PeopleSearchFilter
  {
   SearchTerm = "John",
      Location = "New York",
           Page = 1,
PageSize = 20
        };

        var results = new List<PeopleSearchResultDto>
     {
      new() { Id = Guid.NewGuid(), FirstName = "John", LastName = "Doe", Location = "New York" }
        };

   var searchResult = new SearchResult<PeopleSearchResultDto>
        {
   Items = results.AsReadOnly(),
  Total = 1,
            Page = 1,
    PageSize = 20
 };

    _mediatorMock.Setup(m => m.Send(It.IsAny<AdvancedPeopleSearchQuery>(), default))
          .ReturnsAsync(searchResult);

    // Act
      var result = await _controller.SearchPeople(filter);

        // Assert
    var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
   public async Task SearchPosts_WithValidFilter_ReturnsOkWithResults()
    {
     // Arrange
     var filter = new PostSearchFilter
    {
 SearchTerm = "technology",
            Page = 1,
      PageSize = 20
  };

        var results = new List<PostSearchResultDto>
  {
  new() { Id = Guid.NewGuid(), AuthorName = "Jane", Content = "technology update" }
   };

        var searchResult = new SearchResult<PostSearchResultDto>
        {
          Items = results.AsReadOnly(),
      Total = 1,
   Page = 1,
      PageSize = 20
    };

    _mediatorMock.Setup(m => m.Send(It.IsAny<AdvancedPostSearchQuery>(), default))
     .ReturnsAsync(searchResult);

     // Act
    var result = await _controller.SearchPosts(filter);

     // Assert
   var okResult = Assert.IsType<OkObjectResult>(result.Result);
  Assert.NotNull(okResult.Value);
    }

  [Fact]
    public async Task GetSuggestions_WithSearchTerm_ReturnsOkWithSuggestions()
    {
        // Arrange
        var suggestions = new List<SearchSuggestionDto>
    {
        new() { Term = "John Doe", Category = "People", Count = 1 },
            new() { Term = "#technology", Category = "Hashtags", Count = 1 }
        };

    _mediatorMock.Setup(m => m.Send(It.IsAny<GetSearchSuggestionsQuery>(), default))
        .ReturnsAsync(suggestions.AsReadOnly());

        // Act
   var result = await _controller.GetSuggestions("john");

  // Assert
 var okResult = Assert.IsType<OkObjectResult>(result.Result);
     var returnedSuggestions = Assert.IsAssignableFrom<IReadOnlyList<SearchSuggestionDto>>(okResult.Value);
    Assert.NotEmpty(returnedSuggestions);
    }

 [Fact]
    public async Task GetTrending_WithLimit_ReturnsOkWithTrendingSearches()
    {
        // Arrange
    var trending = new List<SearchSuggestionDto>
   {
     new() { Term = "#career", Category = "Trending", Count = 150 },
    new() { Term = "#hiring", Category = "Trending", Count = 120 }
  };

   _mediatorMock.Setup(m => m.Send(It.IsAny<GetTrendingSearchesQuery>(), default))
          .ReturnsAsync(trending.AsReadOnly());

   // Act
  var result = await _controller.GetTrending(10);

  // Assert
       var okResult = Assert.IsType<OkObjectResult>(result.Result);
 var returnedTrending = Assert.IsAssignableFrom<IReadOnlyList<SearchSuggestionDto>>(okResult.Value);
    Assert.NotEmpty(returnedTrending);
    }

    [Fact]
    public async Task SearchPeople_WithInvalidFilter_ReturnsBadRequest()
    {
      // Arrange
  var filter = new PeopleSearchFilter { Page = -1 };  // Invalid page

        // Act
 var result = await _controller.SearchPeople(filter);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task SearchPosts_WithInvalidFilter_ReturnsBadRequest()
    {
        // Arrange
    var filter = new PostSearchFilter { PageSize = 200 };  // Exceeds max

        // Act
        var result = await _controller.SearchPosts(filter);

 // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
 }

    [Fact]
   public async Task SearchPeople_PassesCorrectFilterToMediator()
  {
// Arrange
        var filter = new PeopleSearchFilter
        {
         SearchTerm = "Alice",
            Location = "San Francisco",
     Page = 2,
   PageSize = 25
        };

   _mediatorMock.Setup(m => m.Send(It.IsAny<AdvancedPeopleSearchQuery>(), default))
         .ReturnsAsync(new SearchResult<PeopleSearchResultDto>());

        // Act
     await _controller.SearchPeople(filter);

        // Assert
 _mediatorMock.Verify(m => m.Send(
       It.Is<AdvancedPeopleSearchQuery>(q => 
        q.Filter.SearchTerm == "Alice" &&
 q.Filter.Location == "San Francisco" &&
         q.Filter.Page == 2 &&
    q.Filter.PageSize == 25),
            default), Times.Once);
  }
}
