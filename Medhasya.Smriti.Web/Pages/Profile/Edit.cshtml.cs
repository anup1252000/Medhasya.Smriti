using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Medhasya.Smriti.Web.Models.Dtos;
using Medhasya.Smriti.Web.Services;

namespace Medhasya.Smriti.Web.Pages.Profile;

public class EditModel : PageModel
{
    private readonly IApiClient _apiClient;
    private readonly ILogger<EditModel> _logger;

    public new UserDto User { get; set; }

    public EditModel(IApiClient apiClient, ILogger<EditModel> logger)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
      _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task OnGetAsync()
    {
        try
        {
            _logger.LogInformation("Loading profile for editing");
            User = await _apiClient.GetCurrentUserAsync();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error loading profile");
            ModelState.AddModelError("", "Failed to load profile");
            User = null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error loading profile");
            ModelState.AddModelError("", "An unexpected error occurred");
            User = null;
        }
    }

    public async Task<IActionResult> OnPostAsync(
        string firstName,
        string lastName,
        string bio,
        string location,
        string website,
      string skills)
    {
   try
    {
            _logger.LogInformation("Updating profile");

        var userDto = new UserDto
   {
        Id = User.Id,
     FirstName = firstName,
       LastName = lastName,
    Bio = bio,
        Location = location,
      Website = website
            };

            await _apiClient.UpdateUserAsync(userDto);

            _logger.LogInformation("Profile updated successfully");
       return RedirectToPage("/Profile");
        }
      catch (HttpRequestException ex)
        {
   _logger.LogError(ex, "Error updating profile");
    ModelState.AddModelError("", "Failed to update profile");
          await OnGetAsync();
        return Page();
        }
    }
}
