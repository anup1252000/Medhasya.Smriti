using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Medhasya.Smriti.Web.Models.Dtos;
using Medhasya.Smriti.Web.Services;
using System.Security.Claims;

namespace Medhasya.Smriti.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IFeedService _feedService;
    private readonly IApiClient _apiClient;

    public IEnumerable<PostDto> Posts { get; set; } = new List<PostDto>();
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public Guid CurrentUserId { get; set; }
    public UserDto? CurrentUser { get; set; }
    public bool IsAuthenticated { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;

    // Stats
    public int ConnectionCount { get; set; }
    public int PostCount { get; set; }
    public int NotificationCount { get; set; }

    public IndexModel(ILogger<IndexModel> logger, IFeedService feedService, IApiClient apiClient)
    {
        _logger = logger;
        _feedService = feedService;
        _apiClient = apiClient;
    }

    public async Task OnGetAsync(int page = 1)
    {
        try
        {
            CurrentPage = page;
            
            // Check if user is authenticated
            var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            
            if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
            {
                IsAuthenticated = true;
                CurrentUserId = userId;

                // Load user profile
                try
                {
                    CurrentUser = await _apiClient.GetUserAsync(userId);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Could not load user profile");
                }

                // Load feed from connections
                try
                {
                    Posts = await _feedService.GetFeedAsync(page, PageSize, userId);
                    _logger.LogInformation("Loaded {Count} posts for user {UserId}", Posts.Count(), userId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading feed");
                    ErrorMessage = "Could not load your feed. Please try again.";
                }
            }
            else
            {
                IsAuthenticated = false;
                _logger.LogInformation("User not authenticated, showing landing page");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in home page");
            ErrorMessage = "An error occurred. Please try again.";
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
}
