using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Medhasya.Smriti.Web.Middleware
{
    /// <summary>
    /// Middleware for caching HTTP responses and setting cache control headers
    /// </summary>
    public class ResponseCachingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ResponseCachingMiddleware> _logger;

        public ResponseCachingMiddleware(RequestDelegate next, ILogger<ResponseCachingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Set cache control headers for static assets
            if (IsStaticAsset(context.Request.Path))
            {
                var cacheControl = GetCacheControlHeader(context.Request.Path);
                context.Response.Headers["Cache-Control"] = cacheControl;
                context.Response.Headers["Pragma"] = "cache";

                // Add ETag support for static files
                if (!context.Response.Headers.ContainsKey("ETag"))
                {
                    context.Response.Headers["ETag"] = GenerateETag(context.Request.Path.Value);
                }
            }

            // Set cache control for HTML pages (shorter duration)
            if (context.Request.Path.Value.EndsWith(".html") || context.Request.Path.Value == "/")
            {
                context.Response.Headers["Cache-Control"] = "public, max-age=3600";
            }

            await _next(context);
        }

        private bool IsStaticAsset(PathString path)
        {
            var extensions = new[] { ".css", ".js", ".jpg", ".jpeg", ".png", ".gif", ".svg", ".woff", ".woff2", ".ttf", ".eot" };
            var pathValue = path.Value?.ToLower();
            return extensions.Any(ext => pathValue?.EndsWith(ext) ?? false);
        }

        private string GetCacheControlHeader(PathString path)
        {
            var pathValue = path.Value?.ToLower();

            // Versioned assets (with hash) can be cached for a year
            if (pathValue?.Contains(".") == true && pathValue.Split('.').Length > 2)
            {
                return "public, max-age=31536000, immutable";
            }

            // Non-versioned assets should be cached for 1 hour
            return "public, max-age=3600, must-revalidate";
        }

        private string GenerateETag(string path)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hash = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(path));
                return $"\"{System.Convert.ToBase64String(hash)}\"";
            }
        }
    }
}
