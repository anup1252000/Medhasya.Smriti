using Medhasya.Smriti.Application.Search.Models;

namespace Medhasya.Smriti.Application.Search.Filters;

/// <summary>
/// Filter criteria for advanced people search.
/// </summary>
public class PeopleSearchFilter
{
  /// <summary>Search term (name, email, headline).</summary>
    public string? SearchTerm { get; set; }

    /// <summary>Filter by location/city.</summary>
    public string? Location { get; set; }

    /// <summary>Filter by industry.</summary>
    public string? Industry { get; set; }

    /// <summary>Filter by company.</summary>
    public string? Company { get; set; }

    /// <summary>Filter by skills (any match).</summary>
    public List<string> Skills { get; set; } = new();

    /// <summary>Filter by experience level.</summary>
    public ExperienceLevel ExperienceLevel { get; set; } = ExperienceLevel.All;

    /// <summary>Filter by headline/title.</summary>
    public string? Headline { get; set; }

    /// <summary>Sort order for results.</summary>
    public SearchSortOrder SortBy { get; set; } = SearchSortOrder.Relevance;

    /// <summary>Page number (1-based).</summary>
    public int Page { get; set; } = 1;

    /// <summary>Results per page.</summary>
    public int PageSize { get; set; } = 20;

    /// <summary>Maximum page size (100).</summary>
    public static int MaxPageSize => 100;

    /// <summary>Validate filter parameters.</summary>
    public bool IsValid()
    {
        if (Page < 1) return false;
        if (PageSize < 1 || PageSize > MaxPageSize) return false;
        return true;
  }
}

/// <summary>
/// Filter criteria for advanced post search.
/// </summary>
public class PostSearchFilter
{
    /// <summary>Search term in post content.</summary>
    public string? SearchTerm { get; set; }

    /// <summary>Start date for date range filter.</summary>
    public DateTime? StartDate { get; set; }

    /// <summary>End date for date range filter.</summary>
    public DateTime? EndDate { get; set; }

    /// <summary>Minimum number of likes.</summary>
    public int MinLikes { get; set; } = 0;

    /// <summary>Minimum number of comments.</summary>
    public int MinComments { get; set; } = 0;

    /// <summary>Filter by content type.</summary>
    public PostContentType ContentType { get; set; } = PostContentType.All;

    /// <summary>Filter by hashtags (any match).</summary>
    public List<string> Hashtags { get; set; } = new();

    /// <summary>Filter by author ID.</summary>
    public Guid? AuthorId { get; set; }

    /// <summary>Sort order for results.</summary>
    public SearchSortOrder SortBy { get; set; } = SearchSortOrder.MostRecent;

    /// <summary>Page number (1-based).</summary>
    public int Page { get; set; } = 1;

    /// <summary>Results per page.</summary>
    public int PageSize { get; set; } = 20;

    /// <summary>Maximum page size (100).</summary>
    public static int MaxPageSize => 100;

    /// <summary>Validate filter parameters.</summary>
    public bool IsValid()
    {
     if (Page < 1) return false;
        if (PageSize < 1 || PageSize > MaxPageSize) return false;
        if (StartDate.HasValue && EndDate.HasValue && StartDate > EndDate) return false;
        if (MinLikes < 0 || MinComments < 0) return false;
        return true;
    }
}
