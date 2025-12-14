using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Medhasya.Smriti.Web.Services
{
    /// <summary>
    /// Service for optimizing web performance with lazy loading, image optimization, and more
    /// </summary>
    public interface IWebPerformanceService
    {
        Task<string> GetOptimizedImageUrlAsync(string imagePath, int width = 0, int height = 0);
        string GetLazyLoadAttributes();
        Task<PerformanceMetrics> GetPerformanceMetricsAsync();
    }

    public class WebPerformanceService : IWebPerformanceService
    {
        private readonly ILogger<WebPerformanceService> _logger;

        public WebPerformanceService(ILogger<WebPerformanceService> logger)
        {
            _logger = logger;
        }

        public async Task<string> GetOptimizedImageUrlAsync(string imagePath, int width = 0, int height = 0)
        {
            try
            {
                // Use dynamic image resizing service or CDN parameter
                // Example: https://example.com/image.jpg?w=300&h=200&q=80
                var queryParams = new List<string>();
                if (width > 0) queryParams.Add($"w={width}");
                if (height > 0) queryParams.Add($"h={height}");
                queryParams.Add("q=80"); // Quality

                var optimizedUrl = imagePath;
                if (queryParams.Any())
                {
                    optimizedUrl += (imagePath.Contains("?") ? "&" : "?") + string.Join("&", queryParams);
                }

                return await Task.FromResult(optimizedUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error optimizing image: {imagePath}");
                return imagePath;
            }
        }

        public string GetLazyLoadAttributes()
        {
            return "loading=\"lazy\"";
        }

        public async Task<PerformanceMetrics> GetPerformanceMetricsAsync()
        {
            return await Task.FromResult(new PerformanceMetrics
            {
                GeneratedAt = DateTime.UtcNow,
                OptimizationsApplied = new List<string>
                {
                    "CSS Bundling",
                    "JavaScript Bundling",
                    "Image Lazy Loading",
                    "Browser Caching",
                    "GZIP Compression",
                    "Local Asset Hosting",
                    "Response Caching",
                    "In-Memory Caching",
                    "Distributed Caching (Redis)"
                }
            });
        }
    }

    public class PerformanceMetrics
    {
        public DateTime GeneratedAt { get; set; }
        public List<string> OptimizationsApplied { get; set; } = new();
    }
}
