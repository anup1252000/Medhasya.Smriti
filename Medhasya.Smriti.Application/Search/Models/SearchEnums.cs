namespace Medhasya.Smriti.Application.Search.Models;

/// <summary>
/// Experience level enumeration for filtering search results.
/// </summary>
public enum ExperienceLevel
{
    All = 0,
    Entry = 1,
    Junior = 2,
    Mid = 3,
    Senior = 4,
    Lead = 5,
    Executive = 6
}

/// <summary>
/// Post content type enumeration for filtering.
/// </summary>
public enum PostContentType
{
    All = 0,
    Text = 1,
    Image = 2,
    Video = 3,
    Link = 4,
    Document = 5
}

/// <summary>
/// Sort order enumeration for search results.
/// </summary>
public enum SearchSortOrder
{
    Relevance = 0,
    MostRecent = 1,
    MostEngaged = 2,
    MostLiked = 3,
    MostCommented = 4,
  Alphabetical = 5
}
