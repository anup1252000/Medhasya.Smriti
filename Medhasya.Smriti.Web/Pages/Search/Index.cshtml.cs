using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Medhasya.Smriti.Web.Models.Dtos;
using Medhasya.Smriti.Web.Services;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Medhasya.Smriti.Web.Pages.Search;

[IgnoreAntiforgeryToken]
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

    /// <summary>
    /// POST handler - Send connection request
    /// </summary>
    public async Task<IActionResult> OnPostConnectAsync([FromBody] ConnectRequest? request)
    {
        try
        {
            _logger.LogInformation("OnPostConnectAsync called. Request: {Request}", 
                request == null ? "null" : $"TargetUserId={request.TargetUserId}");

            if (request == null || request.TargetUserId == Guid.Empty)
            {
                _logger.LogWarning("Invalid request received");
                return new JsonResult(new { success = false, message = "Invalid user ID" }) 
                { 
                    StatusCode = 400 
                };
            }

            // Get current user ID from claims
            var currentUserId = GetCurrentUserId();
            _logger.LogInformation("Current user: {CurrentUserId}, Target user: {TargetUserId}", 
                currentUserId, request.TargetUserId);

            if (currentUserId != Guid.Empty && currentUserId == request.TargetUserId)
            {
                return new JsonResult(new { success = false, message = "Cannot connect to yourself" }) 
                { 
                    StatusCode = 400 
                };
            }

            await _apiClient.SendConnectionRequestAsync(request.TargetUserId, currentUserId);

            _logger.LogInformation("Connection request sent successfully to: {UserId}", request.TargetUserId);
            
            return new JsonResult(new { success = true, message = "Connection request sent!" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending connection request");
            return new JsonResult(new { success = false, message = ex.Message }) 
            { 
                StatusCode = 500 
            };
        }
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return userId;
        }
        return Guid.Empty;
    }

    public class ConnectRequest
    {
        [JsonPropertyName("targetUserId")]
        public Guid TargetUserId { get; set; }
    }
}
