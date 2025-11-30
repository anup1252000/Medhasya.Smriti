using MessagePack;

namespace Medhasya.Smriti.Application.Search.Models;

/// <summary>
/// Paginated search result container.
/// </summary>
[MessagePackObject]
public class SearchResult<T>
{
    /// <summary>Search result items.</summary>
    [Key(0)]
    public IReadOnlyList<T> Items { get; set; } = new List<T>().AsReadOnly();

    /// <summary>Total number of matching items.</summary>
    [Key(1)]
    public int Total { get; set; }

    /// <summary>Current page number.</summary>
    [Key(2)]
    public int Page { get; set; }

    /// <summary>Page size.</summary>
    [Key(3)]
    public int PageSize { get; set; }

    /// <summary>Whether there are more results available.</summary>
    [IgnoreMember]
    public bool HasMore => Page * PageSize < Total;

    /// <summary>Total number of pages.</summary>
    [IgnoreMember]
    public int TotalPages => (Total + PageSize - 1) / PageSize;

    /// <summary>When the search was performed.</summary>
    [Key(4)]
    public DateTime SearchedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// DTO for people search results.
/// </summary>
[MessagePackObject]
public class PeopleSearchResultDto
{
    [Key(0)]
    public Guid Id { get; set; }
    
    [Key(1)]
    public string FirstName { get; set; } = string.Empty;
    
    [Key(2)]
    public string LastName { get; set; } = string.Empty;
    
    [Key(3)]
    public string? Email { get; set; }
    
    [Key(4)]
    public string? Headline { get; set; }
    
    [Key(5)]
    public string? Location { get; set; }
    
    [Key(6)]
    public string? Company { get; set; }
    
    [Key(7)]
    public string? Industry { get; set; }
  
    [Key(8)]
    public string? ProfileImageUrl { get; set; }
    
    [Key(9)]
    public int ConnectionCount { get; set; }
    
    [Key(10)]
    public int FollowerCount { get; set; }
    
    [Key(11)]
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for post search results.
/// </summary>
[MessagePackObject]
public class PostSearchResultDto
{
    [Key(0)]
    public Guid Id { get; set; }
    
    [Key(1)]
    public Guid AuthorId { get; set; }
    
    [Key(2)]
    public string AuthorName { get; set; } = string.Empty;
    
    [Key(3)]
    public string Content { get; set; } = string.Empty;
    
    [Key(4)]
    public string? MediaUrl { get; set; }
    
    [Key(5)]
    public int LikeCount { get; set; }
    
    [Key(6)]
    public int CommentCount { get; set; }
    
    [Key(7)]
    public int ShareCount { get; set; }
    
    [Key(8)]
    public List<string> Hashtags { get; set; } = new();
  
    [Key(9)]
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Search suggestion DTO.
/// </summary>
[MessagePackObject]
public class SearchSuggestionDto
{
    [Key(0)]
    public string Term { get; set; } = string.Empty;
 
    [Key(1)]
    public string Category { get; set; } = string.Empty; // "People", "Posts", "Hashtags"
    
    [Key(2)]
    public int Count { get; set; }
}
