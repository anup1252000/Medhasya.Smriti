using Microsoft.AspNetCore.Mvc.RazorPages;
using Medhasya.Smriti.Web.Models.Dtos;
using Medhasya.Smriti.Web.Services;

namespace Medhasya.Smriti.Web.Pages.Connections;

public class ConnectionsIndexModel : PageModel
{
private readonly IApiClient _apiClient;
    private readonly ILogger<ConnectionsIndexModel> _logger;

    public List<ConnectionDto> Connections { get; set; }
    public List<UserDto> Recommended { get; set; }
    public string Status { get; set; } = "";
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalConnections { get; set; }
    public int TotalPages { get; set; }

    public ConnectionsIndexModel(IApiClient apiClient, ILogger<ConnectionsIndexModel> logger)
    {
      _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
  
    Connections = new List<ConnectionDto>();
        Recommended = new List<UserDto>();
    }

    public async Task OnGetAsync(string status = "", int page = 1)
    {
        try
      {
    _logger.LogInformation("Loading connections");
       Status = status;
    CurrentPage = page;

 // Get current user
      var currentUser = await _apiClient.GetCurrentUserAsync();

 // Get connections
        var connections = await _apiClient.GetUserConnectionsAsync(currentUser.Id);
  Connections = connections.ToList();
      TotalConnections = Connections.Count;

           // Filter by status if specified
      if (!string.IsNullOrEmpty(status))
            {
         Connections = Connections.Where(c => c.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
         }

         // Paginate
      Connections = Connections
    .Skip((page - 1) * PageSize)
   .Take(PageSize)
   .ToList();

 // Get recommended connections
  try
    {
           Recommended = (await _apiClient.GetRecommendedConnectionsAsync()).ToList();
          }
     catch
       {
            Recommended = new List<UserDto>();
 }

          TotalPages = (int)Math.Ceiling((double)TotalConnections / PageSize);

  _logger.LogInformation("Connections loaded: {Count}", TotalConnections);
        }
        catch (HttpRequestException ex)
        {
    _logger.LogError(ex, "Error loading connections");
        ModelState.AddModelError("", "Failed to load connections");
}
    }
}
