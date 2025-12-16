using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;

namespace Medhasya.Smriti.Web.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<LoginModel> _logger;
        private readonly IConfiguration _configuration;

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public bool RememberMe { get; set; }

        // Configuration values for display
        public string FacebookAppId { get; set; }
        public string GoogleClientId { get; set; }
        public string AzureB2CClientSecret { get; set; }

        public LoginModel(IHttpClientFactory httpClientFactory, ILogger<LoginModel> logger, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _configuration = configuration;
        }

        public void OnGet()
        {
            // Initialize to empty if not set
            FacebookAppId ??= string.Empty;
            GoogleClientId ??= string.Empty;
            AzureB2CClientSecret ??= string.Empty;

            // Load configuration for conditional display
            FacebookAppId = _configuration["Authentication:Facebook:AppId"] ?? string.Empty;
            GoogleClientId = _configuration["Authentication:Google:ClientId"] ?? string.Empty;
            AzureB2CClientSecret = _configuration["AzureB2C:ClientSecret"] ?? string.Empty;
        }

        public async Task<IActionResult> OnPost()
        {
            if (string.IsNullOrEmpty(Email))
            {
                ModelState.AddModelError("Email", "Email is required");
                return Page();
            }

            if (string.IsNullOrEmpty(Password))
            {
                ModelState.AddModelError("Password", "Password is required");
                return Page();
            }

            try
            {
                var apiUrl = _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7105";
                _logger.LogInformation($"Attempting login for: {Email} at API: {apiUrl}");
                
                var loginRequest = new 
                { 
                    email = Email, 
                    password = Password,
                    firstName = "User", 
                    lastName = "" 
                };
                
                using var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri(apiUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
                
                _logger.LogInformation($"Sending login request to: {apiUrl}/api/auth/login");
                var response = await client.PostAsJsonAsync("/api/auth/login", loginRequest);

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        var jsonString = await response.Content.ReadAsStringAsync();
                        _logger.LogInformation($"Login successful for {Email}");
                        
                        using var jsonDoc = JsonDocument.Parse(jsonString);
                        var root = jsonDoc.RootElement;
                        
                        var token = root.GetProperty("token").GetString();
                        var userId = root.GetProperty("userId").GetString();
                        var email = root.GetProperty("email").GetString();
                        
                        // Create claims for authenticated user
                        var claims = new List<Claim>
                        {
                            new Claim(ClaimTypes.NameIdentifier, userId),
                            new Claim(ClaimTypes.Email, email),
                            new Claim("access_token", token),
                            new Claim("sub", userId)
                        };

                        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        var authProperties = new AuthenticationProperties
                        {
                            IsPersistent = RememberMe,
                            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(24)
                        };

                        await HttpContext.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            new ClaimsPrincipal(claimsIdentity),
                            authProperties);

                        _logger.LogInformation($"User {email} signed in successfully");
                        return RedirectToPage("/Feed/Index");
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "Error parsing login response");
                        ModelState.AddModelError(string.Empty, "Login response format error");
                        return Page();
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning($"Login failed with status {response.StatusCode}: {errorContent}");
                    ModelState.AddModelError(string.Empty, "Invalid email or password");
                    return Page();
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error during login");
                ModelState.AddModelError(string.Empty, "Error connecting to authentication service");
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during login");
                ModelState.AddModelError(string.Empty, "An unexpected error occurred");
                return Page();
            }
        }

        public IActionResult OnPostFacebook()
        {
            try
            {
                var redirectUrl = Url.Page("/Account/ExternalLoginCallback");
                var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
                return Challenge(properties, FacebookDefaults.AuthenticationScheme);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initiating Facebook login");
                TempData["error"] = "Facebook login is not configured. Please contact support.";
                return RedirectToPage();
            }
        }

        public IActionResult OnPostGoogle()
        {
            try
            {
                var redirectUrl = Url.Page("/Account/ExternalLoginCallback");
                var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
                return Challenge(properties, GoogleDefaults.AuthenticationScheme);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initiating Google login");
                TempData["error"] = "Google login is not configured. Please contact support.";
                return RedirectToPage();
            }
        }

        public IActionResult OnPostB2C()
        {
            try
            {
                var redirectUrl = Url.Page("/Account/ExternalLoginCallback");
                var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
                return Challenge(properties, "AzureB2C");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initiating Azure B2C login");
                TempData["error"] = "Azure B2C login is not configured. Please contact support.";
                return RedirectToPage();
            }
        }
    }
}
