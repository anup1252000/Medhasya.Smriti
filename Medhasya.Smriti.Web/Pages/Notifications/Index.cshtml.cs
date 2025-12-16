using Microsoft.AspNetCore.Mvc.RazorPages;
using Medhasya.Smriti.Web.Models.Dtos;
using Medhasya.Smriti.Web.Services;

namespace Medhasya.Smriti.Web.Pages.Notifications;

public class NotificationsIndexModel : PageModel
{
    private readonly IApiClient _apiClient;
    private readonly ILogger<NotificationsIndexModel> _logger;

    public List<NotificationDto> Notifications { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 20;
  public int TotalNotifications { get; set; }
    public int TotalPages { get; set; }
    public int UnreadCount { get; set; }

    public NotificationsIndexModel(IApiClient apiClient, ILogger<NotificationsIndexModel> logger)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        Notifications = new List<NotificationDto>();
    }

    public async Task OnGetAsync(int page = 1)
    {
    try
        {
        _logger.LogInformation("Loading notifications for page {Page}", page);
        CurrentPage = page;

   // Get notifications
    var notifications = await _apiClient.GetNotificationsAsync(page, PageSize);
  Notifications = notifications.ToList();
            TotalNotifications = Notifications.Count;

  // Get unread count
            try
   {
 UnreadCount = await _apiClient.GetUnreadCountAsync();
  }
            catch
        {
         UnreadCount = 0;
       }

            TotalPages = (int)Math.Ceiling((double)TotalNotifications / PageSize);

   _logger.LogInformation("Notifications loaded: {Count}", TotalNotifications);
        }
     catch (HttpRequestException ex)
  {
          _logger.LogError(ex, "Error loading notifications");
            ModelState.AddModelError("", "Failed to load notifications");
        }
    }
}
