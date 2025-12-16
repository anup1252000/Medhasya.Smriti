using MediatR;
using Medhasya.Smriti.Application.Repositories;
using Medhasya.Smriti.Application.Search.Filters;
using Medhasya.Smriti.Application.Search.Models;

namespace Medhasya.Smriti.Application.Search.Queries;

public class AdvancedPeopleSearchQueryHandler : IRequestHandler<AdvancedPeopleSearchQuery, SearchResult<PeopleSearchResultDto>>
{
    private readonly IUserRepository _userRepository;

    public AdvancedPeopleSearchQueryHandler(IUserRepository userRepository)
    {
    _userRepository = userRepository;
    }

  public async Task<SearchResult<PeopleSearchResultDto>> Handle(AdvancedPeopleSearchQuery request, CancellationToken cancellationToken)
    {
    if (!request.Filter.IsValid())
         throw new ArgumentException("Invalid search filter parameters");

 var (items, total) = await _userRepository.SearchPeopleAsync(request.Filter);

   var dtos = items.Select(u => new PeopleSearchResultDto
        {
      Id = u.Id,
  FirstName = u.FirstName,
    LastName = u.LastName,
  Email = u.Email,
Headline = u.Headline,
     Location = u.Location,
    Company = u.Experiences?.FirstOrDefault()?.CompanyName,
Industry = null,  // Industry not available in current model
   ProfileImageUrl = u.ProfileImageUrl,
  ConnectionCount = u.Connections?.Count ?? 0,
   FollowerCount = 0,  // Will be updated when Follow feature is fully integrated
  CreatedAt = u.CreatedAt
   }).ToList();

  return new SearchResult<PeopleSearchResultDto>
        {
        Items = dtos.AsReadOnly(),
  Total = total,
            Page = request.Filter.Page,
  PageSize = request.Filter.PageSize
        };
    }
}

public class AdvancedPostSearchQueryHandler : IRequestHandler<AdvancedPostSearchQuery, SearchResult<PostSearchResultDto>>
{
    private readonly IPostRepository _postRepository;

    public AdvancedPostSearchQueryHandler(IPostRepository postRepository)
    {
   _postRepository = postRepository;
    }

    public async Task<SearchResult<PostSearchResultDto>> Handle(AdvancedPostSearchQuery request, CancellationToken cancellationToken)
    {
if (!request.Filter.IsValid())
            throw new ArgumentException("Invalid search filter parameters");

        var (items, total) = await _postRepository.SearchPostsAsync(request.Filter);

var dtos = items.Select(p => new PostSearchResultDto
     {
 Id = p.Id,
      AuthorId = p.UserId,
      AuthorName = p.User?.FirstName + " " + p.User?.LastName,
            Content = p.Content,
 MediaUrl = p.MediaUrl,
 LikeCount = p.Likes?.Count ?? 0,
 CommentCount = p.Comments?.Count ?? 0,
    ShareCount = 0,  // Will be added when Share feature is implemented
      Hashtags = ExtractHashtags(p.Content),
     CreatedAt = p.CreatedAt
 }).ToList();

   return new SearchResult<PostSearchResultDto>
        {
    Items = dtos.AsReadOnly(),
      Total = total,
   Page = request.Filter.Page,
    PageSize = request.Filter.PageSize
};
    }

    private List<string> ExtractHashtags(string content)
    {
   if (string.IsNullOrEmpty(content))
   return new();

      var hashtags = System.Text.RegularExpressions.Regex.Matches(content, @"#\w+")
            .Cast<System.Text.RegularExpressions.Match>()
       .Select(m => m.Value)
    .Distinct()
       .ToList();

        return hashtags;
    }
}

public class GetSearchSuggestionsQueryHandler : IRequestHandler<GetSearchSuggestionsQuery, IReadOnlyList<SearchSuggestionDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPostRepository _postRepository;

    public GetSearchSuggestionsQueryHandler(IUserRepository userRepository, IPostRepository postRepository)
    {
     _userRepository = userRepository;
  _postRepository = postRepository;
    }

    public async Task<IReadOnlyList<SearchSuggestionDto>> Handle(GetSearchSuggestionsQuery request, CancellationToken cancellationToken)
    {
     if (string.IsNullOrWhiteSpace(request.SearchTerm))
   return new List<SearchSuggestionDto>().AsReadOnly();

    var suggestions = new List<SearchSuggestionDto>();

  // People suggestions
        var peopleSuggestions = await _userRepository.GetSearchSuggestionsAsync(request.SearchTerm, request.MaxResults);
     suggestions.AddRange(peopleSuggestions.Select(p => new SearchSuggestionDto
        {
         Term = $"{p.FirstName} {p.LastName}",
     Category = "People",
    Count = 1
        }));

        // Hashtag suggestions
        var hashtagSuggestions = await _postRepository.GetHashtagSuggestionsAsync(request.SearchTerm, request.MaxResults);
   suggestions.AddRange(hashtagSuggestions.Select(h => new SearchSuggestionDto
        {
        Term = h,
    Category = "Hashtags",
       Count = 1
   }));

        return suggestions.AsReadOnly();
    }
}

public class GetTrendingSearchesQueryHandler : IRequestHandler<GetTrendingSearchesQuery, IReadOnlyList<SearchSuggestionDto>>
{
    private readonly IPostRepository _postRepository;

    public GetTrendingSearchesQueryHandler(IPostRepository postRepository)
    {
_postRepository = postRepository;
  }

    public async Task<IReadOnlyList<SearchSuggestionDto>> Handle(GetTrendingSearchesQuery request, CancellationToken cancellationToken)
  {
    var trending = await _postRepository.GetTrendingHashtagsAsync(request.Limit);

        var results = trending.Select(t => new SearchSuggestionDto
    {
        Term = t.Item1,
    Category = "Trending",
            Count = t.Item2
        }).ToList();

        return results.AsReadOnly();
    }
}
