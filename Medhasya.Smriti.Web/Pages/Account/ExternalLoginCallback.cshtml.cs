using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Net.Http.Json;
using System.Text.Json;

namespace Medhasya.Smriti.Web.Pages.Account
{
    public class ExternalLoginCallbackModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ExternalLoginCallbackModel> _logger;
        private readonly IConfiguration _configuration;

        public ExternalLoginCallbackModel(
            IHttpClientFactory httpClientFactory,
            ILogger<ExternalLoginCallbackModel> logger,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<IActionResult> OnGet(string returnUrl = null)
        {
            try
            {
                // Get the result of the external authentication
                var result = await HttpContext.AuthenticateAsync();
                
                if (!result.Succeeded)
                {
                    _logger.LogWarning("External authentication failed");
                    return RedirectToPage("/Account/Login", new { error = "ExternalAuthenticationFailed" });
                }

                var externalUser = result.Principal;
                var externalLogin = externalUser?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var externalProvider = result.Properties?.Items.FirstOrDefault(kvp => kvp.Key == ".AuthScheme").Value ?? "external";
                var externalEmail = externalUser?.FindFirst(ClaimTypes.Email)?.Value;
                var externalName = externalUser?.FindFirst(ClaimTypes.Name)?.Value;

                if (string.IsNullOrEmpty(externalLogin) || string.IsNullOrEmpty(externalEmail))
                {
                    _logger.LogWarning("External login missing required claims - ID: {ExternalId}, Email: {Email}", externalLogin, externalEmail);
                    return RedirectToPage("/Account/Login", new { error = "ExternalLoginMissingClaims" });
                }

                _logger.LogInformation($"External login from {externalProvider}: {externalEmail}");

                // Create or update user via API
                var apiUrl = _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7105";
                using var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri(apiUrl);

                var createUserRequest = new
                {
                    email = externalEmail,
                    firstName = externalName?.Split(' ')[0] ?? "User",
                    lastName = externalName?.Contains(' ') == true 
                        ? string.Join(" ", externalName.Split(' ').Skip(1)) 
                        : "",
                    externalId = externalLogin,
                    externalProvider = externalProvider
                };

                _logger.LogInformation($"Calling API endpoint: {apiUrl}/api/auth/external-login");
                var response = await client.PostAsJsonAsync("/api/auth/external-login", createUserRequest);
                
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation($"API returned: {jsonString}");
                    
                    using var jsonDoc = JsonDocument.Parse(jsonString);
                    var root = jsonDoc.RootElement;

                    var token = root.GetProperty("token").GetString();
                    var userId = root.GetProperty("userId").GetString();
                    var email = root.GetProperty("email").GetString();

                    _logger.LogInformation($"Successfully received token for user {email}");

                    // Sign in the user with our app's authentication
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, userId),
                        new Claim(ClaimTypes.Email, email),
                        new Claim("access_token", token),
                        new Claim("sub", userId),
                        new Claim("external_provider", externalProvider)
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30)
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    _logger.LogInformation($"User {email} signed in via {externalProvider}");
                    
                    // Redirect to home page
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return LocalRedirect(returnUrl);
                    }
                    
                    // Redirect to Index (home page)
                    return RedirectToPage("/Index");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning($"API returned error {response.StatusCode}: {errorContent}");
                    return RedirectToPage("/Account/Login", new { error = "ExternalLoginProcessingFailed" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing external login callback");
                return RedirectToPage("/Account/Login", new { error = "ExternalLoginError" });
            }
        }
    }
}
