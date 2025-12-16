using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace Medhasya.Smriti.Web.Pages.Account
{
    public class DiagnoseModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<DiagnoseModel> _logger;
        private readonly IConfiguration _configuration;

        public string AuthToken { get; set; }
        public string UserId { get; set; }
        public string UserEmail { get; set; }
        public string ApiBaseUrl { get; set; }
        public bool IsApiReachable { get; set; }
        public string TestResult { get; set; }
        public bool TestSuccess { get; set; }

        public DiagnoseModel(IHttpClientFactory httpClientFactory, ILogger<DiagnoseModel> logger, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task OnGet()
        {
            await LoadDiagnostics();
        }

        private async Task LoadDiagnostics()
        {
            // Get session values
            AuthToken = HttpContext.Session.GetString("auth_token");
            UserId = HttpContext.Session.GetString("user_id");
            UserEmail = HttpContext.Session.GetString("user_email");

            // Get API URL
            ApiBaseUrl = _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:5001";

            // Test API connectivity
            try
            {
                using var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri(ApiBaseUrl);
                client.Timeout = TimeSpan.FromSeconds(5);

                var response = await client.GetAsync("/api/auth/login");
                IsApiReachable = true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"API not reachable: {ex.Message}");
                IsApiReachable = false;
            }
        }

        public async Task<IActionResult> OnPostTestLogin(string testEmail)
        {
            if (string.IsNullOrEmpty(testEmail))
            {
                TestResult = "Email is required for testing";
                TestSuccess = false;
                await LoadDiagnostics();
                return Page();
            }

            try
            {
                var apiUrl = _configuration["ApiSettings:BaseUrl"] ?? "https://localhost:5001";
                
                var loginRequest = new
                {
                    email = testEmail,
                    firstName = "TestUser",
                    lastName = "Test"
                };

                using var client = _httpClientFactory.CreateClient();
                client.BaseAddress = new Uri(apiUrl);
                client.Timeout = TimeSpan.FromSeconds(10);

                var response = await client.PostAsJsonAsync("/api/auth/login", loginRequest);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    using var jsonDoc = JsonDocument.Parse(content);
                    var root = jsonDoc.RootElement;

                    var token = root.GetProperty("token").GetString();
                    var userId = root.GetProperty("userId").GetString();
                    var email = root.GetProperty("email").GetString();

                    TestResult = $@"? LOGIN SUCCESSFUL
Token (first 50 chars): {(token != null ? token.Substring(0, Math.Min(50, token.Length)) : "N/A")}...
User ID: {userId}
Email: {email}

Full Response:
{content}";
                    TestSuccess = true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    TestResult = $@"? LOGIN FAILED
Status Code: {response.StatusCode}
Response:
{errorContent}";
                    TestSuccess = false;
                }
            }
            catch (Exception ex)
            {
                TestResult = $@"? ERROR OCCURRED
Exception Type: {ex.GetType().Name}
Message: {ex.Message}
StackTrace: {ex.StackTrace}";
                TestSuccess = false;
                _logger.LogError(ex, "Test login error");
            }

            await LoadDiagnostics();
            return Page();
        }

        public IActionResult OnPostClearSession()
        {
            HttpContext.Session.Clear();
            TempData["Message"] = "Session cleared successfully";
            return RedirectToPage("/Account/Login");
        }
    }
}
