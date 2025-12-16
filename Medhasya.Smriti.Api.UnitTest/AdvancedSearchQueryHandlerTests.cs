using Moq;
using Xunit;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Search.Filters;
using Medhasya.Smriti.Application.Search.Models;
using Medhasya.Smriti.Application.Search.Queries;
using Medhasya.Smriti.Domain.Entities;

namespace Medhasya.Smriti.Api.UnitTest;

public class AdvancedSearchQueryHandlerTests
{
   private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IPostRepository> _postRepositoryMock;
  private readonly AdvancedPeopleSearchQueryHandler _peopleSearchHandler;
    private readonly AdvancedPostSearchQueryHandler _postSearchHandler;
    private readonly GetSearchSuggestionsQueryHandler _suggestionsHandler;

public AdvancedSearchQueryHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
   _postRepositoryMock = new Mock<IPostRepository>();
        _peopleSearchHandler = new AdvancedPeopleSearchQueryHandler(_userRepositoryMock.Object);
   _postSearchHandler = new AdvancedPostSearchQueryHandler(_postRepositoryMock.Object);
     _suggestionsHandler = new GetSearchSuggestionsQueryHandler(_userRepositoryMock.Object, _postRepositoryMock.Object);
    }

    [Fact]
   public async Task SearchPeople_WithValidFilter_ReturnsSearchResult()
    {
// Arrange
     var filter = new PeopleSearchFilter { SearchTerm = "John", Page = 1, PageSize = 20 };
  var query = new AdvancedPeopleSearchQuery { Filter = filter };

        var users = new List<User>
  {
     new() 
    {
          Id = Guid.NewGuid(),
         FirstName = "John",
    LastName = "Doe",
    Email = "john@test.com",
       Location = "New York"
      }
        };

     _userRepositoryMock.Setup(r => r.SearchPeopleAsync(It.IsAny<PeopleSearchFilter>()))
    .ReturnsAsync((users.AsReadOnly(), 1));

   // Act
        var result = await _peopleSearchHandler.Handle(query, CancellationToken.None);

     // Assert
  Assert.NotNull(result);
   Assert.Single(result.Items);
        Assert.Equal("John", result.Items.First().FirstName);
     Assert.Equal(1, result.Total);
  }

 [Fact]
    public async Task SearchPosts_WithValidFilter_ReturnsSearchResult()
    {
  // Arrange
      var filter = new PostSearchFilter { SearchTerm = "technology", Page = 1, PageSize = 20 };
  var query = new AdvancedPostSearchQuery { Filter = filter };

   var posts = new List<Post>
      {
new()
     {
  Id = Guid.NewGuid(),
     Content = "Technology update",
    UserId = Guid.NewGuid(),
    User = new User { FirstName = "Jane", LastName = "Smith", Email = "jane@test.com", Headline = "CEO" }
 }
      };

      _postRepositoryMock.Setup(r => r.SearchPostsAsync(It.IsAny<PostSearchFilter>()))
      .ReturnsAsync((posts.AsReadOnly(), 1));

   // Act
      var result = await _postSearchHandler.Handle(query, CancellationToken.None);

   // Assert
    Assert.NotNull(result);
        Assert.Single(result.Items);
     Assert.Equal("Technology update", result.Items.First().Content);
  Assert.Equal(1, result.Total);
  }

    [Fact]
   public async Task SearchPeople_WithInvalidFilter_ThrowsException()
    {
      // Arrange
        var filter = new PeopleSearchFilter { Page = -1 };  // Invalid
       var query = new AdvancedPeopleSearchQuery { Filter = filter };

   // Act & Assert
       await Assert.ThrowsAsync<ArgumentException>(() =>
       _peopleSearchHandler.Handle(query, CancellationToken.None));
   }

    [Fact]
    public async Task GetSuggestions_WithSearchTerm_ReturnsSuggestions()
   {
        // Arrange
      var query = new GetSearchSuggestionsQuery { SearchTerm = "john", MaxResults = 10 };

        var users = new List<User>
       {
  new() { FirstName = "John", LastName = "Doe" },
    new() { FirstName = "Johnny", LastName = "Smith" }
        };

      _userRepositoryMock.Setup(r => r.GetSearchSuggestionsAsync("john", 10))
    .ReturnsAsync(users.AsReadOnly());

       _postRepositoryMock.Setup(r => r.GetHashtagSuggestionsAsync("john", 10))
            .ReturnsAsync(new List<string> { "#johntech" }.AsReadOnly());

        // Act
     var result = await _suggestionsHandler.Handle(query, CancellationToken.None);

    // Assert
      Assert.NotEmpty(result);
      Assert.Contains(result, s => s.Category == "People");
  }

    [Fact]
  public async Task GetSuggestions_WithEmptySearchTerm_ReturnsEmpty()
    {
        // Arrange
        var query = new GetSearchSuggestionsQuery { SearchTerm = "" };

     // Act
       var result = await _suggestionsHandler.Handle(query, CancellationToken.None);

        // Assert
 Assert.Empty(result);
    }

[Fact]
    public async Task SearchPeople_WithMultipleFilters_AppliesAllFilters()
    {
        // Arrange
        var filter = new PeopleSearchFilter
        {
    SearchTerm = "John",
      Location = "New York",
        Company = "Tech Corp",
         Industry = "Technology",
             Page = 1,
        PageSize = 20
        };
        var query = new AdvancedPeopleSearchQuery { Filter = filter };

     _userRepositoryMock.Setup(r => r.SearchPeopleAsync(It.IsAny<PeopleSearchFilter>()))
          .ReturnsAsync((new List<User>().AsReadOnly(), 0));

        // Act
       await _peopleSearchHandler.Handle(query, CancellationToken.None);

      // Assert
        _userRepositoryMock.Verify(r => r.SearchPeopleAsync(
      It.Is<PeopleSearchFilter>(f =>
  f.SearchTerm == "John" &&
  f.Location == "New York" &&
      f.Company == "Tech Corp" &&
         f.Industry == "Technology")),
     Times.Once);
    }

    [Fact]
  public async Task SearchPosts_WithDateRangeFilter_FiltersCorrectly()
   {
        // Arrange
   var startDate = DateTime.UtcNow.AddDays(-7);
      var endDate = DateTime.UtcNow;
       var filter = new PostSearchFilter
      {
  StartDate = startDate,
   EndDate = endDate,
      Page = 1,
         PageSize = 20
   };
  var query = new AdvancedPostSearchQuery { Filter = filter };

  _postRepositoryMock.Setup(r => r.SearchPostsAsync(It.IsAny<PostSearchFilter>()))
           .ReturnsAsync((new List<Post>().AsReadOnly(), 0));

      // Act
       await _postSearchHandler.Handle(query, CancellationToken.None);

       // Assert
   _postRepositoryMock.Verify(r => r.SearchPostsAsync(
    It.Is<PostSearchFilter>(f =>
 f.StartDate == startDate &&
       f.EndDate == endDate)),
      Times.Once);
    }
}
