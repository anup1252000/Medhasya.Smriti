using MessagePack;

namespace Medhasya.Smriti.Application.Search.Models;

/// <summary>
/// Paginated search result container.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class SearchResult<T>
{
    /// <summary>Search result items.</summary>
    public IReadOnlyList<T> Items { get; set; } = new List<T>().AsReadOnly();

    /// <summary>Total number of matching items.</summary>
    public int Total { get; set; }

    /// <summary>Current page number.</summary>
    public int Page { get; set; }

    /// <summary>Page size.</summary>
    public int PageSize { get; set; }

    /// <summary>Whether there are more results available.</summary>
    [IgnoreMember]
    public bool HasMore => Page * PageSize < Total;

    /// <summary>Total number of pages.</summary>
    [IgnoreMember]
    public int TotalPages => (Total + PageSize - 1) / PageSize;

    /// <summary>When the search was performed.</summary>
    public DateTime SearchedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// DTO for people search results.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class PeopleSearchResultDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Headline { get; set; }
    public string? Location { get; set; }
    public string? Company { get; set; }
    public string? Industry { get; set; }
    public string? ProfileImageUrl { get; set; }
    public int ConnectionCount { get; set; }
    public int FollowerCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for post search results.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class PostSearchResultDto
{
    public Guid Id { get; set; }
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? MediaUrl { get; set; }
    public int LikeCount { get; set; }
    public int CommentCount { get; set; }
    public int ShareCount { get; set; }
    public List<string> Hashtags { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Search suggestion DTO.
/// </summary>
[MessagePackObject(keyAsPropertyName: true)]
public class SearchSuggestionDto
{
    public string Term { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // "People", "Posts", "Hashtags"
    public int Count { get; set; }
}
