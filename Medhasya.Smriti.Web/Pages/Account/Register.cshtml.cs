using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

namespace Medhasya.Smriti.Web.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IConfiguration _configuration;

        [BindProperty]
        public string FirstName { get; set; }

        [BindProperty]
        public string LastName { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public RegisterModel(IHttpClientFactory httpClientFactory, ILogger<RegisterModel> logger, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _configuration = configuration;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(FirstName))
            {
                ModelState.AddModelError("FirstName", "First name is required");
                return Page();
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                ModelState.AddModelError("Email", "Email is required");
                return Page();
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError("Password", "Password is required");
                return Page();
            }

            try
            {
                var apiUrl = _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:5001";
                _logger.LogInformation($"Attempting registration for: {Email} at API: {apiUrl}");
                
                var registerRequest = new 
                { 
                    email = Email, 
                    firstName = FirstName, 
                    lastName = LastName ?? "",
                    password = Password
                };
                
                using var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri(apiUrl);
                client.Timeout = TimeSpan.FromSeconds(30); // Increased from 10 to 30 seconds
                
                _logger.LogInformation($"Sending register request to: {apiUrl}/api/auth/register");
                var response = await client.PostAsJsonAsync("/api/auth/register", registerRequest);

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        var jsonString = await response.Content.ReadAsStringAsync();
                        _logger.LogInformation($"Registration successful. Response: {jsonString}");
                        
                        using var jsonDoc = JsonDocument.Parse(jsonString);
                        var root = jsonDoc.RootElement;
                        
                        var token = root.GetProperty("token").GetString();
                        var userId = root.GetProperty("userId").GetString();
                        var email = root.GetProperty("email").GetString();
                        
                        // Store token in session
                        HttpContext.Session.SetString("auth_token", token);
                        HttpContext.Session.SetString("user_id", userId);
                        HttpContext.Session.SetString("user_email", email);

                        _logger.LogInformation($"Session set for user: {email}");
                        return RedirectToPage("/Feed/Index");
                    }
                    catch (Exception parseEx)
                    {
                        _logger.LogError(parseEx, "Error parsing registration response");
                        ModelState.AddModelError("", "Registration succeeded but failed to parse response. Please try logging in.");
                        return Page();
                    }
                }
                else
                {
                    // Get error response from API
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning($"Registration failed. Status: {response.StatusCode}, Response: {errorContent}");
                    
                    // Try to parse error message
                    try
                    {
                        using var jsonDoc = JsonDocument.Parse(errorContent);
                        var root = jsonDoc.RootElement;
                        if (root.TryGetProperty("message", out var msgElement))
                        {
                            ModelState.AddModelError("", msgElement.GetString());
                        }
                        else if (root.TryGetProperty("error", out var errElement))
                        {
                            ModelState.AddModelError("", errElement.GetString());
                        }
                        else
                        {
                            ModelState.AddModelError("", "Registration failed. Please check your information and try again.");
                        }
                    }
                    catch
                    {
                        ModelState.AddModelError("", $"Registration failed: {response.StatusCode}");
                    }
                }
            }
            catch (TaskCanceledException timeoutEx)
            {
                _logger.LogError(timeoutEx, "Registration request timeout - API not responding");
                ModelState.AddModelError("", "Server is not responding. Please ensure the API is running on https://localhost:5001 and try again.");
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "HTTP request error during registration");
                ModelState.AddModelError("", "Cannot connect to the server. Please check if the API is running and try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during registration");
                _logger.LogError($"Exception: {ex.GetType().Name} - {ex.Message}");
                _logger.LogError($"Stack Trace: {ex.StackTrace}");
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
            }

            return Page();
        }
    }
}
