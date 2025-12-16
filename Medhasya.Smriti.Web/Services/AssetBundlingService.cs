using Microsoft.AspNetCore.Http;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;

namespace Medhasya.Smriti.Web.Services
{
    /// <summary>
    /// Service for bundling and minifying CSS and JavaScript files
    /// </summary>
    public interface IAssetBundlingService
    {
        Task<string> BundleCssAsync(params string[] cssFiles);
        Task<string> BundleJavaScriptAsync(params string[] jsFiles);
        Task<string> GetBundledCssUrlAsync();
        Task<string> GetBundledJsUrlAsync();
    }

    public class AssetBundlingService : IAssetBundlingService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<AssetBundlingService> _logger;
        private readonly string _bundleDirectory;

        public AssetBundlingService(IWebHostEnvironment environment, ILogger<AssetBundlingService> logger)
        {
            _environment = environment;
            _logger = logger;
            _bundleDirectory = Path.Combine(environment.WebRootPath, "lib", "bundle");

            // Create bundle directory if it doesn't exist
            Directory.CreateDirectory(_bundleDirectory);
        }

        public async Task<string> BundleCssAsync(params string[] cssFiles)
        {
            try
            {
                var bundleContent = new StringBuilder();
                foreach (var cssFile in cssFiles)
                {
                    var filePath = Path.Combine(_environment.WebRootPath, cssFile.TrimStart('/'));
                    if (File.Exists(filePath))
                    {
                        var content = await File.ReadAllTextAsync(filePath);
                        bundleContent.AppendLine(content);
                    }
                    else
                    {
                        _logger.LogWarning($"CSS file not found: {filePath}");
                    }
                }

                var minifiedContent = MinifyCss(bundleContent.ToString());
                var bundlePath = Path.Combine(_bundleDirectory, "site.min.css");
                await File.WriteAllTextAsync(bundlePath, minifiedContent);

                _logger.LogInformation("CSS bundle created successfully");
                return "/lib/bundle/site.min.css";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bundling CSS files");
                throw;
            }
        }

        public async Task<string> BundleJavaScriptAsync(params string[] jsFiles)
        {
            try
            {
                var bundleContent = new StringBuilder();
                foreach (var jsFile in jsFiles)
                {
                    var filePath = Path.Combine(_environment.WebRootPath, jsFile.TrimStart('/'));
                    if (File.Exists(filePath))
                    {
                        var content = await File.ReadAllTextAsync(filePath);
                        bundleContent.AppendLine(content);
                    }
                    else
                    {
                        _logger.LogWarning($"JS file not found: {filePath}");
                    }
                }

                var minifiedContent = MinifyJavaScript(bundleContent.ToString());
                var bundlePath = Path.Combine(_bundleDirectory, "site.min.js");
                await File.WriteAllTextAsync(bundlePath, minifiedContent);

                _logger.LogInformation("JavaScript bundle created successfully");
                return "/lib/bundle/site.min.js";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bundling JavaScript files");
                throw;
            }
        }

        public async Task<string> GetBundledCssUrlAsync()
        {
            var cssFiles = new[]
            {
                "/lib/bootstrap/bootstrap.min.css",
                "/lib/bootstrap-icons/bootstrap-icons.min.css",
                "/css/site-modern.css",
                "/css/animations.css"
            };
            return await BundleCssAsync(cssFiles);
        }

        public async Task<string> GetBundledJsUrlAsync()
        {
            var jsFiles = new[]
            {
                "/js/site.js",
                "/js/signalr-client.js"
            };
            return await BundleJavaScriptAsync(jsFiles);
        }

        private string MinifyCss(string css)
        {
            // Remove comments
            css = System.Text.RegularExpressions.Regex.Replace(css, @"/\*[^*]*\*+(?:[^/*][^*]*\*+)*/", "");
            // Remove whitespace
            css = System.Text.RegularExpressions.Regex.Replace(css, @"\s+", " ");
            css = System.Text.RegularExpressions.Regex.Replace(css, @"\s*([{}:;,])\s*", "$1");
            css = css.Replace("; }", "}");
            return css.Trim();
        }

        private string MinifyJavaScript(string js)
        {
            // Remove single-line comments
            js = System.Text.RegularExpressions.Regex.Replace(js, @"//.*$", "", System.Text.RegularExpressions.RegexOptions.Multiline);
            // Remove multi-line comments
            js = System.Text.RegularExpressions.Regex.Replace(js, @"/\*[^*]*\*+(?:[^/*][^*]*\*+)*/", "");
            // Remove unnecessary whitespace
            js = System.Text.RegularExpressions.Regex.Replace(js, @"\s+", " ");
            js = System.Text.RegularExpressions.Regex.Replace(js, @"\s*([{}();:,])\s*", "$1");
            return js.Trim();
        }
    }
}
