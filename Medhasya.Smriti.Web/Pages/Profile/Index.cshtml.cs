using Microsoft.AspNetCore.Mvc.RazorPages;
using Medhasya.Smriti.Web.Models.Dtos;
using Medhasya.Smriti.Web.Services;

namespace Medhasya.Smriti.Web.Pages.Profile;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IApiClient _apiClient;

    public new UserDto User { get; set; }
    public List<string> Skills { get; set; }
    public List<ExperienceDto> Experiences { get; set; }
    public List<EducationDto> Education { get; set; }
    public List<UserDto> RecentConnections { get; set; }

    public IndexModel(ILogger<IndexModel> logger, IApiClient apiClient)
    {
     _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    public async Task OnGetAsync(Guid? id)
  {
     try
        {
  _logger.LogInformation("Loading profile for user: {UserId}", id);

          // Get user profile
     if (id.HasValue)
            {
         User = await _apiClient.GetUserAsync(id.Value);
         }
  else
            {
        User = await _apiClient.GetCurrentUserAsync();
         }

            // Handle case when user is not found
            if (User == null)
            {
                _logger.LogWarning("User not found for id: {UserId}", id);
                ModelState.AddModelError("", "User profile not found. Please provide a valid user ID.");
                RecentConnections = new List<UserDto>();
                Skills = new List<string>();
                Experiences = new List<ExperienceDto>();
                Education = new List<EducationDto>();
                return;
            }

            // Get recent connections
     RecentConnections = (await _apiClient.GetUserConnectionsAsync(User.Id))
    .Select(c => c.ConnectedUser)
   .Take(5)
        .ToList();

         // Initialize collections
            Skills = new List<string>();
          Experiences = new List<ExperienceDto>();
            Education = new List<EducationDto>();

     _logger.LogInformation("Profile loaded successfully");
    }
        catch (HttpRequestException ex)
        {
        _logger.LogError(ex, "Error loading profile");
  ModelState.AddModelError("", "Failed to load profile");
 }
    }
}

public class ExperienceDto
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Company { get; set; }
    public string Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class EducationDto
{
    public Guid Id { get; set; }
    public string School { get; set; }
    public string FieldOfStudy { get; set; }
    public int GraduationYear { get; set; }
}
