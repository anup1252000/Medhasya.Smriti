using Microsoft.AspNetCore.Mvc.RazorPages;
using Medhasya.Smriti.Web.Models.Dtos;
using Medhasya.Smriti.Web.Services;

namespace Medhasya.Smriti.Web.Pages.Search;

public class SearchIndexModel : PageModel
{
    private readonly IApiClient _apiClient;
    private readonly ILogger<SearchIndexModel> _logger;

    public string Query { get; set; }
    public string SearchType { get; set; } = "";
    public string SortBy { get; set; } = "relevance";
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 20;
  public int TotalResults { get; set; }
    public int TotalPages { get; set; }
    
    public List<UserDto> UserResults { get; set; }
    public List<PostDto> PostResults { get; set; }
    public List<string> TrendingTags { get; set; }

    public SearchIndexModel(IApiClient apiClient, ILogger<SearchIndexModel> logger)
    {
  _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
   
        UserResults = new List<UserDto>();
        PostResults = new List<PostDto>();
        TrendingTags = new List<string>();
    }

    public async Task OnGetAsync(string query, string type = "", string sortBy = "relevance", int page = 1)
    {
     try
        {
     Query = query;
  SearchType = type;
            SortBy = sortBy;
  CurrentPage = page;

            // Get trending tags
            try
            {
         TrendingTags = (await _apiClient.GetTrendingHashtagsAsync()).ToList();
            }
      catch
            {
             TrendingTags = new List<string>();
    }

            if (string.IsNullOrEmpty(query))
         return;

_logger.LogInformation("Searching for: {Query}", query);

     // Perform search based on type
         if (string.IsNullOrEmpty(type) || type == "users")
    {
         try
            {
            UserResults = (await _apiClient.SearchUsersAsync(query, page, PageSize)).ToList();
      }
          catch (Exception ex)
    {
      _logger.LogError(ex, "Error searching users");
          UserResults = new List<UserDto>();
           }
    }

            if (string.IsNullOrEmpty(type) || type == "posts")
         {
    try
            {
             var results = await _apiClient.SearchAsync(query, null, page, PageSize);
             PostResults = results.Posts.ToList();
     }
        catch (Exception ex)
   {
                _logger.LogError(ex, "Error searching posts");
    PostResults = new List<PostDto>();
         }
            }

         TotalResults = UserResults.Count + PostResults.Count;
            TotalPages = (int)Math.Ceiling((double)TotalResults / PageSize);

            _logger.LogInformation("Search complete: {Count} results", TotalResults);
        }
        catch (Exception ex)
        {
 _logger.LogError(ex, "Error during search");
  ModelState.AddModelError("", "An error occurred while searching");
        }
    }
}
